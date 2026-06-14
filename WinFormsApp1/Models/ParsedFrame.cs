namespace WinFormsApp1.Models;

/// <summary>
/// 解析后的帧数据模型（Model层）
///
/// 【职责】
/// 只负责存储一帧数据解析后的各个字段，不包含解析逻辑。
/// 解析逻辑在 ParserViewModel 中完成，这里只存结果。
///
/// 【类比】
/// 就像一张"表单"，解析完成后把各字段填进去，
/// 然后通过事件传给View显示。
/// </summary>
public class ParsedFrame
{
    /// <summary>
    /// 帧头（例: 0x7E）
    /// </summary>
    public byte FrameHeader { get; set; }

    /// <summary>
    /// 数据长度（LEN字段值）
    /// </summary>
    public byte DataLength { get; set; }

    /// <summary>
    /// 数据内容（原始字节数组）
    /// 例: [0x31, 0x32, 0x33, 0x34] 表示 "1234"
    /// </summary>
    public byte[] Data { get; set; } = Array.Empty<byte>();

    /// <summary>
    /// CRC校验码（帧中携带的原始CRC值）
    /// </summary>
    public ushort ReceivedCrc { get; set; }

    /// <summary>
    /// 用算法计算出的CRC值
    /// </summary>
    public ushort CalculatedCrc { get; set; }

    /// <summary>
    /// CRC校验是否通过
    /// true=数据正确, false=数据可能损坏
    /// </summary>
    public bool CrcPassed { get; set; }

    /// <summary>
    /// 原始完整帧（用于日志/调试）
    /// 例: [7E 04 31 32 33 34 DE 10]
    /// </summary>
    public byte[] RawFrame { get; set; } = Array.Empty<byte>();

    #region 便捷属性：方便UI直接绑定

    /// <summary>
    /// 数据1（Data[0]的十六进制字符串，无则返回空串）
    /// 用于直接绑定到 data1_tbx.Text
    /// </summary>
    public string Data1 => DataLength >= 1 ? Data[0].ToString("X2") : "";

    /// <summary>
    /// 数据2（Data[1]的十六进制字符串）
    /// </summary>
    public string Data2 => DataLength >= 2 ? Data[1].ToString("X2") : "";

    /// <summary>
    /// 数据3（Data[2]的十六进制字符串）
    /// </summary>
    public string Data3 => DataLength >= 3 ? Data[2].ToString("X2") : "";

    /// <summary>
    /// 数据4（Data[3]的十六进制字符串）
    /// </summary>
    public string Data4 => DataLength >= 4 ? Data[3].ToString("X2") : "";

    /// <summary>
    /// 多余的数据（超过4字节的部分），转为十六进制空格分隔字符串
    /// 用于显示到"数据附"区域
    /// </summary>
    public string ExtraData
    {
        get
        {
            if (DataLength <= 4) return "";
            var extra = Data.Skip(4).ToArray();
            return BitConverter.ToString(extra).Replace("-", " ");
        }
    }

    /// <summary>
    /// CRC十六进制显示字符串（大端序）
    /// 例: "DE10"
    /// </summary>
    public string CrcHex => ReceivedCrc.ToString("X4");

    /// <summary>
    /// 校验结果文字描述
    /// </summary>
    public string CrcStatusText => CrcPassed ? "通过" : "失败";

    #endregion

    /// <summary>
    /// 获取原始帧的十六进制显示字符串（用于日志）
    /// </summary>
    public string RawFrameHex => RawFrame.Length > 0
        ? string.Join(" ", RawFrame.Select(b => $"{b:X2}"))
        : "(空)";
}
