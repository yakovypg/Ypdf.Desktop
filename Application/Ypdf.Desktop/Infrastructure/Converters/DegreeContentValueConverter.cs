using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class DegreeContentValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string? valueStr = value?.ToString();
        string? prefix = parameter?.ToString();

        return $"{prefix}{valueStr}°";
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
