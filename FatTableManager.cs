using System;

namespace Task1_os
{
    internal class FatTableManager
    {
        private readonly VirtualDisk disk;
        private readonly int[] fat = new int[FsConstants.CLUSTER_COUNT];

        public FatTableManager(VirtualDisk disk) { this.disk = disk; }

        public void LoadFatFromDisk()
        {
            byte[] buf = new byte[FsConstants.CLUSTER_SIZE];
            for (int c = FsConstants.FAT_START_CLUSTER; c <= FsConstants.FAT_END_CLUSTER; c++)
            {
                disk.Seek(c * FsConstants.CLUSTER_SIZE);
                disk.Read(buf, 0, FsConstants.CLUSTER_SIZE);
                int baseIdx = (c - 1) * 256;
                for (int i = 0; i < 256; i++)
                    if (baseIdx + i < 1024)
                        fat[baseIdx + i] = Converter.BytesToInt(buf, i * 4);
            }
        }

        public void FlushFatToDisk()
        {
            byte[] buf = new byte[FsConstants.CLUSTER_SIZE];
            for (int c = FsConstants.FAT_START_CLUSTER; c <= FsConstants.FAT_END_CLUSTER; c++)
            {
                Array.Clear(buf, 0, buf.Length);
                int baseIdx = (c - 1) * 256;
                for (int i = 0; i < 256; i++)
                    if (baseIdx + i < 1024)
                        Array.Copy(Converter.IntToBytes(fat[baseIdx + i]), 0, buf, i * 4, 4);
                disk.Seek(c * FsConstants.CLUSTER_SIZE);
                disk.Write(buf, 0, FsConstants.CLUSTER_SIZE);
            }
            disk.Flush();
        }

        public int GetFatEntry(int idx) => fat[idx];
        public void SetFatEntry(int idx, int val) { fat[idx] = val; }

        public int AllocateChain(int count)
        {
            var list = new System.Collections.Generic.List<int>();
            for (int i = FsConstants.CONTENT_START_CLUSTER; i < FsConstants.CLUSTER_COUNT; i++)
                if (fat[i] == 0) { list.Add(i); if (list.Count == count) break; }
            if (list.Count < count) return -1;
            for (int i = 0; i < list.Count - 1; i++) fat[list[i]] = list[i + 1];
            fat[list[^1]] = FsConstants.FAT_EOF;
            return list[0];
        }
    }
}