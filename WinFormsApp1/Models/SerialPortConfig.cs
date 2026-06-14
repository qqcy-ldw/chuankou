using System.IO.Ports;

namespace WinFormsApp1.Models;

/// <summary>
/// 串口配置数据模型（Model层）
/// 
/// 【职责】
/// 只负责存储串口相关的配置数据，不包含任何业务逻辑。
/// 类似于Java中的实体类/POJO/DTO。
/// 
/// 【为什么需要这个类？】
/// 1. 将散落在各处的串口参数（端口名、波特率等）封装成一个对象
/// 2. 方便在ViewModel和View之间传递配置
/// 3. 如果以后要保存/加载配置（如存到文件），只需序列化这个对象
/// </summary>
public class SerialPortConfig
{
    /// <summary>
    /// 串口端口号，例: "COM1"、"COM3"
    /// </summary>
    public string PortName { get; set; } = "COM1";

    /// <summary>
    /// 波特率（每秒传输的比特数）
    /// 常见值: 9600, 19200, 38400, 57600, 115200
    /// </summary>
    public int BaudRate { get; set; } = 9600;

    /// <summary>
    /// 数据位（每个数据包的位数）
    /// 常见值: 5, 6, 7, 8（最常用8）
    /// </summary>
    public int DataBits { get; set; } = 8;

    /// <summary>
    /// 停止位（每个数据包结束的标记位数）
    /// </summary>
    public StopBits StopBits { get; set; } = StopBits.One;

    /// <summary>
    /// 校验位（用于检测传输错误的方式）
    /// None=无校验(最常用), Odd=奇校验, Even=偶校验
    /// </summary>
    public Parity Parity { get; set; } = Parity.None;

    /// <summary>
    /// 根据当前配置创建一个 SerialPort 对象
    /// 这是一个工厂方法，方便直接用配置创建串口实例
    /// </summary>
    /// <returns>配置好的 SerialPort 对象</returns>
    public SerialPort CreateSerialPort()
    {
        return new SerialPort(PortName, BaudRate, Parity, DataBits, StopBits);
    }
}
