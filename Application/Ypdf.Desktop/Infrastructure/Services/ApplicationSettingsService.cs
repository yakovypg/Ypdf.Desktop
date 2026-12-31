using System;
using System.IO;
using Newtonsoft.Json;
using Ypdf.Core.Runtime.Python;
using Ypdf.Desktop.AppConfig;
using Ypdf.Desktop.Models.Settings;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class ApplicationSettingsService
{
    public static void Load(out ApplicationSettings config)
    {
        string path = FilePaths.Config;
        string json = File.ReadAllText(path);

        config = JsonConvert.DeserializeObject<ApplicationSettings>(json) ?? new ApplicationSettings();
        RecoverIfNecessary(config);
    }

    public static void Save(ApplicationSettings config)
    {
        string path = FilePaths.Config;
        string json = JsonConvert.SerializeObject(config);

        File.WriteAllText(path, json);
    }

    public static void SaveNotNullValues(ApplicationSettings updates)
    {
        Load(out ApplicationSettings oldConfig);
        oldConfig.UpdateNotNullValues(updates);
        Save(oldConfig);
    }

    public static bool TryLoad(out ApplicationSettings config)
    {
        try
        {
            Load(out config);
            return true;
        }
        catch
        {
            config = new ApplicationSettings();
            return false;
        }
    }

    public static bool TrySave(ApplicationSettings config)
    {
        try
        {
            Save(config);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static bool TrySaveNotNullValues(ApplicationSettings config)
    {
        try
        {
            SaveNotNullValues(config);
            return true;
        }
        catch
        {
            return false;
        }
    }

    private static string GetDefaultPythonAlias()
    {
        PythonDetector.DetectPythonAlias(out string pythonAlias);
        return pythonAlias;
    }

    private static string GetDefaultVirtualEnvironmentPath()
    {
        return Directories.DefaultVirtualEnvironment;
    }

    private static void RecoverIfNecessary(ApplicationSettings config)
    {
        ArgumentNullException.ThrowIfNull(config, nameof(config));

        if (string.IsNullOrWhiteSpace(config.PythonAlias))
            config.PythonAlias = GetDefaultPythonAlias();

        if (string.IsNullOrWhiteSpace(config.VirtualEnvironmentPath))
            config.VirtualEnvironmentPath = GetDefaultVirtualEnvironmentPath();
    }
}
