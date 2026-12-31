using System.Collections.Generic;
using iText.Kernel.Pdf;

namespace Ypdf.Desktop.Infrastructure.Default;

internal static class DefaultEncryptionAlgorithms
{
    private static readonly Dictionary<string, int> _encryptionAlgorithms = new()
    {
        { nameof(EncryptionConstants.ENCRYPTION_AES_128), EncryptionConstants.ENCRYPTION_AES_128 },
        { nameof(EncryptionConstants.ENCRYPTION_AES_256), EncryptionConstants.ENCRYPTION_AES_256 },
        { nameof(EncryptionConstants.STANDARD_ENCRYPTION_40), EncryptionConstants.STANDARD_ENCRYPTION_40 },
        { nameof(EncryptionConstants.STANDARD_ENCRYPTION_128), EncryptionConstants.STANDARD_ENCRYPTION_128 }
    };

    public static IReadOnlyDictionary<string, int> EncryptionAlgorithms => _encryptionAlgorithms;
}
