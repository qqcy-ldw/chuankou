using System.Text;

namespace WinFormsApp1.utils;

/// <summary>
/// 应用程序全局常量定义
/// 统一管理编码格式等全局配置，修改此处即可全局生效
/// </summary>
public static class AppConstants
{
    /// <summary>
    /// 默认文本编码格式（UTF-8：支持中文，英文与ASCII兼容）
    /// 如需切换编码（如GBK），只需修改此处的值即可
    /// </summary>
    public static readonly Encoding DefaultEncoding = Encoding.ASCII;
    
    /// <summary>
    /// 定义的数据帧头
    /// </summary>
    public static readonly byte FrameHeader = 0x7E;
    
}
