using System;
using System.Collections.Generic;
using iText.Layout.Properties;
using Ypdf.Core.Design.Borders;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class EnumValues
{
    public static IReadOnlyList<TextAlignment> TextAlignments => Enum.GetValues<TextAlignment>();
    public static IReadOnlyList<TabAlignment> TabAlignments => Enum.GetValues<TabAlignment>();
    public static IReadOnlyList<HorizontalAlignment> HorizontalAlignments => Enum.GetValues<HorizontalAlignment>();
    public static IReadOnlyList<VerticalAlignment> VerticalAlignments => Enum.GetValues<VerticalAlignment>();
    public static IReadOnlyList<BorderType> BorderTypes => Enum.GetValues<BorderType>();
}
