using System;
using iText.Kernel.Colors;

namespace Ypdf.Desktop.Infrastructure.Converters;

internal static class ColorConverter
{
    internal static (float R, float G, float B) ToRgb(Color color)
    {
        float[] components = color.GetColorValue();

        return components.Length switch
        {
            1 => (components[0], components[0], components[0]),
            3 => (components[0], components[1], components[2]),

            _ => throw new NotSupportedException("Color space is not supported.")
        };
    }

    internal static (byte R, byte G, byte B) ToRgbBytes(Color color)
    {
        (float r, float g, float b) = ToRgb(color);
        return checked(((byte)r, (byte)g, (byte)b));
    }
}
