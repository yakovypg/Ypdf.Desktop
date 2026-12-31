using System.Collections.ObjectModel;
using Ypdf.Desktop.AppConfig;
using Ypdf.Desktop.Models.Localization;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class LocalesService
{
    public static bool TryLoadLocales(out ObservableCollection<Locale> locales)
    {
        return JsonPackService.TryLoadPacks(Directories.Locales, out locales);
    }
}
