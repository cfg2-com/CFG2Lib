using CFG2.Utils.AppLib;
using Microsoft.Data.Sqlite;

namespace CFG2.Utils.AppLib.Tests;

public sealed class AppTestFixture : IDisposable
{
    private readonly string? _previousSyncDriveHome;

    public AppTestFixture()
    {
        RootDir = Path.Combine(Path.GetTempPath(), "CFG2.AppLib.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(RootDir);

        _previousSyncDriveHome = Environment.GetEnvironmentVariable("SYNC_DRIVE_HOME");
        Environment.SetEnvironmentVariable("SYNC_DRIVE_HOME", RootDir);

        string appName = "App-" + Guid.NewGuid().ToString("N");
        string baseDir = "Base-" + Guid.NewGuid().ToString("N");
        App = new App(appName, baseDir: baseDir);
    }

    public string RootDir { get; }

    public App App { get; }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("SYNC_DRIVE_HOME", _previousSyncDriveHome);
        SqliteConnection.ClearAllPools();
        if (Directory.Exists(RootDir))
        {
            Directory.Delete(RootDir, recursive: true);
        }
    }
}

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class AppTestCollection : ICollectionFixture<AppTestFixture>
{
    public const string Name = "AppLib tests";
}
