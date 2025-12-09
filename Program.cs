using Task1_os;

static void Main()
{
    var disk = new VirtualDisk();
    disk.Initialize("virtualdisk.bin");

    var superblock = new SuperblockManager(disk);

    if (!superblock.LoadSuperblock())
    {
        superblock.CreateAndWriteSuperblock();
    }

    var fat = new FatTableManager(disk);
    var dir = new DirectoryManager(disk, fat);

    fat.LoadFatFromDisk();

    if (fat.GetFatEntry(5) != -1)
    {
        fat.SetFatEntry(5, -1);
        byte[] empty = new byte[1024];
        disk.Seek(5 * 1024);
        disk.Write(empty, 0, 1024);
        fat.FlushFatToDisk();
    }

    foreach (var e in dir.ReadDirectory(5))
        Console.WriteLine(e);

    Console.ReadKey();
    disk.Close();
}