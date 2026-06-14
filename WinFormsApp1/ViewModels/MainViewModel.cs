using System.IO.Ports;
using System.Text;
using System.Timers;
using WinFormsApp1.Models;
using WinFormsApp1.utils;
using Serilog;
using Timer = System.Timers.Timer;

namespace WinFormsApp1.ViewModels;

/// <summary>
/// 主业务 ViewModel（ViewModel层 - 主模块）
///
/// 【职责】
/// 1. 串口管理（打开/关闭/配置）
/// 2. 数据发送
/// 3. 数据接收（原始数据接收 + 转发给 ParserViewModel 解析）
/// 4. 暂停/恢复数据接收
/// 5. 自动发送定时器管理
///
/// 【设计说明】
/// - 这是 MVVM 架构中的核心业务逻辑层
/// - Form1（View层）只负责UI展示，所有业务决策都在这里
/// - 通过事件将结果通知给 View 层，实现解耦
///
/// 【与 ParserViewModel 的关系】
/// MainViewModel 是"总管"，ParserViewModel 是"协议专家"。
/// MainViewModel 收到原始数据后，交给 ParserViewModel 做协议解析。
/// 这就是"单一职责原则"的体现：每个类只做一件事。
///
/// 【事件机制详解】
/// ViewModel 不直接操作 UI 控件，而是通过事件通知 View：
///   View 订阅事件 → ViewModel 触发事件 → View 收到后更新UI
/// 这样 ViewModel 完全不依赖 Form1，可以独立测试。
/// </summary>
public class MainViewModel : IDisposable
{
    #region ====== 事件定义（ViewModel → View 的通讯通道）======

    /// <summary>
    /// 串口打开成功事件
    /// View 收到后可更新按钮文字、状态栏等
    /// </summary>
    public event Action<string>? PortOpened;

    /// <summary>
    /// 串口关闭事件
    /// </summary>
    public event Action<string>? PortClosed;

    /// <summary>
    /// 原始数据接收事件（每次收到数据都触发）
    /// 参数: 已格式化的显示字符串（十六进制或文本）
    /// </summary>
    public event Action<string>? DataReceived;

    /// <summary>
    /// 错误消息事件（用于弹窗提示）
    /// 参数: 错误信息字符串
    /// </summary>
    public event Action<string>? ErrorOccurred;

    /// <summary>
    /// 暂停缓存数据推送事件
    /// 暂停期间积累的数据在恢复时一次性推送给 View 显示
    /// </summary>
    public event Action<int, string>? PauseCachePushed;

    #endregion

    #region ====== 公开属性（供View读取状态）======

    /// <summary>
    /// 串口是否已打开（只读）
    /// View 可据此切换按钮文字（"打开串口"/"关闭串口"）
    /// </summary>
    public bool IsPortOpen => _serialPort?.IsOpen == true;

    /// <summary>
    /// 是否处于暂停状态（只读）
    /// </summary>
    public bool IsPaused { get; private set; } = false;

    /// <summary>
    /// 当前使用的串口端口名（只读）
    /// </summary>
    public string? CurrentPortName => _serialPort?.PortName;

    /// <summary>
    /// 协议解析器（公开属性，方便外部订阅其事件）
    /// View 可以直接订阅 ParserViewModel.FrameParsed 事件
    /// </summary>
    public ParserViewModel Parser { get; }

    #endregion

    #region ====== 私有字段 ======

    /// <summary>串口对象</summary>
    private SerialPort? _serialPort;

    /// <summary>自动发送定时器</summary>
    private Timer? _autoSendTimer;

    /// <summary>暂停期间的专用缓存缓冲区</summary>
    private readonly List<byte> _pauseCache = new();

    #endregion

    #region ====== 构造函数 ======

    /// <summary>
    /// 构造函数：初始化解析器子模块
    ///
    /// 【组合模式】
    /// MainViewModel "拥有"一个 ParserViewModel，
    /// 而不是继承它。这就是"组合优于继承"的设计原则。
    ///
    /// 好处：
    /// 1. 职责清晰：Main管串口，Parser管协议
    /// 2. 可独立替换：以后换协议解析方式不影响主逻辑
    /// 3. 可独立测试：Parser可以单独写单元测试
    /// </summary>
    public MainViewModel()
    {
        // 创建协议解析器实例
        Parser = new ParserViewModel();
        // 【可选】这里也可以订阅 Parser 的 FrameParsed 事件，
        // 然后再转发出去。但更简洁的做法是让 View 直接订阅 Parser.FrameParsed。
    }

    #endregion

    #region ====== 串口管理 ======

    /// <summary>
    /// 打开串口
    ///
    /// 【调用时机】
    /// 用户点击"打开串口"按钮时，View 调用此方法。
    ///
    /// 【流程】
    /// 1. 用配置创建 SerialPort 对象
    /// 2. 设置超时时间（防止读写操作卡死程序）
    /// 3. 打开串口
    /// 4. 注册 DataReceived 事件回调
    /// 5. 通过事件通知 View 更新UI
    /// </summary>
    /// <param name="config">串口配置对象（从UI的ComboBox获取）</param>
    public void OpenSerialPort(SerialPortConfig config)
    {
        try
        {
            // 用工厂方法创建串口对象（封装在 SerialPortConfig 中）
            _serialPort = config.CreateSerialPort();

            // 设定超时时间，防止程序卡死
            _serialPort.ReadTimeout = 2000;   // 读超时2秒
            _serialPort.WriteTimeout = 2000;  // 写超时2秒

            // 打开串口
            _serialPort.Open();

            // 注册数据接收事件（关键！收到数据时会触发 OnDataReceived 方法）
            _serialPort.DataReceived += SerialPort_DataReceived;

            Log.Information($"窗口{_serialPort.PortName}打开");

            // 通知 View：串口已打开（View 收到后更新按钮文字等）
            PortOpened?.Invoke(_serialPort.PortName);
        }
        catch (Exception ex)
        {
            Log.Error($"打开串口失败：{ex.Message}");
            ErrorOccurred?.Invoke($"打开串口失败：{ex.Message}");
        }
    }

    /// <summary>
    /// 关闭串口
    ///
    /// 【安全检查】
    /// 1. 检查当前打开的端口和用户选择的是否一致（防止误关）
    /// 2. 检查串口是否存在且处于打开状态
    /// 3. 关闭前先停止自动发送定时器
    /// 4. 清空解析器的缓冲区（防止残留数据影响下次使用）
    /// </summary>
    /// <param name="targetPortName">用户选择要关闭的端口名（用于校验）</param>
    public void CloseSerialPort(string targetPortName)
    {
        try
        {
            if (_serialPort == null || !_serialPort.IsOpen)
            {
                ErrorOccurred?.Invoke("串口未打开或已关闭");
                return;
            }

            // 安全检查：确认要关闭的端口和当前打开的一致
            if (!_serialPort.PortName.Equals(targetPortName))
            {
                ErrorOccurred?.Invoke($"当前运行{_serialPort.PortName}串口与选择的串口{targetPortName}不匹配");
                return;
            }

            // 停止自动发送
            StopAutoSend();

            // 取消事件注册（防止关闭后还触发回调）
            _serialPort.DataReceived -= SerialPort_DataReceived;

            // 关闭串口
            _serialPort.Close();
            Log.Information($"窗口{_serialPort.PortName}关闭");

            // 通知 View：串口已关闭
            PortClosed?.Invoke(_serialPort.PortName);

            // 清空协议解析缓冲区（重新开始）
            Parser.ClearBuffer();
        }
        catch (Exception ex)
        {
            Log.Error($"关闭串口失败：{ex.Message}");
            ErrorOccurred?.Invoke($"关闭串口失败：{ex.Message}");
        }
    }

    #endregion

    #region ====== 数据发送 ======

    /// <summary>
    /// 发送数据到串口
    ///
    /// 【两种发送模式】
    /// - 十六进制模式：将输入的HEX字符串转为字节数组发送
    /// - 文本模式：直接将文本按指定编码转为字节发送
    ///
    /// 【调用时机】
    /// 1. 用户点击"发送"按钮
    /// 2. 自动发送定时器触发
    /// </summary>
    /// <param name="text">发送区的内容</param>
    /// <param name="isHexMode">是否为十六进制发送模式</param>
    public void SendData(string text, bool isHexMode)
    {
        if (_serialPort == null || !_serialPort.IsOpen)
        {
            ErrorOccurred?.Invoke("请先打开串口才能发送数据");
            return;
        }

        try
        {
            if (isHexMode)
            {
                // 十六进制模式：解析HEX字符串 → 字节数组 → 发送
                if (DataEncodingUtils.TryParseHexString(text, out byte[] hexBytes))
                {
                    _serialPort.Write(hexBytes, 0, hexBytes.Length);
                    Log.Information($"[发送-HEX] {hexBytes.Length}字节: {BitConverter.ToString(hexBytes).Replace("-", " ")}");
                }
                else
                {
                    ErrorOccurred?.Invoke(
                        "【十六进制格式错误】\n\n" +
                        "支持格式: 空格分隔(48 65 6C 6C 6F) / 横线分隔(48-65-6C-6C-6F) / 紧凑(48656C6C6F)\n" +
                        "合法字符: 0-9, A-F, a-f");
                    return;
                }
            }
            else
            {
                // 文本模式：字符串 → 按编码转字节数组 → 发送
                byte[] textBytes = AppConstants.DefaultEncoding.GetBytes(text);
                _serialPort.Write(textBytes, 0, textBytes.Length);
                Log.Information($"[发送-TXT] {textBytes.Length}字节: {text}");
            }
        }
        catch (Exception ex)
        {
            Log.Error($"发送数据失败：{ex.Message}");
            ErrorOccurred?.Invoke($"发送数据失败：{ex.Message}");
        }
    }

    #endregion

    #region ====== 数据接收 ======

    /// <summary>
    /// 串口数据接收事件处理（由 SerialPort.DataReceived 触发）
    ///
    /// 【重要：此方法在后台线程运行！】
    /// DataReceived 事件是在线程池线程上触发的，不是UI线程。
    /// 所以不能在这里直接操作UI控件（会跨线程异常）。
    /// 解决方案：通过事件把数据传给View，由View去 Invoke 到UI线程更新。
    ///
    /// 【数据处理流程】
    /// 1. 从串口缓冲区读取原始字节
    /// 2. 格式化为可读字符串
    /// 3. 通过 DataReceived 事件通知 View 显示到接收区
    /// 4. 如果开启了自动解析，转发给 ParserViewModel 处理
    ///
    /// 【暂停机制】
    /// 当 IsPaused=true 时，数据不丢弃而是缓存到 _pauseCache，
    /// 等用户取消暂停时一次性推送给 View。
    /// </summary>
    private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        if (_serialPort == null || !_serialPort.IsOpen) return;

        // ---- 暂停模式：缓存数据不处理 ----
        if (IsPaused)
        {
            int count = _serialPort.BytesToRead;
            byte[] buffer = new byte[count];
            _serialPort.Read(buffer, 0, count);
            _pauseCache.AddRange(buffer);
            return;
        }

        try
        {
            // ---- 读取原始数据 ----
            int bytesCount = _serialPort.BytesToRead;
            byte[] buffer = new byte[bytesCount];
            _serialPort.Read(buffer, 0, bytesCount);

            // ---- 格式化并通知 View 显示到接收区 ----
            string showData = DataEncodingUtils.BytesToString(buffer, false); // 默认hex格式，实际由View决定
            // 注意：这里传原始buffer，让View自己决定显示格式
            DataReceived?.Invoke(BitConverter.ToString(buffer).Replace("-", " "));

            // ---- 转发给协议解析器（如果需要的话）----
            // 注意：是否解析由 View 控制（通过参数传入），这里始终调用 FeedData
            // 实际上 ParserViewModel.FeedData 内部会处理所有数据
            // 是否启用解析由 View 决定是否订阅 FrameParsed 事件
            Parser.FeedData(buffer);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "串口数据接收异常");
            ErrorOccurred?.Invoke($"接收数据异常：{ex.Message}");
        }
    }

    #endregion

    #region ====== 暂停/恢复 ======

    /// <summary>
    /// 切换暂停/恢复状态
    ///
    /// 【暂停时】
    /// - 数据不再实时显示，而是缓存到内存
    /// - 缓存的数据在恢复时一次性推送
    ///
    /// 【恢复时】
    /// - 将暂停期间缓存的所有数据打包推送给 View
    /// - 之后恢复正常实时接收模式
    /// </summary>
    /// <returns>当前是否处于暂停状态（用于View更新按钮文字）</returns>
    public bool TogglePause()
    {
        IsPaused = !IsPaused;

        if (IsPaused)
        {
            // 开始暂停：清空旧缓存
            _pauseCache.Clear();
            Log.Information("数据接收已暂停");
        }
        else
        {
            // 取消暂停：推送缓存数据
            if (_pauseCache.Count > 0)
            {
                string cachedData = BitConverter.ToString(_pauseCache.ToArray()).Replace("-", " ");
                PauseCachePushed?.Invoke(_pauseCache.Count, cachedData);
                Log.Information($"数据接收已恢复,推送了 {_pauseCache.Count} 字节缓存数据");
                _pauseCache.Clear();
            }
            else
            {
                Log.Information("数据接收已恢复（无缓存数据）");
            }
        }

        return IsPaused;
    }

    #endregion

    #region ====== 自动发送 ======

    /// <summary>
    /// 启动自动发送
    ///
    /// 【原理】
    /// 使用 System.Timers.Timer 定时触发发送。
    /// 每隔 interval 毫秒调用一次 SendData()。
    ///
    /// 【注意】
    /// Timer 的 Tick 事件在后台线程触发，
    /// 但 SendData 只是把数据写入串口（线程安全的），所以没问题。
    /// </summary>
    /// <param name="intervalMs">发送间隔（毫秒），范围 50~60000</param>
    public void StartAutoSend(int intervalMs)
    {
        if (_serialPort == null || !_serialPort.IsOpen)
        {
            ErrorOccurred?.Invoke("请先打开串口");
            return;
        }

        // 校验间隔范围
        if (intervalMs < 50 || intervalMs > 60000)
        {
            ErrorOccurred?.Invoke("自动发送周期范围是50~60000毫秒");
            return;
        }

        // 创建或复用定时器
        _autoSendTimer ??= new Timer();
        _autoSendTimer.Interval = intervalMs;

        // ★ 这里不直接调用 SendData，而是通过事件让 View 来调
        // 因为 SendData 需要知道发送区的文本内容，而那属于 View 的数据
        _autoSendTimer.Elapsed += (sender, e) =>
        {
            AutoSendTick?.Invoke();
        };

        _autoSendTimer.Start();
        Log.Information($"自动发送已启动,间隔={intervalMs}ms");
    }

    /// <summary>
    /// 自动发送定时器触发事件
    /// View 订阅此事件来调用 SendData()
    /// 为什么不让 VM 直接发？因为发送内容来自 View 的 TextBox，VM 不应该知道 UI 控件
    /// </summary>
    public event Action? AutoSendTick;

    /// <summary>
    /// 停止自动发送
    /// </summary>
    public void StopAutoSend()
    {
        if (_autoSendTimer != null)
        {
            _autoSendTimer.Stop();
            Log.Information("自动发送已停止");
        }
    }

    #endregion

    #region ====== IDisposable（资源释放）======

    /// <summary>
    /// 释放资源（实现 IDisposable 接口）
    ///
    /// 【为什么需要？】
    /// SerialPort 和 Timer 都是非托管资源（底层调用Windows API），
    /// 必须显式释放，否则会造成资源泄漏。
    ///
    /// 【什么时候调用？】
    /// Form1 关闭时（FormClosing 事件中）调用此方法。
    /// </summary>
    public void Dispose()
    {
        StopAutoSend();

        if (_serialPort != null)
        {
            if (_serialPort.IsOpen)
            {
                try
                {
                    _serialPort.DataReceived -= SerialPort_DataReceived;
                    _serialPort.Close();
                }
                catch { /* 忽略关闭时的异常 */ }
            }
            _serialPort.Dispose();
            _serialPort = null;
        }
    }

    #endregion
}
