using System;
using System.Linq;
using System.Text;

namespace WinFormsApp1.utils
{
    internal static class CharExtensions
    {
        /// <summary>
        /// 判断字符是否为合法的十六进制字符（0-9, a-f, A-F）
        /// </summary>
        /// <param name="c">要检查的字符</param>
        /// <returns>如果是十六进制字符返回true，否则返回false</returns>
        public static bool IsHexDigit(this char c)
        {
            return (c >= '0' && c <= '9') ||
                   (c >= 'a' && c <= 'f') ||
                   (c >= 'A' && c <= 'F');
        }
    }

    public static class DataEncodingUtils
    {
        #region 十六进制验证(判断字符串是否为有效的十六进制格式)

        /// <summary>
        /// 判断字符串是否为有效的十六进制格式
        /// 支持格式：48 65 6C、48656C6C6F、48-65-6C-6C-6F
        /// </summary>
        /// <param name="input">待验证的字符串</param>
        /// <returns>是否为有效的十六进制字符串</returns>
        public static bool IsHexString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return false;

            string clean = ExtractHexChars(input);

            return clean.Length > 0 &&
                   clean.Length % 2 == 0 &&
                   clean.All(c => c.IsHexDigit());
        }

        #endregion

        #region 十六进制转换(安全地将十六进制字符串转换为字节数组（不抛异常版本）)

        /// <summary>
        /// 安全地将十六进制字符串转换为字节数组（不抛异常版本）
        /// 转换失败时返回空数组而不是抛出异常
        /// </summary>
        /// <param name="hexString">十六进制字符串</param>
        /// <param name="bytes">输出的字节数组</param>
        /// <returns>转换是否成功</returns>
        public static bool TryParseHexString(string hexString, out byte[] bytes)
        {
            // 全局只有一个空数组，反复复用
            //new byte[0]: 缺点每次调用都会 new 一个新对象
            bytes = Array.Empty<byte>();

            if (string.IsNullOrWhiteSpace(hexString))
                return false;

            string clean = ExtractHexChars(hexString);

            if (clean.Length == 0 || clean.Length % 2 != 0)
                return false;

            try
            {
                bytes = Convert.FromHexString(clean.ToUpper());
                return true;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region 字节数组转十六进制

        /// <summary>
        /// 字节数组转换为带空格分隔的十六进制字符串
        /// 例: [0x48, 0x65] → "48 65"
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <returns>格式化的十六进制字符串</returns>
        public static string ToHexString(this byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return BitConverter.ToString(bytes).Replace("-", " ");
        }

        /// <summary>
        /// 字节数组转换为紧凑的十六进制字符串（无分隔符）
        /// 例: [0x48, 0x65] → "4865"
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <returns>紧凑格式的十六进制字符串</returns>
        public static string ToHexCompact(this byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return BitConverter.ToString(bytes).Replace("-", string.Empty);
        }

        /// <summary>
        /// 字节数组转换为带横线分隔的十六进制字符串（默认格式）
        /// 例: [0x48, 0x65] → "48-65"
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <returns>默认格式的十六进制字符串</returns>
        public static string ToHexDefault(this byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return BitConverter.ToString(bytes);
        }

        #endregion

        #region 编码转换辅助方法

        /// <summary>
        /// 根据当前模式将字节数组转换为可显示的字符串
        /// 用于串口数据显示
        /// </summary>
        /// <param name="bytes">原始字节数组</param>
        /// <param name="isHexMode">是否使用十六进制模式显示</param>
        /// <returns>格式化后的字符串</returns>
        public static string BytesToString(byte[] bytes, bool isHexMode)
        {
            if (bytes == null || bytes.Length == 0)
                return string.Empty;

            return isHexMode ? bytes.ToHexString() : AppConstants.DefaultEncoding.GetString(bytes);
        }

        #endregion

        #region 私有辅助方法

        /// <summary>
        /// 从输入字符串中提取所有合法的十六进制字符
        /// 移除空格、横线、换行符等非十六进制字符
        /// </summary>
        public static string ExtractHexChars(string input)
        {
            return new string(input.Where(c => c.IsHexDigit()).ToArray());
        }

        #endregion

        /// <summary>
        /// 将纯HEX字符串格式化为带空格的形式
        /// </summary>
        public static string FormatHexStringWithSpaces(string hexString)
        {
            if (string.IsNullOrEmpty(hexString)) return "";

            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < hexString.Length; i += 2)
            {
                sb.Append(hexString.Substring(i, 2));
                if (i + 2 < hexString.Length)
                    sb.Append(" ");
            }
            return sb.ToString();
        }
    }
}
