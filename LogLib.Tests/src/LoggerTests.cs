using CFG2.Utils.LogLib;

namespace CFG2.Utils.LogLib.Tests;

public class LoggerTests : IDisposable
{
    private readonly string _tempDir =
        Path.Combine(Path.GetTempPath(), "CFG2.LogLib.Tests", Guid.NewGuid().ToString("N"));

    public LoggerTests()
    {
        Directory.CreateDirectory(_tempDir);
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    [Fact]
    public void Instance_ExistingDirectory_CreatesExpectedPaths()
    {
        // Arrange
        string filename = GetUniqueFilename();

        // Act
        Logger logger = Logger.Instance(_tempDir, filename: filename);

        // Assert
        string expectedDir = Path.Combine(_tempDir, "Logs");
        Assert.Equal(filename, logger.GetFilename());
        Assert.Equal(expectedDir, logger.GetDir());
        Assert.Equal(Path.Combine(expectedDir, filename), logger.GetFile());
        Assert.True(Directory.Exists(expectedDir));
    }

    [Fact]
    public void Instance_MissingDirectory_ThrowsDirectoryNotFoundException()
    {
        // Arrange
        string missingDir = Path.Combine(_tempDir, "missing");

        // Act & Assert
        Assert.Throws<DirectoryNotFoundException>(() =>
            Logger.Instance(missingDir, filename: GetUniqueFilename()));
    }

    [Fact]
    public void Instance_AppNameWithoutFilename_UsesAppNameForLogFilename()
    {
        // Arrange
        string appName = "TestApp-" + Guid.NewGuid().ToString("N");

        // Act
        Logger logger = Logger.Instance(_tempDir, appName: appName);

        // Assert
        Assert.Equal(appName + ".log", logger.GetFilename());
    }

    [Theory]
    [InlineData("DEBUG")]
    [InlineData("INFO")]
    [InlineData("WARN")]
    [InlineData("ERROR")]
    public void LogMethods_Message_WritesExpectedLevelToFile(string level)
    {
        // Arrange
        string message = "Test " + level;
        Logger logger = Logger.Instance(_tempDir, filename: GetUniqueFilename());

        // Act
        switch (level)
        {
            case "DEBUG":
                logger.Debug(message);
                break;
            case "INFO":
                logger.Log(message);
                break;
            case "WARN":
                logger.Warn(message);
                break;
            case "ERROR":
                logger.Error(message);
                break;
        }

        // Assert
        string line = Assert.Single(File.ReadAllLines(logger.GetFile()));
        Assert.Matches(
            @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} : " +
            level.PadRight(5) +
            @" : " +
            message +
            "$",
            line);
    }

    [Fact]
    public void Instance_RetentionEnabled_RemovesEntriesBeforeFirstRecentEntry()
    {
        // Arrange
        string filename = GetUniqueFilename();
        string logDir = Path.Combine(_tempDir, "Logs");
        string logFile = Path.Combine(logDir, filename);
        Directory.CreateDirectory(logDir);
        string recentTimestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        File.WriteAllLines(logFile,
        [
            "2000-01-01 00:00:00 : INFO  : old entry",
            "not a timestamp",
            recentTimestamp + " : INFO  : recent entry",
            "entry after recent"
        ]);

        // Act
        Logger.Instance(_tempDir, retentionDays: 30, filename: filename);

        // Assert
        Assert.Equal(
        [
            recentTimestamp + " : INFO  : recent entry",
            "entry after recent"
        ],
        File.ReadAllLines(logFile));
    }

    [Fact]
    public void Instance_RetentionDisabled_PreservesExistingEntries()
    {
        // Arrange
        string filename = GetUniqueFilename();
        string logDir = Path.Combine(_tempDir, "Logs");
        string logFile = Path.Combine(logDir, filename);
        Directory.CreateDirectory(logDir);
        const string existingEntry = "2000-01-01 00:00:00 : INFO  : old entry";
        File.WriteAllText(logFile, existingEntry);

        // Act
        Logger.Instance(_tempDir, retentionDays: 0, filename: filename);

        // Assert
        Assert.Equal(existingEntry, File.ReadAllText(logFile));
    }

    [Fact]
    public void Trace_Default_WritesTimestampAndLevelToConsole()
    {
        // Arrange
        using StringWriter output = new();
        TextWriter originalOutput = Console.Out;
        Console.SetOut(output);

        try
        {
            // Act
            Logger.Trace("trace message");
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        // Assert
        string line = Assert.Single(output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        Assert.Matches(
            @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2} : TRACE : trace message$",
            line);
    }

    [Fact]
    public void Trace_MessageOnly_WritesOnlyMessageToConsole()
    {
        // Arrange
        using StringWriter output = new();
        TextWriter originalOutput = Console.Out;
        Console.SetOut(output);

        try
        {
            // Act
            Logger.Trace("trace message", msgOnly: true);
        }
        finally
        {
            Console.SetOut(originalOutput);
        }

        // Assert
        Assert.Equal("trace message" + Environment.NewLine, output.ToString());
    }

    private static string GetUniqueFilename() =>
        Guid.NewGuid().ToString("N") + ".log";
}
