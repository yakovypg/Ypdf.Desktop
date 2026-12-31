using System.Collections.Generic;
using iText.IO.Font;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultPdfEncodings
{
    private static readonly Dictionary<string, string> _encodings = new()
    {
        { nameof(PdfEncodings.CP1250), PdfEncodings.CP1250 },
        { nameof(PdfEncodings.CP1252), PdfEncodings.CP1252 },
        { nameof(PdfEncodings.CP1253), PdfEncodings.CP1253 },
        { nameof(PdfEncodings.CP1257), PdfEncodings.CP1257 },
        { nameof(PdfEncodings.IDENTITY_H), PdfEncodings.IDENTITY_H },
        { nameof(PdfEncodings.IDENTITY_V), PdfEncodings.IDENTITY_V },
        { nameof(PdfEncodings.MACROMAN), PdfEncodings.MACROMAN },
        { nameof(PdfEncodings.PDF_DOC_ENCODING), PdfEncodings.PDF_DOC_ENCODING },
        { nameof(PdfEncodings.SYMBOL), PdfEncodings.SYMBOL },
        { nameof(PdfEncodings.UNICODE_BIG), PdfEncodings.UNICODE_BIG },
        { nameof(PdfEncodings.UNICODE_BIG_UNMARKED), PdfEncodings.UNICODE_BIG_UNMARKED },
        { nameof(PdfEncodings.UTF8), PdfEncodings.UTF8 },
        { nameof(PdfEncodings.WINANSI), PdfEncodings.WINANSI },
        { nameof(PdfEncodings.ZAPFDINGBATS), PdfEncodings.ZAPFDINGBATS }
    };

    public static IReadOnlyDictionary<string, string> Encodings => _encodings;
}
