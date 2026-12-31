using System.Globalization;
using Avalonia.Media;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class ColorService
{
    public static string GetHex(Color color)
    {
        string a = color.A.ToString("X2", CultureInfo.InvariantCulture);
        string r = color.R.ToString("X2", CultureInfo.InvariantCulture);
        string g = color.G.ToString("X2", CultureInfo.InvariantCulture);
        string b = color.B.ToString("X2", CultureInfo.InvariantCulture);

        return $"#{a}{r}{g}{b}";
    }
}
