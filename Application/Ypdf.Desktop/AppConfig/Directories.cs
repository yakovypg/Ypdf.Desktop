using System.IO;
using Ypdf.Core.Config;

namespace Ypdf.Desktop.AppConfig;

internal static class Directories
{
    private const string _configDirectoryName = "Config";
    private const string _defaultVirtualEnvironmentDirectoryName = ".venv";
    private const string _localesDirectoryName = "Locales";
    private const string _themesDirectoryName = "Themes";

    static Directories()
    {
        Config = SafeCombinePaths(CoreDirectories.UserLibConfig, _configDirectoryName);
        DefaultVirtualEnvironment = SafeCombinePaths(CoreDirectories.UserLibConfig, _defaultVirtualEnvironmentDirectoryName);
        Locales = SafeCombinePaths(CoreDirectories.UserLibConfig, _localesDirectoryName);
        Themes = SafeCombinePaths(CoreDirectories.UserLibConfig, _themesDirectoryName);
    }

    internal static string Config { get; }
    internal static string DefaultVirtualEnvironment { get; }
    internal static string Locales { get; }
    internal static string Themes { get; }

    internal static void Prepare()
    {
        CoreDirectories.Prepare();
        CoreDirectories.PrepareDirectory(Config);
        CoreDirectories.PrepareDirectory(Locales);
        CoreDirectories.PrepareDirectory(Themes);
    }

    internal static bool TryPrepare()
    {
        try
        {
            Prepare();
            return true;
        }
        catch
        {
            return false;
        }
    }

    internal static string SafeCombinePaths(string path1, string path2)
    {
        bool hasPath1 = !string.IsNullOrWhiteSpace(path1);
        bool hasPath2 = !string.IsNullOrWhiteSpace(path2);

        if (!hasPath1 && !hasPath2)
            return string.Empty;

        if (!hasPath1)
            return path2;

        if (!hasPath2)
            return path1;

        try
        {
            return Path.Combine(path1, path2);
        }
        catch
        {
            return $"{path1}/{path2}";
        }
    }
}
