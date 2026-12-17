using System.Data;
using CFG2.Utils.AppLib;

namespace CFG2.Utils.AppLib.Tests;

[Collection(AppTestCollection.Name)]
public class AppConfigTests(AppTestFixture fixture)
{
    private readonly App _app = fixture.App;

    [Fact]
    public void AddTempProperty_NewProperty_AddsValueOnlyToCurrentInstance()
    {
        // Arrange
        AppConfig config = new(_app, mdpTable: GetUniqueIdentifier());
        string property = GetUniqueIdentifier();

        // Act
        bool added = config.AddTempProperty(property, "temporary");

        // Assert
        Assert.True(added);
        Assert.True(config.ContainsProperty(property));
        Assert.Equal("temporary", config.GetProperty(property));

        config.Reload();
        Assert.False(config.ContainsProperty(property));
    }

    [Fact]
    public void AddPersistedProperty_NewProperty_SurvivesReload()
    {
        // Arrange
        AppConfig config = new(_app, mdpTable: GetUniqueIdentifier());
        string property = GetUniqueIdentifier();

        // Act
        bool added = config.AddPersistedProperty(property, "persisted");
        config.Reload();

        // Assert
        Assert.True(added);
        Assert.Equal("persisted", config.GetProperty(property));
    }

    [Fact]
    public void AddPersistedProperty_SecureValue_EncryptsStoredValueAndDecryptsOnRead()
    {
        // Arrange
        const string password = "test-password";
        AppConfig config = new(
            _app,
            mdpTable: GetUniqueIdentifier(),
            encryptionPassword: password);
        string property = GetUniqueIdentifier();

        // Act
        config.AddPersistedProperty(property, "secret", secure: true);
        string storedValue = config.GetProperty(property);
        string decryptedValue = config.GetProperty(property, secure: true);

        // Assert
        Assert.NotEqual("secret", storedValue);
        Assert.Equal("secret", decryptedValue);
    }

    [Fact]
    public void AddPersistedProperty_SecureWithoutPassword_ThrowsDataException()
    {
        // Arrange
        AppConfig config = new(_app, mdpTable: GetUniqueIdentifier());

        // Act & Assert
        Assert.Throws<DataException>(() =>
            config.AddPersistedProperty(GetUniqueIdentifier(), "secret", secure: true));
    }

    [Fact]
    public void Reload_ConfigFile_LoadsAndRemoveDeletesProperty()
    {
        // Arrange
        string configFile = GetUniqueIdentifier() + ".cfg";
        string fullPath = Path.Combine(_app.Dir, configFile);
        File.WriteAllText(fullPath, "FILE_PROPERTY=file value\n");
        AppConfig config = new(_app, configFile, GetUniqueIdentifier());

        // Act & Assert
        Assert.Equal("file value", config.GetProperty("FILE_PROPERTY"));
        config.RemoveProperty("FILE_PROPERTY");
        Assert.False(config.ContainsProperty("FILE_PROPERTY"));
        Assert.DoesNotContain("FILE_PROPERTY=", File.ReadAllText(fullPath));
    }

    [Fact]
    public void AddTempProperty_EmptyName_ThrowsArgumentException()
    {
        // Arrange
        AppConfig config = new(_app, mdpTable: GetUniqueIdentifier());

        // Act & Assert
        Assert.Throws<ArgumentException>(() => config.AddTempProperty("", "value"));
    }

    [Fact]
    public void GetFileAndDB_ReturnExpectedPaths()
    {
        // Arrange
        string configFile = GetUniqueIdentifier() + ".cfg";
        AppConfig config = new(_app, configFile, GetUniqueIdentifier());

        // Act & Assert
        Assert.Equal(Path.Combine(_app.Dir, configFile), config.GetFile());
        Assert.Equal(Path.Combine(_app.SyncDir, "MDP.db"), config.GetDB());
    }

    private static string GetUniqueIdentifier() =>
        "TEST_" + Guid.NewGuid().ToString("N");
}
