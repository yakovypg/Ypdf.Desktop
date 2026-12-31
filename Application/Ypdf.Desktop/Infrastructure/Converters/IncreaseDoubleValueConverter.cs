using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class IncreaseDoubleValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not double sourceValue)
            throw new NotSupportedException();

        double delta = parameter is not null
            ? System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture)
            : 0;

        return sourceValue + delta;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not double sourceValue)
            throw new NotSupportedException();

        double delta = parameter is not null
            ? System.Convert.ToDouble(parameter, CultureInfo.InvariantCulture)
            : 0;

        return sourceValue - delta;
    }
}
