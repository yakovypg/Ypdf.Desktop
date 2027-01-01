using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactions.DragAndDrop;
using Ypdf.Desktop.Infrastructure.Services;
using Ypdf.Desktop.Models.IO;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Drop;

internal sealed class InputFilesListBoxDropHandler : DropHandlerBase
{
    public override bool Execute(
        object? sender,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sender is ListBox listBox &&
               HandleDrop(listBox, e, sourceContext, targetContext, execute: true);
    }

    public override bool Validate(
        object? sender,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sender is ListBox listBox &&
               HandleDrop(listBox, e, sourceContext, targetContext, execute: false);
    }

    private static bool TryConvertToInputFiles(
        IEnumerable<string> paths,
        out IEnumerable<InputFile> inputFiles)
    {
        ArgumentNullException.ThrowIfNull(paths, nameof(paths));

        try
        {
            inputFiles = [.. paths.Select(t => new InputFile(t))];
            return true;
        }
        catch
        {
            inputFiles = [];
            return false;
        }
    }

    private bool HandleDrop(
        ListBox listBox,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        bool execute)
    {
        ArgumentNullException.ThrowIfNull(listBox, nameof(listBox));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sourceContext is InputFile sourceItem
            ? HandleInternalItem(listBox, sourceItem, e, targetContext, execute)
            : HandleExternalItems(listBox, e, targetContext, execute);
    }

    private bool HandleInternalItem(
        ListBox listBox,
        InputFile sourceItem,
        DragEventArgs e,
        object? targetContext,
        bool execute)
    {
        ArgumentNullException.ThrowIfNull(listBox, nameof(listBox));
        ArgumentNullException.ThrowIfNull(sourceItem, nameof(sourceItem));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        Point listBoxPosition = e.GetPosition(listBox);

        if (targetContext is not IFilePathCollectionContainer pathsContainer ||
            listBox.GetVisualAt(listBoxPosition) is not Control targetControl ||
            targetControl.DataContext is not InputFile targetItem)
        {
            return false;
        }

        int sourceItemIndex = pathsContainer.InputFiles.IndexOf(sourceItem);
        int targetItemIndex = pathsContainer.InputFiles.IndexOf(targetItem);

        if (sourceItemIndex < 0 || targetItemIndex < 0)
            return false;

        switch (e.DragEffects)
        {
            case DragDropEffects.Move:
                if (execute)
                    MoveItem(pathsContainer.InputFiles, sourceItemIndex, targetItemIndex);
                return true;

            case DragDropEffects.Link:
                if (execute)
                    SwapItem(pathsContainer.InputFiles, sourceItemIndex, targetItemIndex);
                return true;

            default:
                return false;
        }
    }

    private bool HandleExternalItems(ListBox listBox, DragEventArgs e, object? targetContext, bool execute)
    {
        ArgumentNullException.ThrowIfNull(listBox, nameof(listBox));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        if (targetContext is not IFilePathCollectionContainer pathsContainer ||
            !e.DataTransfer.Contains(DataFormat.File))
        {
            return false;
        }

        IStorageItem[]? storageItems = e.DataTransfer.TryGetFiles();

        if (storageItems is null || storageItems.Length == 0)
            return false;

        string[] paths = storageItems
            .Select(item => item.TryGetLocalPath())
            .Where(path => !string.IsNullOrEmpty(path))
            .ToArray()!;

        if (paths.Length == 0 || paths.Any(p => !FilePathService.IsPathToPdf(p)))
            return false;

        Point listBoxPosition = e.GetPosition(listBox);
        Control? targetControl = listBox.GetVisualAt(listBoxPosition) as Control;

        int targetIndex = targetControl?.DataContext is InputFile targetItem
            ? pathsContainer.InputFiles.IndexOf(targetItem)
            : 0;

        if (targetIndex < 0)
            return false;

        if (!execute)
            return true;

        IEnumerable<string> reversedPaths = paths
            .AsEnumerable()
            .Reverse();

        if (!TryConvertToInputFiles(reversedPaths, out IEnumerable<InputFile> inputFiles))
            return false;

        foreach (InputFile inputFile in inputFiles)
        {
            InsertItem(pathsContainer.InputFiles, inputFile, targetIndex);
        }

        return true;
    }
}
