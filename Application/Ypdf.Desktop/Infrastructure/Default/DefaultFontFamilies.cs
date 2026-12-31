using System.Collections.Generic;
using iText.IO.Font.Constants;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultFontFamilies
{
    private static readonly Dictionary<string, string> _fontFamilies = new()
    {
        { nameof(StandardFonts.COURIER), StandardFonts.COURIER },
        { nameof(StandardFonts.COURIER_BOLD), StandardFonts.COURIER_BOLD },
        { nameof(StandardFonts.COURIER_OBLIQUE), StandardFonts.COURIER_OBLIQUE },
        { nameof(StandardFonts.COURIER_BOLDOBLIQUE), StandardFonts.COURIER_BOLDOBLIQUE },
        { nameof(StandardFonts.HELVETICA), StandardFonts.HELVETICA },
        { nameof(StandardFonts.HELVETICA_BOLD), StandardFonts.HELVETICA_BOLD },
        { nameof(StandardFonts.HELVETICA_OBLIQUE), StandardFonts.HELVETICA_OBLIQUE },
        { nameof(StandardFonts.HELVETICA_BOLDOBLIQUE), StandardFonts.HELVETICA_BOLDOBLIQUE },
        { nameof(StandardFonts.SYMBOL), StandardFonts.SYMBOL },
        { nameof(StandardFonts.TIMES_ROMAN), StandardFonts.TIMES_ROMAN },
        { nameof(StandardFonts.TIMES_BOLD), StandardFonts.TIMES_BOLD },
        { nameof(StandardFonts.TIMES_ITALIC), StandardFonts.TIMES_ITALIC },
        { nameof(StandardFonts.TIMES_BOLDITALIC), StandardFonts.TIMES_BOLDITALIC },
        { nameof(StandardFonts.ZAPFDINGBATS), StandardFonts.ZAPFDINGBATS }
    };

    public static IReadOnlyDictionary<string, string> FontFamilies => _fontFamilies;
}
