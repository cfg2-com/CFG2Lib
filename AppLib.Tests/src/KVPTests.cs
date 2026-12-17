using CFG2.Utils.AppLib;

namespace CFG2.Utils.AppLib.Tests;

[Collection(AppTestCollection.Name)]
public class KVPTests(AppTestFixture fixture)
{
    private readonly App _app = fixture.App;

    [Fact]
    public void KVPmemory_AddDuplicateAndRemove_UpdatesCollection()
    {
        // Arrange
        KVPmemory kvp = new(_app);
        string key = GetUniqueKey();

        // Act & Assert
        Assert.True(kvp.Add(key, "first"));
        Assert.False(kvp.Add(key, "second"));
        Assert.Equal("first", kvp.Value(key));

        kvp.Remove(key);
        Assert.False(kvp.ContainsKey(key));
        Assert.Null(kvp.Value(key));
    }

    [Fact]
    public void KVPmemory_EmptyKey_ThrowsArgumentException()
    {
        // Arrange
        KVPmemory kvp = new(_app);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => kvp.Add("", "value"));
    }

    [Fact]
    public void KVPfile_ExistingFile_LoadsValuesAndSkipsComments()
    {
        // Arrange
        string file = Path.Combine(_app.DataDir, GetUniqueKey() + ".txt");
        File.WriteAllLines(file,
        [
            "# comment",
            "-- comment",
            "// comment",
            "plain",
            "key=value=with=equals"
        ]);

        // Act
        KVPfile kvp = new(_app, GetUniqueKey(), file);

        // Assert
        Assert.Equal("", kvp.Value("plain"));
        Assert.Equal("value=with=equals", kvp.Value("key"));
        Assert.Equal(2, kvp.Keys.Count);
    }

    [Fact]
    public void KVPfile_AddAndReload_PersistsNewValue()
    {
        // Arrange
        string group = GetUniqueKey();
        string file = Path.Combine(_app.DataDir, group + ".txt");
        KVPfile kvp = new(_app, group, file);

        // Act
        bool added = kvp.Add("key", "value");
        KVPfile reloaded = new(_app, group, file);

        // Assert
        Assert.True(added);
        Assert.Equal("value", reloaded.Value("key"));
    }

    [Fact]
    public void KVPfile_Remove_DeletesValueFromMemoryAndFile()
    {
        // Arrange
        string group = GetUniqueKey();
        KVPfile kvp = new(_app, group);
        kvp.Add("remove-key", "remove-value");
        string file = Path.Combine(_app.DataDir, "kvp-" + group.ToUpper() + ".txt");

        // Act
        kvp.Remove("remove-key");

        // Assert
        Assert.False(kvp.ContainsKey("remove-key"));
        Assert.DoesNotContain("remove-key=", File.ReadAllText(file));
    }

    [Fact]
    public void KVPfile_InvalidGroup_ThrowsArgumentException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new KVPfile(_app, "invalid/group", Path.Combine(_app.DataDir, GetUniqueKey())));
    }

    [Fact]
    public void KVPmdp_AddAndReload_PersistsNewValue()
    {
        // Arrange
        string group = GetUniqueKey();
        KVPmdp kvp = new(_app, group);
        string key = GetUniqueKey();

        // Act
        bool added = kvp.Add(key, "stored value");
        KVPmdp reloaded = new(_app, group);

        // Assert
        Assert.True(added);
        Assert.Equal("stored value", reloaded.Value(key));
        Assert.Equal(_app.GetMDP().File, reloaded.GetFile());
    }

    private static string GetUniqueKey() =>
        "TEST_" + Guid.NewGuid().ToString("N");
}
