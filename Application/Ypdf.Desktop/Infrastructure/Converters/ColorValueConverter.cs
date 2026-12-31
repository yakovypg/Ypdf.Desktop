using System;
using System.Globalization;
using System.Linq;
using Avalonia.Data.Converters;
using iText.Kernel.Colors;
using Ypdf.Desktop.Infrastructure.Default;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class ColorValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not Color color)
            throw new NotSupportedException();

        return DefaultColors.Colors.FirstOrDefault(t => t.Value == color).Key;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not string key)
            throw new NotSupportedException();

        _ = DefaultColors.Colors.TryGetValue(key, out Color? color);
        return color;
    }

    public object? Convert(object? value)
    {
        return Convert(value, typeof(object), null, CultureInfo.InvariantCulture);
    }

    public object? ConvertBack(object? value)
    {
        return ConvertBack(value, typeof(object), null, CultureInfo.InvariantCulture);
    }
}
