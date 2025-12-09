using System;
using System.IO;

namespace Task1_os
{
    internal class VirtualDisk
    {
        private FileStream fs;

        public void Initialize(string path)
        {
            fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite);
        }

        public void Seek(long offset) => fs?.Seek(offset, SeekOrigin.Begin);

        public void Write(byte[] data, int offset, int count) => fs?.Write(data, offset, count);

        public void Read(byte[] data, int offset, int count) => fs?.Read(data, offset, count);

        public void Flush() => fs?.Flush();

        public void Close() => fs?.Close();
    }
}