using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class SquareBracketContentValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string valueStr = value?.ToString() ?? string.Empty;
        return $"[{valueStr}]";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
