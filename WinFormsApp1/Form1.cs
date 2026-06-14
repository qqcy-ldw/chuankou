using Microsoft.Win32;
using Serilog;
using System.Diagnostics;
using System.IO.Ports;
using System.Text;
using WinFormsApp1.Models;
using WinFormsApp1.ViewModels;
using WinFormsApp1.utils;

namespace WinFormsApp1;

/// <summary>
/// 主窗体（View层 - 薄壳）
///
/// 【MVVM架构中的角色】
/// Form1 是 View 层，职责只有3件事：
/// 1. 初始化 ViewModel 并订阅其事件
/// 2. 将用户操作（按钮点击等）转发给 ViewModel
/// 3. 收到 ViewModel 的通知后更新 UI 控件
///
/// 【什么是"薄壳"？】
/// 就像手机壳一样薄——只包在外面，内部逻辑全在 ViewModel。
/// 这个文件不应该有任何业务逻辑（串口操作、协议解析、CRC计算等），
/// 只应该有 UI 相关的代码（控件赋值、弹窗、格式转换显示）。
///
/// 【与重构前的对比】
/// 重构前: Form1.cs 有 ~680 行，包含所有业务逻辑 ❌
/// 重构后: Form1.cs 只有事件绑定和UI更新代码 ✅
///
/// 【事件流】
/// 用户点击 → Form1(转发) → MainViewModel(处理业务) → 事件通知 → Form1(更新UI)
/// </summary>
public partial class Form1 : Form
{
    #region ====== 私有字段 ======

    /// <summary>
    /// 主业务 ViewModel（核心！所有业务逻辑都在这里）
    ///
    /// 【为什么在这里创建？】
    /// ViewModel 的生命周期跟随窗口：窗口打开时创建，窗口关闭时销毁。
    /// </summary>
    private readonly MainViewModel _viewModel = new();

    /// <summary>
    /// 串口开关状态（用于切换按钮文字："打开串口"/"关闭串口"）
    /// </summary>
    private bool _isOpen = true;

    #endregion

    #region ====== 初始化 ======

    public Form1()
    {
        InitializeComponent();
        configInit();           // UI 控件默认值初始化

        // ★ 关键：订阅 ViewModel 的事件（VM→V 的通讯通道）
        SubscribeViewModelEvents();

        // 窗口关闭时释放资源
        this.FormClosing += MainForm_FormClosing;
    }

    /// <summary>
    /// 窗体加载事件（由 Designer.cs 的 Load += Form1_Load 绑定）
    /// 可用于窗口打开后的一次性初始化操作
    /// </summary>
    private void Form1_Load(object sender, EventArgs e)
    {
        // 目前无额外初始化逻辑，configInit() 已在构造函数中调用
    }

    /// <summary>
    /// 订阅 ViewModel 的所有事件
    ///
    /// 【这就是 MVVM 中 View 订阅 ViewModel 的方式】
    /// 每个 event += 就是建立一条"通讯线路"：
    ///   ViewModel 触发事件 → 这里收到通知 → 更新UI
    ///
    /// 【为什么用 lambda？】
    /// 简洁。也可以写成单独的私有方法，但lambda更直观：
    ///   "当 XXX 事件触发时，执行这段UI更新代码"
    /// </summary>
    private void SubscribeViewModelEvents()
    {
        // ---- 串口状态事件 ----
        _viewModel.PortOpened += (portName) =>
        {
            MessageBox.Show($"窗口{portName}已打开");
            UpdatePortButtonState(opened: true);
        };

        _viewModel.PortClosed += (portName) =>
        {
            MessageBox.Show($"窗口{portName}已关闭");
            UpdatePortButtonState(opened: false);
        };

        // ---- 数据接收事件 ----
        // 每次收到原始数据都触发，更新左侧接收区
        _viewModel.DataReceived += (hexString) =>
        {
            // 注意：DataReceived 可能在后台线程触发，需要 Invoke 到 UI 线程
            this.Invoke(() =>
            {
                string displayText = receiverhex_cb.Checked
                    ? hexString
                    : HexToDisplayString(hexString);

                recive_rtb.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {displayText}\n");
                recive_rtb.ScrollToCaret();
            });
        };

        // ---- 协议解析完成事件（来自 ParserViewModel）----
        // 一帧数据解析完毕，更新右侧指令解析面板
        _viewModel.Parser.FrameParsed += (frame) =>
        {
            this.Invoke(() => UpdateParsePanel(frame));
        };

        // ---- 错误消息事件 ----
        _viewModel.ErrorOccurred += (message) =>
        {
            MessageBox.Show(message, "提示");
        };

        // ---- 暂停缓存推送事件 ----
        _viewModel.PauseCachePushed += (count, data) =>
        {
            this.Invoke(() =>
            {
                recive_rtb.AppendText($"[⏸️ 暂停缓存 {count}字节] {data}\n");
                recive_rtb.ScrollToCaret();
            });
        };

        // ---- 自动发送定时器触发事件 ----
        _viewModel.AutoSendTick += () =>
        {
            // 定时器触发时，调用发送方法（内容从发送区读取）
            PerformSend();
        };
    }

    #endregion

    #region ====== UI 控件默认值初始化 ======

    /// <summary>
    /// 设置各 ComboBox 的默认选中项
    /// 这属于纯 UI 初始化，放在 View 层是合理的
    /// </summary>
    private void configInit()
    {
        port_cbb.SelectedIndex = 0;
        baud_cbb.SelectedIndex = 1;
        check_cbb.SelectedIndex = 0;
        databit_cbb.SelectedIndex = 3;
        stopbit_cbb.SelectedIndex = 0;
    }

    #endregion

    #region ====== 串口打开/关闭 ======

    /// <summary>
    /// 打开/关闭串口按钮点击事件
    ///
    /// 【View 层只做两件事】
    /// 1. 从 UI 控件收集配置信息（组装成 SerialPortConfig 对象）
    /// 2. 调用 ViewModel 的对应方法（真正的业务逻辑在 VM 里）
    /// </summary>
    private void open_btn_Click(object sender, EventArgs e)
    {
        if (_isOpen)
        {
            // 打开串口：从UI收集配置 → 交给VM处理
            var config = GatherSerialConfig();
            _viewModel.OpenSerialPort(config);
        }
        else
        {
            // 关闭串口：把当前选择的端口名传给VM做校验
            _viewModel.CloseSerialPort(port_cbb.Text);
        }
        _isOpen = !_isOpen;  // 切换状态（用于下次判断）
    }

    /// <summary>
    /// 从 UI 控件收集串口配置信息
    ///
    /// 【这是 View 层的典型工作】
    /// ViewModel 不应该知道 ComboBox、TextBox 这些控件的存在，
    /// 所以由 View 负责把控件的值"翻译"成 Model 对象传给 VM。
    /// </summary>
    private SerialPortConfig GatherSerialConfig()
    {
        return new SerialPortConfig
        {
            PortName = port_cbb.Text,
            BaudRate = int.TryParse(baud_cbb.Text, out int br) ? br : 9600,
            DataBits = int.TryParse(databit_cbb.Text, out int db) ? db : 8,
            StopBits = Enum.TryParse(stopbit_cbb.Text, out StopBits sb) ? sb : StopBits.One,
            Parity = ParseParity(check_cbb.Text)
        };
    }

    /// <summary>
    /// 将校验位文本转换为 Parity 枚举
    /// </summary>
    private static Parity ParseParity(string text)
    {
        return text switch
        {
            "Even" => Parity.Even,
            "Odd" => Parity.Odd,
            _ => Parity.None
        };
    }

    /// <summary>
    /// 更新串口按钮的状态文字
    /// </summary>
    private void UpdatePortButtonState(bool opened)
    {
        // 可以在这里更新更多UI状态（如启用/禁用某些控件）
        // 目前只是记录状态，按钮文字在 open_btn_Click 里通过 _isOpen 切换
    }

    #endregion

    #region ====== 数据发送 ======

    /// <summary>
    /// 发送按钮点击事件
    /// 
    /// 【View层】只负责：读取发送区文本 + 判断hex模式 → 调用VM发送
    /// </summary>
    private void send_btn_Click(object sender, EventArgs e)
    {
        PerformSend();
    }

    /// <summary>
    /// 执行发送操作（被手动发送和自动发送共同调用）
    /// 避免重复代码
    /// </summary>
    private void PerformSend()
    {
        _viewModel.SendData(seed_rtb.Text, seedhex_cb.Checked);
    }

    #endregion

    #region ====== 暂停/恢复 ======

    /// <summary>
    /// 暂停/恢复按钮点击事件
    /// 
    /// 【View层】调用VM切换状态 + 更新按钮文字
    /// </summary>
    private void stop_btn_Click(object sender, EventArgs e)
    {
        bool isPaused = _viewModel.TogglePause();

        // 更新按钮文字（纯UI工作）
        stop_btn.Text = isPaused ? "取消暂停" : "暂停";
    }

    #endregion

    #region ====== 自动发送 ======

    /// <summary>
    /// 自动发送复选框切换事件
    /// 
    /// 【View层】校验条件 + 收集参数 → 调用VM启停定时器
    /// </summary>
    private void autoseed_cb_CheckedChanged(object sender, EventArgs e)
    {
        if (autoseed_cb.Checked)
        {
            // 勾选：启动自动发送
            if (!_viewModel.IsPortOpen)
            {
                autoseed_cb.Checked = false;
                MessageBox.Show("请先打开串口", "警告");
                return;
            }

            // 解析间隔时间
            if (!int.TryParse(autotimer_tbx.Text, out int interval))
            {
                MessageBox.Show("请输入有效的数字", "警告");
                autoseed_cb.Checked = false;
                return;
            }

            if (interval < 50 || interval > 60000)
            {
                MessageBox.Show("自动发送周期范围是50~60000毫秒", "警告");
                autoseed_cb.Checked = false;
                return;
            }

            // 启动自动发送
            _viewModel.StartAutoSend(interval);

            // 更新UI状态
            autotimer_tbx.Enabled = false;
            send_btn.Enabled = false;
        }
        else
        {
            // 取消勾选：停止自动发送
            _viewModel.StopAutoSend();

            // 恢复UI状态
            autotimer_tbx.Enabled = true;
            send_btn.Enabled = true;
        }
    }

    #endregion

    #region ====== 十六进制模式切换 ======

    /// <summary>
    /// 十六进制发送模式切换事件
    /// 
    /// 【View层】负责发送区内容的格式转换显示
    /// 这属于"展示逻辑"，不是"业务逻辑"，所以放 View 是合理的
    /// </summary>
    private void seedhex_cb_CheckedChanged(object sender, EventArgs e)
    {
        if (seedhex_cb.Checked)
        {
            // 切换到HEX模式：将文本转为HEX格式显示
            if (string.IsNullOrWhiteSpace(seed_rtb.Text)) return;

            if (DataEncodingUtils.TryParseHexString(seed_rtb.Text, out byte[] hexBytes))
            {
                seed_rtb.Text = BitConverter.ToString(hexBytes).Replace("-", " ");
            }
            else
            {
                // 普通文本转HEX显示
                byte[] textBytes = Encoding.ASCII.GetBytes(seed_rtb.Text);
                seed_rtb.Text = BitConverter.ToString(textBytes).Replace("-", " ");
            }
        }
        else
        {
            // 切换回文本模式：将HEX转回文本显示
            if (string.IsNullOrWhiteSpace(seed_rtb.Text)) return;

            if (DataEncodingUtils.TryParseHexString(seed_rtb.Text, out byte[] hexBytes))
            {
                seed_rtb.Text = AppConstants.DefaultEncoding.GetString(hexBytes);
            }
        }
    }

    #endregion

    #region ====== 清空按钮 ======

    private void clear_btn_Click(object sender, EventArgs e)
    {
        recive_rtb.Text = "";
    }

    private void seedclear_btn_Click(object sender, EventArgs e)
    {
        seed_rtb.Text = "";
    }

    #endregion

    #region ====== 右侧指令解析面板更新 ======

    /// <summary>
    /// 根据解析后的帧数据更新右侧面板UI
    ///
    /// 【这是 View 层的核心工作】
    /// 收到 ParserViewModel.FrameParsed 事件后调用此方法。
    /// 只负责把 ParsedFrame 的数据显示到对应的控件上。
    ///
    /// 【注意】此方法必须在 UI 线程调用（外部已通过 Invoke 保证）
    /// </summary>
    /// <param name="frame">解析后的帧数据对象</param>
    private void UpdateParsePanel(ParsedFrame frame)
    {
        Log.Information($"[协议解析] 开始更新UI, dataLen={frame.DataLength}");
        Log.Information(
            $"[协议解析] TF={frame.FrameHeader:X2} LEN={frame.DataLength} " +
            $"DATA=[{BitConverter.ToString(frame.Data).Replace("-", " ")}] " +
            $"CRC={frame.CrcHex} 校验={frame.CrcStatusText}");

        // ---- 填充数据1~4 ----
        TextBox[] dataBoxes = { data1_tbx, data2_tbx, data3_tbx, data4_tbx };
        for (int i = 0; i < 4; i++)
        {
            string value = i switch
            {
                0 => frame.Data1,
                1 => frame.Data2,
                2 => frame.Data3,
                3 => frame.Data4,
                _ => ""
            };

            dataBoxes[i].Text = value;

            // CRC失败时标红提示（视觉反馈）
            dataBoxes[i].BackColor = frame.CrcPassed
                ? SystemColors.Window          // 通过: 默认白色
                : Color.LightPink;             // 失败: 粉红色
        }

        // ---- 多余数据显示到"数据附"区域 ----
        if (!string.IsNullOrEmpty(frame.ExtraData))
        {
            dataextra_rtb.AppendText($"[{DateTime.Now:HH:mm:ss.fff}] {frame.ExtraData}\n");
            dataextra_rtb.ScrollToCaret();
        }
    }

    #endregion

    #region ====== 辅助方法 ======

    /// <summary>
    /// 将十六进制字符串转为可显示的文本字符串
    /// 用于非十六进制接收模式下，将HEX字节还原为可读字符
    /// </summary>
    private static string HexToDisplayString(string hexString)
    {
        if (DataEncodingUtils.TryParseHexString(hexString.Replace(" ", ""), out byte[] bytes))
        {
            return AppConstants.DefaultEncoding.GetString(bytes);
        }
        return hexString;
    }

    #endregion

    #region ====== 文件操作按钮 ======

    /// <summary>
    /// 打开文件按钮点击事件
    /// </summary>
    private void openfile_btn_Click(object sender, EventArgs e)
    {
        // TODO: 文件选择逻辑（后续可迁移到ViewModel）
        if (openFileDialog1.ShowDialog() == DialogResult.OK)
        {
            seedfile_tbx.Text = openFileDialog1.FileName;
        }
    }

    /// <summary>
    /// 选择保存路径按钮
    /// </summary>
    private void path_bth_Click(object sender, EventArgs e)
    {
        // TODO: 路径选择逻辑（后续可迁移到ViewModel）
        if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
        {
            receice_file_tbx.Text = folderBrowserDialog1.SelectedPath;
        }
    }

    /// <summary>
    /// 保存接收数据按钮
    /// </summary>
    private void save_btn_Click(object sender, EventArgs e)
    {
        // TODO: 保存数据逻辑（后续可迁移到ViewModel）
        MessageBox.Show("保存功能待实现");
    }

    #endregion

    #region ====== DTR/RTS 控制按钮 ======

    /// <summary>
    /// DTR 信号控制
    /// </summary>
    private void DTR_cb_CheckedChanged(object sender, EventArgs e)
    {
        // TODO: DTR控制逻辑（需要访问串口对象，可通过VM暴露方法）
    }

    /// <summary>
    /// RTS 信号控制
    /// </summary>
    private void RTS_cb_CheckedChanged(object sender, EventArgs e)
    {
        // TODO: RTS控制逻辑
    }

    #endregion

    #region ====== 窗体关闭 ======

    /// <summary>
    /// 窗体关闭前事件：释放 ViewModel 资源（主要是串口）
    /// </summary>
    private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
    {
        _viewModel.Dispose();  // 会自动关闭串口、停止定时器等
    }

    #endregion
}
