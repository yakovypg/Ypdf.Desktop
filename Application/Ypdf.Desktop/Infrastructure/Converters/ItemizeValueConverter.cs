using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class ItemizeValueConverter : IValueConverter
{
    private const string _prefix = "• ";

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string valueStr = value?.ToString() ?? string.Empty;
        string prefix = parameter?.ToString() ?? _prefix;

        return $"{prefix}{valueStr}";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string valueStr = value?.ToString() ?? string.Empty;
        string prefix = parameter?.ToString() ?? _prefix;

        return valueStr[prefix.Length..];
    }
}
