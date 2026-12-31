using System;
using System.Globalization;

using Avalonia.Controls;
using Avalonia.Data.Converters;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal sealed class DoubleToGridLengthValueConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not double sourceValue)
            throw new NotSupportedException();

        return new GridLength(sourceValue);
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is null)
            return null;

        if (value is not GridLength gridLength)
            throw new NotSupportedException();

        return gridLength.Value;
    }
}
