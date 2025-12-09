using System;
using System.Text;

namespace Task1_os
{
    internal class SuperblockManager
    {
        private readonly VirtualDisk disk;

        public int ClusterSize { get; private set; } = FsConstants.CLUSTER_SIZE;
        public int ClusterCount { get; private set; } = FsConstants.CLUSTER_COUNT;
        public int FatStartCluster { get; private set; } = FsConstants.FAT_START_CLUSTER;
        public int FatClusterCount { get; private set; } = 4;
        public int RootDirCluster { get; private set; } = FsConstants.ROOT_DIR_FIRST_CLUSTER;

        public SuperblockManager(VirtualDisk virtualDisk)
        {
            disk = virtualDisk;
        }

        public bool LoadSuperblock()
        {
            byte[] buffer = new byte[FsConstants.CLUSTER_SIZE];
            disk.Seek(0);
            disk.Read(buffer, 0, FsConstants.CLUSTER_SIZE);

            if (buffer[0] != 0xEB)
                return false;

            ClusterSize = BitConverter.ToInt32(buffer, 11);
            ClusterCount = BitConverter.ToInt32(buffer, 15);
            FatStartCluster = BitConverter.ToInt32(buffer, 19);
            FatClusterCount = BitConverter.ToInt32(buffer, 23);
            RootDirCluster = BitConverter.ToInt32(buffer, 27);

            return true;
        }

        public void CreateAndWriteSuperblock()
        {
            byte[] buffer = new byte[FsConstants.CLUSTER_SIZE];

            buffer[0] = 0xEB;
            buffer[1] = 0xFE;
            buffer[2] = 0x90;

            Encoding.ASCII.GetBytes("MYFS    ").CopyTo(buffer, 3);

            BitConverter.GetBytes(ClusterSize).CopyTo(buffer, 11);
            BitConverter.GetBytes(ClusterCount).CopyTo(buffer, 15);
            BitConverter.GetBytes(FatStartCluster).CopyTo(buffer, 19);
            BitConverter.GetBytes(FatClusterCount).CopyTo(buffer, 23);
            BitConverter.GetBytes(RootDirCluster).CopyTo(buffer, 27);

            disk.Seek(0);
            disk.Write(buffer, 0, FsConstants.CLUSTER_SIZE);
            disk.Flush();
        }
    }
}