# CFG2.Utils.LogLib

An opinionated logger. Those opinions include, but are not limited to:

- A logger should be *simple* to configure (just ```dotnet add package CFG2.LogLib```)
- A logger should be *simple* to use (see example)
- A logger should default as much as possible (see opinions above)

Note: It is highly recommended to include an AssemblyTitle and AssemblyName in your project file (ex: MyApp.csproj)

```
  <PropertyGroup>
    <!-- Other properties -->
    <AssemblyTitle>MyApp</AssemblyTitle>
    <AssemblyName>MyApp</AssemblyName>
    <!-- Other properties -->
  </PropertyGroup>
```

## Usage Examples

*Recommended* Usage (With AppLib)
```
using CFG2.Utils.AppLib;

public class MyApp
{
    public static App app = new();

    static void Main(string[] args)
    {
        app.Log("Hello");
        MyUtil.Something();
    }
}

public class MyUtil
{
    public static void Something()
    {
        MyApp.app.Log("Hello");
    }
}
```

Using LogLib independently (Without AppLib)
```
using CFG2.Utils.LogLib;

public class Program
{
    private static readonly Logger logger = Logger.Instance(@"C:\My\App");

    static void Main(string[] args)
    {
        logger.Warn("Hello");
    }
}
```

Using Trace without having an instance of a Logger
```
using CFG2.Utils.LogLib;

public class Program
{
    static void Main(string[] args)
    {
        Logger.Trace("Hello");
    }
}
```

## Release Notes

### 1.1.0
- The target framework is now net10.0, updated from net9.0.

### 1.0.5
- Refactored to allow printing timestamp and level for Trace messages (now the default)

### 1.0.4
- Added cleanup of old log entries via optional retentionDays param (defaults to 30)

### 1.0.0
- Initial Release