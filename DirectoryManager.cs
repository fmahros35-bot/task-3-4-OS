using System.Collections.Generic;

namespace Task1_os
{
    internal class DirectoryManager
    {
        private readonly VirtualDisk disk;
        private readonly FatTableManager fat;

        public DirectoryManager(VirtualDisk d, FatTableManager f) { disk = d; fat = f; }

        public List<DirectoryEntry> ReadDirectory(int start)
        {
            var list = new List<DirectoryEntry>();
            int cluster = start;
            byte[] buf = new byte[FsConstants.CLUSTER_SIZE];

            while (cluster > 0 && cluster != FsConstants.FAT_EOF)
            {
                disk.Seek(cluster * FsConstants.CLUSTER_SIZE);
                disk.Read(buf, 0, FsConstants.CLUSTER_SIZE);
                for (int i = 0; i < FsConstants.CLUSTER_SIZE; i += 32)
                {
                    if (buf[i] == 0) break;
                    if (buf[i] == 0xE5) continue;
                    list.Add(new DirectoryEntry
                    {
                        Name = System.Text.Encoding.ASCII.GetString(buf, i, 12).Trim(),
                        Attribute = buf[i + 12],
                        FirstCluster = BitConverter.ToInt32(buf, i + 16),
                        FileSize = BitConverter.ToInt32(buf, i + 24)
                    });
                }
                cluster = fat.GetFatEntry(cluster);
            }
            return list;
        }
    }
}