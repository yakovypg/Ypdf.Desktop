using System.Collections.ObjectModel;
using Ypdf.Desktop.Models.Localization;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultLocales
{
    public static Locale English => new English();

    public static ObservableCollection<Locale> Get()
    {
        return
        [
            English
        ];
    }
}
