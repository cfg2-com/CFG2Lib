using CFG2.Utils.AppLib;

namespace CFG2.Utils.AppLib.Tests;

[Collection(AppTestCollection.Name)]
public class AppTests(AppTestFixture fixture)
{
    private readonly App _app = fixture.App;

    [Fact]
    public void Constructor_ExplicitSettings_CreatesExpectedDirectoryStructure()
    {
        // Act & Assert
        Assert.True(Directory.Exists(_app.Dir));
        Assert.True(Directory.Exists(_app.DataDir));
        Assert.True(Directory.Exists(_app.LogDir));
        Assert.True(Directory.Exists(_app.BackupDir));
        Assert.True(Directory.Exists(_app.SoftDeleteDir));
        Assert.True(Directory.Exists(_app.BackupBaseDir));
        Assert.True(Directory.Exists(_app.BackupRootDir));
        Assert.True(Directory.Exists(_app.InboxDir));
        Assert.True(Directory.Exists(_app.TempDir));
        Assert.StartsWith(_app.Dir, _app.LogFile);
        Assert.Equal(30, _app.RetentionDays);
        Assert.Equal(fixture.RootDir, _app.SyncDir);
    }

    [Theory]
    [InlineData("INFO")]
    [InlineData("WARN")]
    [InlineData("ERROR")]
    public void LogMethods_Message_WritesExpectedLevelToLogFile(string level)
    {
        // Arrange
        string message = Guid.NewGuid().ToString("N");

        // Act
        switch (level)
        {
            case "INFO":
                _app.Log(message);
                break;
            case "WARN":
                _app.Warn(message);
                break;
            case "ERROR":
                _app.Error(message);
                break;
        }

        // Assert
        string[] lines = File.ReadAllLines(_app.LogFile);
        Assert.Contains(lines, line => line.Contains(" : " + level.PadRight(5) + " : " + message));
    }

    [Fact]
    public void SoftDeleteFile_ExistingFile_MovesFileAndPreservesContents()
    {
        // Arrange
        string source = Path.Combine(_app.DataDir, Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(source, "soft delete contents");

        // Act
        bool result = _app.SoftDeleteFile(source);

        // Assert
        string destination = Path.Combine(_app.SoftDeleteDir, Path.GetFileName(source));
        Assert.True(result);
        Assert.False(File.Exists(source));
        Assert.Equal("soft delete contents", File.ReadAllText(destination));
    }

    [Fact]
    public void SoftDeleteFile_ExistingDestination_UsesUniqueFilename()
    {
        // Arrange
        string filename = Guid.NewGuid().ToString("N") + ".txt";
        string source = Path.Combine(_app.DataDir, filename);
        string firstDestination = Path.Combine(_app.SoftDeleteDir, filename);
        File.WriteAllText(source, "first");
        File.WriteAllText(firstDestination, "already present");

        // Act
        bool result = _app.SoftDeleteFile(source);

        // Assert
        string expectedDestination = Path.Combine(
            _app.SoftDeleteDir,
            Path.GetFileNameWithoutExtension(filename) + " 1" + Path.GetExtension(filename));
        Assert.True(result);
        Assert.Equal("already present", File.ReadAllText(firstDestination));
        Assert.Equal("first", File.ReadAllText(expectedDestination));
    }

    [Fact]
    public void SoftDeleteFile_MissingFile_ReturnsTrue()
    {
        // Arrange
        string source = Path.Combine(_app.DataDir, "missing-" + Guid.NewGuid().ToString("N"));

        // Act & Assert
        Assert.True(_app.SoftDeleteFile(source));
    }

    [Fact]
    public void CleanupSoftDeleteDirectory_RetentionEnabled_DeletesOnlyOldFiles()
    {
        // Arrange
        string oldFile = Path.Combine(_app.SoftDeleteDir, Guid.NewGuid().ToString("N"));
        string recentFile = Path.Combine(_app.SoftDeleteDir, Guid.NewGuid().ToString("N"));
        File.WriteAllText(oldFile, "old");
        File.WriteAllText(recentFile, "recent");
        File.SetLastWriteTime(oldFile, DateTime.Now.AddDays(-31));

        // Act
        _app.CleanupSoftDeleteDirectory(30);

        // Assert
        Assert.False(File.Exists(oldFile));
        Assert.True(File.Exists(recentFile));
    }

    [Fact]
    public void GetMDP_MultipleCalls_ReturnsSameDatabase()
    {
        // Act
        var first = _app.GetMDP();
        var second = _app.GetMDP();

        // Assert
        Assert.Same(first, second);
        Assert.Equal(Path.Combine(_app.SyncDir, "MDP.db"), first.File);
    }
}
