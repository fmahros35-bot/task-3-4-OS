
using System;

namespace Task1_os
{
    internal class DirectoryEntry
    {
        public string Name { get; set; } = "";
        public byte Attribute { get; set; }
        public int FirstCluster { get; set; }
        public int FileSize { get; set; }
        public const int ENTRY_SIZE = 32;

        public static string FormatTo8Dot3(string name)
        {
            name = name.ToUpper().PadRight(12);
            return name.Length > 12 ? name.Substring(0, 12) : name;
        }

        public byte[] ToBytes()
        {
            byte[] b = new byte[32];
            byte[] n = System.Text.Encoding.ASCII.GetBytes(Name);
            Array.Copy(n, b, Math.Min(12, n.Length));
            b[12] = Attribute;
            Array.Copy(BitConverter.GetBytes(FirstCluster), 0, b, 16, 4);
            Array.Copy(BitConverter.GetBytes(FileSize), 0, b, 24, 4);
            return b;
        }

        public override string ToString() => $"{Name}  {(Attribute == 0x10 ? "<DIR>" : "FILE")}  {FileSize,8}  cluster:{FirstCluster}";
    }
}