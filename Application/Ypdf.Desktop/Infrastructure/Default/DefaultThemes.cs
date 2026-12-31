using System.Collections.ObjectModel;
using Ypdf.Desktop.Models.Themes;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultThemes
{
    public static WindowTheme Light => new LightWindowTheme();

    public static ObservableCollection<WindowTheme> Get()
    {
        return
        [
            Light
        ];
    }
}
