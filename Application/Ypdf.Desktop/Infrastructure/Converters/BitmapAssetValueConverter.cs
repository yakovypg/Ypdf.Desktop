using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class BitmapAssetValueConverter : IValueConverter
{
    public const string AVALONIAASSETSPATHPREFIX = "avares://";

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (!targetType.IsAssignableFrom(typeof(Bitmap)) || value is not string path)
            throw new NotSupportedException();

        if (string.IsNullOrEmpty(path))
            return null;

        if (!path.StartsWith(AVALONIAASSETSPATHPREFIX, StringComparison.Ordinal))
        {
            string? assemblyName = Assembly.GetEntryAssembly()?.GetName().Name;
            path = $"{AVALONIAASSETSPATHPREFIX}{assemblyName}/{path}";
        }

        Uri uri = new(path);
        Stream? assetStream = AssetLoader.Exists(uri) ? AssetLoader.Open(uri) : null;

        return assetStream is not null
            ? new Bitmap(assetStream)
            : throw new FileNotFoundException(path);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
