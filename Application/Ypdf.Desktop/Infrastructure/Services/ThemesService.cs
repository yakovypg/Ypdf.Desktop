using System.Collections.ObjectModel;
using Ypdf.Desktop.AppConfig;
using Ypdf.Desktop.Models.Themes;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class ThemesService
{
    public static bool TryLoadThemes(out ObservableCollection<WindowTheme> themes)
    {
        return JsonPackService.TryLoadPacks(Directories.Themes, out themes);
    }
}
