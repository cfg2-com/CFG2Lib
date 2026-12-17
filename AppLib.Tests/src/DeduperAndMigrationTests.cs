using CFG2.Utils.AppLib;

namespace CFG2.Utils.AppLib.Tests;

[Collection(AppTestCollection.Name)]
public class DeduperAndMigrationTests(AppTestFixture fixture)
{
    private readonly App _app = fixture.App;

    [Fact]
    public void Deduper_FileStorage_AddReloadAndRemove_PersistsItems()
    {
        // Arrange
        string name = GetUniqueIdentifier();
        Deduper deduper = new(_app, name, useMDP: false);
        string item = GetUniqueIdentifier();

        // Act
        deduper.AddItem(item);
        deduper.Reload();

        // Assert
        Assert.True(deduper.ContainsKey(item));
        Assert.Equal(
            Path.Combine(_app.DataDir, "dedup-" + name.ToUpper() + ".txt"),
            deduper.GetFile());

        deduper.RemoveItem(item);
        Assert.False(deduper.ContainsKey(item));
    }

    [Fact]
    public void Deduper_MdpStorage_AddAndReload_PersistsItems()
    {
        // Arrange
        Deduper deduper = new(_app, GetUniqueIdentifier());
        string item = GetUniqueIdentifier();

        // Act
        deduper.AddItem(item);
        deduper.Reload();

        // Assert
        Assert.True(deduper.UseMDP);
        Assert.True(deduper.ContainsKey(item));
        Assert.Equal(_app.GetMDP().File, deduper.GetFile());
    }

    [Fact]
    public void MigrateFile_LegacyFile_MovesToNewPath()
    {
        // Arrange
        string legacyFile = Path.Combine(_app.DataDir, GetUniqueIdentifier());
        string newFile = Path.Combine(_app.DataDir, GetUniqueIdentifier());
        File.WriteAllText(legacyFile, "legacy");

        // Act
        bool result = MigrationUtils.MigrateFile(legacyFile, newFile);

        // Assert
        Assert.True(result);
        Assert.False(File.Exists(legacyFile));
        Assert.Equal("legacy", File.ReadAllText(newFile));
    }

    [Fact]
    public void MigrateFile_ExistingDestination_ReturnsSuccessWithoutReplacingIt()
    {
        // Arrange
        string legacyFile = Path.Combine(_app.DataDir, GetUniqueIdentifier());
        string newFile = Path.Combine(_app.DataDir, GetUniqueIdentifier());
        File.WriteAllText(legacyFile, "legacy");
        File.WriteAllText(newFile, "current");

        // Act
        bool result = MigrationUtils.MigrateFile(legacyFile, newFile);

        // Assert
        Assert.True(result);
        Assert.True(File.Exists(legacyFile));
        Assert.Equal("current", File.ReadAllText(newFile));
    }

    [Fact]
    public void MigrateAppConfigFile_LegacyConfig_MovesAndReloadsProperties()
    {
        // Arrange
        string configFile = GetUniqueIdentifier() + ".cfg";
        string legacyFile = Path.Combine(_app.DataDir, GetUniqueIdentifier() + ".cfg");
        File.WriteAllText(legacyFile, "MIGRATED_PROPERTY=value\n");
        AppConfig config = new(_app, configFile, GetUniqueIdentifier());

        // Act
        bool result = MigrationUtils.MigrateAppConfigFile(legacyFile, config);

        // Assert
        Assert.True(result);
        Assert.False(File.Exists(legacyFile));
        Assert.Equal("value", config.GetProperty("MIGRATED_PROPERTY"));
    }

    [Fact]
    public void MigrateDeduper_LegacyItems_ImportsIntoMdpAndDeletesLegacyFile()
    {
        // Arrange
        string legacyFile = Path.Combine(_app.DataDir, GetUniqueIdentifier() + ".txt");
        Deduper deduper = new(_app, GetUniqueIdentifier());
        File.WriteAllLines(legacyFile,
        [
            "# comment",
            "",
            "first-item",
            "second-item"
        ]);

        // Act
        bool result = MigrationUtils.MigrateDeduper(legacyFile, deduper);

        // Assert
        Assert.True(result);
        Assert.False(File.Exists(legacyFile));
        Assert.True(deduper.ContainsKey("first-item"));
        Assert.True(deduper.ContainsKey("second-item"));
    }

    private static string GetUniqueIdentifier() =>
        "TEST_" + Guid.NewGuid().ToString("N");
}
