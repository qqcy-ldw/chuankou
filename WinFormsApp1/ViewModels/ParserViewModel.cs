using WinFormsApp1.Models;
using WinFormsApp1.utils;
using Serilog;

namespace WinFormsApp1.ViewModels;

/// <summary>
/// 协议解析 ViewModel（ViewModel层 - 解析子模块）
///
/// 【职责】
/// 1. 管理帧缓冲区（处理分包/粘包）
/// 2. 帧头检测与完整帧提取
/// 3. CRC校验
/// 4. 数据字段提取，组装成 ParsedFrame 对象
///
/// 【设计说明】
/// - 被 MainViewModel 调用，不直接操作UI控件
/// - 通过事件将解析结果通知给View层（Form1）
/// - 协议相关的所有逻辑集中在这里，方便维护和测试
///
/// 【协议格式】
/// [TF(帧头)] [LEN(数据长度)] [DATA(数据内容)] [CRC(校验码,2字节)]
///  例: [7E]    [04]           [31 32 33 34]     [DE 10]
///
/// 【事件机制】
/// ViewModel 完成解析后通过事件通知 View 更新UI，
/// 这就是 MVVM 中 VM → V 的通讯方式。
/// </summary>
public class ParserViewModel
{
    #region ====== 事件定义（ViewModel → View 的通讯通道）======

    /// <summary>
    /// 一帧解析完成事件
    /// 当从缓冲区中提取并解析完一帧完整数据后触发。
    /// View层（Form1）订阅此事件来更新右侧指令解析面板。
    ///
    /// 【为什么用事件？】
    /// - 解耦：ParserViewModel 不知道 Form1 的存在
    /// - 扩展：以后多个窗体都可以订阅这个事件
    /// - 符合MVVM：ViewModel 不直接操作控件
    /// </summary>
    public event Action<ParsedFrame>? FrameParsed;

    #endregion

    #region ====== 私有字段 ======

    /// <summary>
    /// 帧缓冲区（用List不用Queue的原因见注释）
    ///
    /// 【为什么用 List<byte> 而不是 Queue<byte>？】
    /// Queue: 只能从头取数据（Dequeue），取了就没了，无法回头查看
    /// List: 可以用下标任意访问（frameBuffer[0], frameBuffer[1]...），
    ///       还可以只删除一部分（RemoveRange），保留剩余数据等待后续拼接
    ///
    /// 协议解析需要：
    /// 1. 查看第1个字节是不是帧头（需要随机访问）
    /// 2. 查看第2个字节（长度字段）计算整帧长度
    /// 3. 如果没收全，保留所有数据等下次拼接（不能删）
    /// 这些操作 Queue 都不方便做，所以用 List。
    /// </summary>
    private readonly List<byte> _frameBuffer = new();

    #endregion

    #region ====== 公开方法 ======

    /// <summary>
    /// 接收原始数据并尝试解析
    ///
    /// 【调用时机】
    /// 由 MainViewModel 在收到串口数据后调用此方法。
    /// 每次串口 DataReceived 事件触发时都可能调用一次或多次。
    ///
    /// 【处理流程】
    /// 第1步：判断缓冲区是否已有数据
    ///   - 有数据 → 直接全部追加（避免重新找帧头导致残留数据干扰）
    ///   - 无数据 → 遍历找帧头，找到后才开始存入缓冲区
    ///
    /// 第2步：循环检查缓冲区是否有完整帧
    ///   - 至少需要: 帧头(1) + 长度(1) = 2字节才能开始判断
    ///   - 根据长度字段计算整帧总长: 1(TF) + 1(LEN) + dataLength(DATA) + 2(CRC)
    ///   - 缓存区字节数 >= 帧总长 → 提取一帧并解析
    ///   - 缓存区字节数 < 帧总长 → break，等下次数据到来再拼
    ///
    /// 第3步：清理缓冲区残留
    ///   - 取走一帧后，缓冲区可能还有残留字节（如WriteLine自动加的0D）
    ///   - 找下一个帧头位置:
    ///     - nextHeaderIndex == 0 → 刚好是下一帧开头，保留
    ///     - nextHeaderIndex > 0 → 中间有垃圾字节，丢弃
    ///     - nextHeaderIndex < 0 → 没有下一帧头，全部清空
    /// </summary>
    /// <param name="buffer">串口接收到的原始字节数组</param>
    public void FeedData(byte[] buffer)
    {
        Log.Information($"[协议] 收到{buffer.Length}字节原始数据: {BitConverter.ToString(buffer).Replace("-", " ")}");

        // ========== 第1步：往缓冲区追加数据 ==========
        if (_frameBuffer.Count > 0)
        {
            // 缓冲区已有数据（上次没收完的半帧），直接追加全部
            // 不再重新找帧头！否则会导致残留的垃圾字节被当成数据
            _frameBuffer.AddRange(buffer);
            Log.Information($"[协议] 缓冲区非空,直接追加,当前{_frameBuffer.Count}字节");
        }
        else
        {
            // 缓冲区为空，需要找帧头
            bool foundHeader = false;
            foreach (byte item in buffer)
            {
                if (item == AppConstants.FrameHeader)
                {
                    foundHeader = true;  // 遇到帧头才开始记录
                }
                if (foundHeader)
                {
                    _frameBuffer.Add(item);
                }
                // 帧头前的数据静默丢弃（可能是噪音/残留）
            }

            if (!foundHeader)
            {
                Log.Information($"[协议] 未找到帧头{AppConstants.FrameHeader:X2},数据已丢弃");
                return;  // 整段数据里都没有帧头，直接放弃
            }
        }

        // ========== 第2步：循环解析缓存中的完整帧 ==========
        Log.Information($"[协议] 缓存区当前{_frameBuffer.Count}字节");

        while (_frameBuffer.Count >= 2)  // 至少要有帧头+长度字段
        {
            // 读取长度字段（第2个字节）
            int dataLength = _frameBuffer[1];
            // 计算整帧总长度: TF(1) + LEN(1) + DATA(dataLength) + CRC(2)
            int frameLength = 1 + 1 + dataLength + 2;

            Log.Information($"[协议] dataLength={dataLength}, frameLength={frameLength}, 缓存总长={_frameBuffer.Count}");

            // 检查是否收齐了一整帧
            if (_frameBuffer.Count < frameLength)
            {
                Log.Information($"[协议] 帧未收全，等待后续数据...");
                break;  // 没收完，退出循环等下次数据到来
            }

            // ========== 第3步：提取完整一帧 ==========
            byte[] oneFrame = _frameBuffer.GetRange(0, frameLength).ToArray();
            _frameBuffer.RemoveRange(0, frameLength);  // 从缓冲区移除已提取的数据
            Log.Information($"[协议] 提取完整一帧: {BitConverter.ToString(oneFrame).Replace("-", " ")}");

            // ========== 第4步：解析这一帧并通过事件通知View ==========
            ParsedFrame parsedFrame = ParseOneFrame(oneFrame);

            // 触发事件，通知订阅者（Form1）更新UI
            FrameParsed?.Invoke(parsedFrame);
        }

        // ========== 第5步：清理残留垃圾 ==========
        CleanResidualBytes();
    }

    /// <summary>
    /// 清空缓冲区（用于重置状态，如关闭串口时调用）
    /// </summary>
    public void ClearBuffer()
    {
        _frameBuffer.Clear();
        Log.Information("[协议] 缓冲区已清空");
    }

    #endregion

    #region ====== 私有方法 ======

    /// <summary>
    /// 解析单帧数据，提取各字段并进行CRC校验
    ///
    /// 【帧结构】
    /// byte[0]         = TF (帧头)
    /// byte[1]         = LEN (数据长度)
    /// byte[2..2+len-1]= DATA (数据内容)
    /// byte[^2..^1]    = CRC (校验码, 大端序)
    /// </summary>
    /// <param name="frame">完整的一帧字节数组</param>
    /// <returns>解析后的帧数据对象</returns>
    private ParsedFrame ParseOneFrame(byte[] frame)
    {
        Log.Information($"frame:{string.Join(" ", frame.Select(b => $"{b:X2}"))}");

        if (frame == null || frame.Length < 4)
        {
            Log.Warning("[协议解析] 帧太短，无法解析");
            return new ParsedFrame();  // 返回空对象
        }

        // ---- 提取各字段 ----
        byte tf = frame[0];                    // 帧头
        byte len = frame[1];                   // 数据长度字段值
        byte[] dataPart = len > 0
            ? frame.Skip(2).Take(len).ToArray()   // 数据内容
            : Array.Empty<byte>();

        int crcStartIndex = 2 + len;           // CRC在帧中的起始位置

        // ---- CRC校验 ----
        // 校验范围: 帧头 + 长度 + 数据（不包括CRC本身）
        byte[] crcDataRange = frame.Take(crcStartIndex).ToArray();

        // 用算法算出正确的CRC
        ushort calculatedCrc = CrcUtils.Crc16Modbus(crcDataRange);

        // 提取接收到的CRC（大端序：先高后低）
        ushort receivedCrc = 0x0000;
        bool crcPassed = false;
        if (frame.Length >= crcStartIndex + 2)
        {
            byte crcHi = frame[crcStartIndex];      // 高位字节
            byte crcLo = frame[crcStartIndex + 1];  // 低位字节
            receivedCrc = CrcUtils.FromBytesBigEndian(crcHi, crcLo);
            crcPassed = (calculatedCrc == receivedCrc);
        }

        Log.Information(
            $"[协议解析] CRC校验: 计算={calculatedCrc:X4}, 接收={receivedCrc:X4}, 结果={(crcPassed ? "通过" : "失败")}");
        Log.Information(
            $"[协议解析] TF={tf:X2} LEN={len} DATA=[{BitConverter.ToString(dataPart).Replace("-", " ")}] CRC={receivedCrc:X4} 校验={(crcPassed ? "通过" : "失败")}");

        // ---- 组装结果对象 ----
        return new ParsedFrame
        {
            FrameHeader = tf,
            DataLength = len,
            Data = dataPart,
            ReceivedCrc = receivedCrc,
            CalculatedCrc = calculatedCrc,
            CrcPassed = crcPassed,
            RawFrame = frame
        };
    }

    /// <summary>
    /// 清理缓冲区中的残留字节
    ///
    /// 【为什么需要清理？】
    /// 提取一帧后，缓冲区可能还剩一些"垃圾"字节，
    /// 例如 WriteLine 自动追加的 \r\n (0D 0A)。
    /// 这些残留如果不清理，会影响下一帧的解析。
    ///
    /// 【清理策略】
    /// 在剩余数据中寻找下一个帧头(0x7E):
    /// - 找到了且在第0位 → 正好是下一帧开头，保留
    /// - 找到了但在后面 → 中间有垃圾，丢弃前面的
    /// - 完全找不到 → 全部丢弃
    /// </summary>
    private void CleanResidualBytes()
    {
        if (_frameBuffer.Count == 0) return;  // 已经空了，不用处理

        // 在剩余数据中查找下一个帧头的位置
        int nextHeaderIndex = _frameBuffer.IndexOf(AppConstants.FrameHeader);

        if (nextHeaderIndex == 0)
        {
            // 剩余数据的第0个就是帧头，刚好是下一帧的开头，保留不动
            Log.Information($"[协议] 残留数据以帧头开头,保留:{BitConverter.ToString(_frameBuffer.ToArray()).Replace("-", " ")}");
        }
        else if (nextHeaderIndex > 0)
        {
            // 帧头前面有垃圾字节（如0D换行符），丢弃前面的
            var discarded = _frameBuffer.GetRange(0, nextHeaderIndex).ToArray();
            _frameBuffer.RemoveRange(0, nextHeaderIndex);
            Log.Information($"[协议] 丢弃{nextHeaderIndex}字节残留:[{BitConverter.ToString(discarded).Replace("-", " ")}],剩余:{_frameBuffer.Count}字节");
        }
        else
        {
            // 整个缓冲区都没有帧头，全部丢弃（都是垃圾）
            Log.Information($"[协议] 无下一帧头,清空缓存区({_frameBuffer.Count}字节)");
            _frameBuffer.Clear();
        }
    }

    #endregion
}
