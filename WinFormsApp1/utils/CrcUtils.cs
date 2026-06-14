using System;

namespace WinFormsApp1.utils;

/// <summary>
/// CRC校验工具类，提供常用的CRC算法
/// </summary>
public static class CrcUtils
{
    #region CRC-16/MODBUS

    /// <summary>
    /// 计算CRC-16/MODBUS校验码（工业最常用）
    /// 多项式: 0x8005, 初始值: 0xFFFF, 输入/输出反转: 是
    /// </summary>
    public static ushort Crc16Modbus(byte[] data)
    {
        ushort crc = 0xFFFF;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];
            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x0001) != 0)
                    crc = (ushort)((crc >> 1) ^ 0xA001);
                else
                    crc >>= 1;
            }
        }
        return crc;
    }

    #endregion

    #region CRC-16/CCITT (XMODEM)

    /// <summary>
    /// 计算CRC-16/CCITT(XMODEM)校验码（通信协议常用）
    /// 多项式: 0x1021, 初始值: 0x0000, 输入/输出反转: 否
    /// </summary>
    public static ushort Crc16Ccitt(byte[] data)
    {
        ushort crc = 0x0000;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= (ushort)(data[i] << 8);
            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x8000) != 0)
                    crc = (ushort)((crc << 1) ^ 0x1021);
                else
                    crc <<= 1;
            }
        }
        return crc;
    }

    #endregion

    #region CRC-16/CCITT-FALSE

    /// <summary>
    /// 计算CRC-16/CCITT-FALSE校验码（另一种常用变体）
    /// 多项式: 0x1021, 初始值: 0xFFFF, 输入/输出反转: 否
    /// </summary>
    public static ushort Crc16CcittFalse(byte[] data)
    {
        ushort crc = 0xFFFF;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= (ushort)(data[i] << 8);
            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x8000) != 0)
                    crc = (ushort)((crc << 1) ^ 0x1021);
                else
                    crc <<= 1;
            }
        }
        return crc;
    }

    #endregion

    #region CRC-8

    /// <summary>
    /// 计算CRC-8校验码（短帧数据用）
    /// 多项式: 0x07, 初始值: 0x00
    /// </summary>
    public static byte Crc8(byte[] data)
    {
        byte crc = 0x00;
        for (int i = 0; i < data.Length; i++)
        {
            crc ^= data[i];
            for (int j = 0; j < 8; j++)
            {
                if ((crc & 0x80) != 0)
                    crc = (byte)((crc << 1) ^ 0x07);
                else
                    crc <<= 1;
            }
        }
        return crc;
    }

    #endregion

    #region 校验辅助方法

    /// <summary>
    /// 将ushort CRC转为高字节+低字节数组（大端序：先高后低）
    /// 例: 0xDE10 → [0xDE, 0x10]
    /// </summary>
    public static byte[] ToBytesBigEndian(ushort crc)
    {
        return new byte[]
        {
            (byte)(crc >> 8),   // 高字节
            (byte)(crc & 0xFF)  // 低字节
        };
    }

    /// <summary>
    /// 将ushort CRC转为高字节+低字节数组（小端序：先低后高）
    /// 例: 0xDE10 → [0x10, 0xDE]
    /// </summary>
    public static byte[] ToBytesLittleEndian(ushort crc)
    {
        return new byte[]
        {
            (byte)(crc & 0xFF),  // 低字节
            (byte)(crc >> 8)     // 高字节
        };
    }

    /// <summary>
    /// 从2字节数组中读取ushort CRC值（大端序）
    /// 例: [0xDE, 0x10] → 0xDE10
    /// </summary>
    public static ushort FromBytesBigEndian(byte hi, byte lo)
    {
        return (ushort)((hi << 8) | lo);
    }

    #endregion
}
