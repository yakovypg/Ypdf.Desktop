using System.IO;

namespace Ypdf.Desktop.Infrastructure.Services;

internal static class FilePathService
{
    public static bool IsPathToPdf(string? path)
    {
        return path is not null &&
               File.Exists(path) &&
               path.EndsWith(".pdf", System.StringComparison.OrdinalIgnoreCase);
    }
}
