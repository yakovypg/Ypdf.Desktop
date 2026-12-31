using System.Reflection;
using Ypdf.Desktop.Models.Informing;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class AppInfoService
{
    public static AppInfo GetAppInfo()
    {
        AssemblyName assemblyName = Assembly.GetExecutingAssembly().GetName();
        string? name = assemblyName.Name?.ToString();
        string? version = assemblyName.Version?.ToString();

        return new AppInfo(name, version);
    }
}
