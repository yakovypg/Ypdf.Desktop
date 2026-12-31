using System;
using System.Linq;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.Xaml.Interactions.DragAndDrop;
using Ypdf.Desktop.Models.IO;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Drop;

internal sealed class FileDropHandler : DropHandlerBase
{
    public override bool Execute(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state)
    {
        return HandleDrop(e, sourceContext, targetContext, execute: true);
    }

    public override bool Validate(object? sender, DragEventArgs e, object? sourceContext, object? targetContext, object? state)
    {
        return HandleDrop(e, sourceContext, targetContext, execute: false);
    }

    private static bool HandleDrop(DragEventArgs e, object? sourceContext, object? targetContext, bool execute)
    {
        if (sourceContext is not null ||
            targetContext is not IFilePathContainer filePathContainer ||
            !e.DataTransfer.Contains(DataFormat.File))
        {
            return false;
        }

        IStorageItem? item = e.DataTransfer.TryGetFiles()?.FirstOrDefault();
        string? path = item?.TryGetLocalPath();

        if (path is null || !path.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            return false;

        if (!execute)
            return true;

        filePathContainer.SetFilePath(path);
        return true;
    }
}
