using System.Collections.Generic;
using iText.Kernel.Colors;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultColors
{
    private static readonly Dictionary<string, Color> _colors = new()
    {
        { nameof(ColorConstants.BLACK), ColorConstants.BLACK },
        { nameof(ColorConstants.BLUE), ColorConstants.BLUE },
        { nameof(ColorConstants.CYAN), ColorConstants.CYAN },
        { nameof(ColorConstants.DARK_GRAY), ColorConstants.DARK_GRAY },
        { nameof(ColorConstants.GRAY), ColorConstants.GRAY },
        { nameof(ColorConstants.GREEN), ColorConstants.GREEN },
        { nameof(ColorConstants.LIGHT_GRAY), ColorConstants.LIGHT_GRAY },
        { nameof(ColorConstants.MAGENTA), ColorConstants.MAGENTA },
        { nameof(ColorConstants.ORANGE), ColorConstants.ORANGE },
        { nameof(ColorConstants.PINK), ColorConstants.PINK },
        { nameof(ColorConstants.RED), ColorConstants.RED },
        { nameof(ColorConstants.WHITE), ColorConstants.WHITE },
        { nameof(ColorConstants.YELLOW), ColorConstants.YELLOW }
    };

    public static IReadOnlyDictionary<string, Color> Colors => _colors;
}
