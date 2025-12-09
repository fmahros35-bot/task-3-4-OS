using System;

namespace Task1_os
{
    internal static class Converter
    {
        public static byte[] IntToBytes(int value) => BitConverter.GetBytes(value);
        public static int BytesToInt(byte[] data, int offset = 0) => BitConverter.ToInt32(data, offset);
    }
}