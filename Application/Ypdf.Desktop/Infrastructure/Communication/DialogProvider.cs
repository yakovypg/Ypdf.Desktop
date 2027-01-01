using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using Ypdf.Desktop.Infrastructure.Search;

namespace Ypdf.Desktop.Infrastructure.Communication;

internal static class DialogProvider
{
    private static readonly FilePickerFileType _allFilesFilter = new("All files")
    {
        Patterns = ["*"]
    };

    private static readonly FilePickerFileType _textFilter = new("Text files")
    {
        Patterns = ["*.txt"],
        MimeTypes = ["text/plain"]
    };

    private static readonly FilePickerFileType _jpgFilter = new("JPG Images")
    {
        Patterns = ["*.jpg", "*.jpeg"],
        MimeTypes = ["image/jpeg"]
    };

    private static readonly FilePickerFileType _pngFilter = new("PNG Images")
    {
        Patterns = ["*.png"],
        MimeTypes = ["image/png"]
    };

    private static readonly FilePickerFileType _imagesFilter = new("Images")
    {
        Patterns = ["*.jpg", "*.jpeg", "*.png", "*.bmp", "*.gif", "*.tiff"],
        MimeTypes = ["image/*"]
    };

    private static readonly FilePickerFileType _pdfFilter = new("PDF Documents")
    {
        Patterns = ["*.pdf"],
        MimeTypes = ["application/pdf"]
    };

    public static IReadOnlyList<FilePickerFileType> AllFilesFilters => [_allFilesFilter];

    public static IReadOnlyList<FilePickerFileType> TextFilters => [_textFilter];

    public static IReadOnlyList<FilePickerFileType> ImageFilters => [_jpgFilter, _pngFilter, _imagesFilter];

    public static IReadOnlyList<FilePickerFileType> PdfFilters => [_pdfFilter];

    public static async Task<string[]?> GetInputFilePaths(
        bool allowMultiple = false,
        IEnumerable<FilePickerFileType>? filters = null)
    {
        if (WindowFinder.FindMainWindow() is not Window mainWindow)
            return null;

        var options = new FilePickerOpenOptions()
        {
            Title = allowMultiple ? "Select input files" : "Select input file",
            AllowMultiple = allowMultiple,
            FileTypeFilter = filters?.ToList()
        };

        IReadOnlyList<IStorageFile> files = await mainWindow.StorageProvider.OpenFilePickerAsync(options);

        if (files.Count == 0)
            return null;

        return files
            .Select(file => file.TryGetLocalPath())
            .Where(path => !string.IsNullOrEmpty(path))
            .ToArray()!;
    }

    public static Task<string[]?> GetPdfFilePaths(bool allowMultiple = false)
    {
        return GetInputFilePaths(allowMultiple, [_pdfFilter]);
    }

    public static Task<string[]?> GetTextFilePaths(bool allowMultiple = false)
    {
        return GetInputFilePaths(allowMultiple, [_textFilter]);
    }

    public static Task<string[]?> GetImageFilePaths(bool allowMultiple = false)
    {
        return GetInputFilePaths(allowMultiple, [_imagesFilter]);
    }

    public static async Task<string?> GetOutputFilePath(
        string? initialFileName = null,
        IEnumerable<FilePickerFileType>? filters = null)
    {
        if (WindowFinder.FindMainWindow() is not Window mainWindow)
            return null;

        IReadOnlyList<string>? firstFilterPatterns = filters?.FirstOrDefault()?.Patterns;

        string? defaultExtension = firstFilterPatterns is not null && firstFilterPatterns.Count > 0
            ? firstFilterPatterns[0].TrimStart('*', '.')
            : null;

        var options = new FilePickerSaveOptions()
        {
            Title = "Select output file path",
            SuggestedFileName = initialFileName,
            FileTypeChoices = filters?.ToList(),
            DefaultExtension = defaultExtension
        };

        IStorageFile? file = await mainWindow.StorageProvider
            .SaveFilePickerAsync(options);

        return file?.TryGetLocalPath();
    }

    public static async Task<string?> GetOutputDirectoryPath()
    {
        if (WindowFinder.FindMainWindow() is not Window mainWindow)
            return null;

        var options = new FolderPickerOpenOptions()
        {
            Title = "Select output directory path",
            AllowMultiple = false
        };

        IReadOnlyList<IStorageFolder> folders = await mainWindow.StorageProvider
            .OpenFolderPickerAsync(options);

        return folders.Count > 0
            ? folders[0].TryGetLocalPath()
            : null;
    }
}
