using System.Diagnostics;

namespace ApplePartitionMapReader.Tests;

public class ApplePartitionMapTests
{
    [Theory]
    [InlineData("test.iso")]
    public void Ctor_Stream(string diskName)
    {
        ReadPartitions(diskName);
    }

    // CD images of 515 MB to 684 MB, kept in Git LFS. CI checks out without LFS and leaves these out with
    // --filter "Samples!=Large".
    [Theory]
    [Trait("Samples", "Large")]
    [InlineData("archive.org/details/cdrom-golden-orchard-10/GoldenOrchard1.0.iso")]
    [InlineData("archive.org/details/cdrom-golden-orchard-12/GoldenOrchard1.2.iso")]
    [InlineData("macintoshrepository.org/24254-mactech-vol-1-12-1-17/MacTech-vol-1-12.toast")]
    public void Ctor_Stream_LargeImage(string diskName)
    {
        ReadPartitions(diskName);
    }

    private static void ReadPartitions(string diskName)
    {
        var filePath = Path.Combine("Samples", diskName);
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream);

        Debug.WriteLine($"Disk: {diskName}");
        foreach (var partition in map)
        {
            Debug.WriteLine($"Partition: {partition.Name}, Type: {partition.Type}, Start: {partition.PartitionStartBlock}, Count: {partition.PartitionBlockCount}");
        }
    }

    [Fact]
    public void Ctor_NullStream_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>("stream", () => new ApplePartitionMap(null!, 0));
    }

    [Fact]
    public void Entries_TestIso_ReturnsCorrectCount()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        int count = 0;
        foreach (var partition in map)
        {
            count++;
        }

        Assert.Equal(4, count);
    }

    [Fact]
    public void EntryCount_TestIso_ReturnsCorrectCount()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        Assert.Equal(4, map.Count);
    }

    [Fact]
    public void Indexer_TestIso_Partition0_ApplePartitionMap()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        var partition = map[0];

        Assert.Equal(ApplePartitionMapEntry.BlockSignature, partition.Signature);
        Assert.Equal(4u, partition.MapBlockCount);
        Assert.Equal("Apple", partition.Name.ToString());
        Assert.Equal("Apple_partition_map", partition.Type.ToString());
        Assert.Equal(1u, partition.PartitionStartBlock);
        Assert.Equal(63u, partition.PartitionBlockCount);
        Assert.Equal(0u, partition.DataStartBlock);
        Assert.Equal(63u, partition.DataBlockCount);
        Assert.Equal(ApplePartitionMapStatusFlags.Valid | ApplePartitionMapStatusFlags.Allocated | ApplePartitionMapStatusFlags.InUse | ApplePartitionMapStatusFlags.Readable | ApplePartitionMapStatusFlags.Writable, partition.Status);
    }

    [Fact]
    public void Indexer_TestIso_Partition1_AppleDriver()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        var partition = map[1];

        Assert.Equal(ApplePartitionMapEntry.BlockSignature, partition.Signature);
        Assert.Equal(4u, partition.MapBlockCount);
        Assert.Equal("Macintosh", partition.Name.ToString());
        Assert.Equal("Apple_Driver", partition.Type.ToString());
        Assert.Equal(64u, partition.PartitionStartBlock);
        Assert.Equal(32u, partition.PartitionBlockCount);
        Assert.Equal(0u, partition.DataStartBlock);
        Assert.Equal(32u, partition.DataBlockCount);
        Assert.Equal(ApplePartitionMapStatusFlags.Valid | ApplePartitionMapStatusFlags.Allocated | ApplePartitionMapStatusFlags.InUse | ApplePartitionMapStatusFlags.Bootable | ApplePartitionMapStatusFlags.Readable | ApplePartitionMapStatusFlags.Writable | ApplePartitionMapStatusFlags.BootCodePositionIndependent, partition.Status);
    }

    [Fact]
    public void Indexer_TestIso_Partition2_AppleHFS()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        var partition = map[2];

        Assert.Equal(ApplePartitionMapEntry.BlockSignature, partition.Signature);
        Assert.Equal(4u, partition.MapBlockCount);
        Assert.Equal("MacOS", partition.Name.ToString());
        Assert.Equal("Apple_HFS", partition.Type.ToString());
        Assert.Equal(96u, partition.PartitionStartBlock);
        Assert.Equal(20000u, partition.PartitionBlockCount);
        Assert.Equal(0u, partition.DataStartBlock);
        Assert.Equal(20000u, partition.DataBlockCount);
        Assert.Equal(ApplePartitionMapStatusFlags.Valid | ApplePartitionMapStatusFlags.Allocated | ApplePartitionMapStatusFlags.InUse | ApplePartitionMapStatusFlags.Readable | ApplePartitionMapStatusFlags.Writable | ApplePartitionMapStatusFlags.OSSpecific1, partition.Status);
    }

    [Fact]
    public void Indexer_TestIso_Partition3_AppleFree()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        var partition = map[3];

        Assert.Equal(ApplePartitionMapEntry.BlockSignature, partition.Signature);
        Assert.Equal(4u, partition.MapBlockCount);
        Assert.Equal("Extra", partition.Name.ToString());
        Assert.Equal("Apple_Free", partition.Type.ToString());
        Assert.Equal(20096u, partition.PartitionStartBlock);
        Assert.Equal(136274u, partition.PartitionBlockCount);
        Assert.Equal(0u, partition.DataStartBlock);
        Assert.Equal(136274u, partition.DataBlockCount);
        Assert.Equal(ApplePartitionMapStatusFlags.Valid | ApplePartitionMapStatusFlags.Allocated | ApplePartitionMapStatusFlags.InUse | ApplePartitionMapStatusFlags.Readable | ApplePartitionMapStatusFlags.Writable, partition.Status);
    }

    [Fact]
    public void DriverDescriptorMap_TestIso_Present()
    {
        var filePath = Path.Combine("Samples", "test.iso");
        using var stream = File.OpenRead(filePath);
        var map = new ApplePartitionMap(stream, 0);

        var dd = map.DriverDescriptorMap;

        Assert.NotNull(dd);

        // Header properties
        Assert.Equal(0x4552, dd.Value.Signature);
        Assert.Equal(512u, dd.Value.BlockSize);
        Assert.Equal(156370u, dd.Value.BlockCount);
        Assert.Equal(1u, dd.Value.DeviceType);
        Assert.Equal(1u, dd.Value.DeviceId);
        Assert.Equal(0u, dd.Value.Data);
        Assert.Equal(1u, dd.Value.DriverCount);

        // Driver entries
        var entries = dd.Value.Entries.AsSpan();
        Assert.Equal(64u, entries[0].StartBlock);
        Assert.Equal(10u, entries[0].BlockCount);
        Assert.Equal(1u, entries[0].Type);

        // Remaining entries should be empty (StartBlock and BlockCount are 0)
        for (int i = 1; i < DriverDescriptorMapEntries.Count; i++)
        {
            Assert.Equal(0u, entries[i].StartBlock);
            Assert.Equal(0u, entries[i].BlockCount);
        }
    }
}
