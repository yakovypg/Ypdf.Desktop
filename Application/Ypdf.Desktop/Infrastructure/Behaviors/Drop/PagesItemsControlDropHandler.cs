using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using Avalonia.Xaml.Interactions.DragAndDrop;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Paging;

namespace Ypdf.Desktop.Infrastructure.Behaviors.Drop;

internal sealed class PagesItemsControlDropHandler : DropHandlerBase
{
    public override bool Execute(
        object? sender,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sender is ItemsControl itemsControl &&
               Validate(itemsControl, e, sourceContext, targetContext, true);
    }

    public override bool Validate(
        object? sender,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        object? state)
    {
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sender is ItemsControl itemsControl &&
               Validate(itemsControl, e, sourceContext, targetContext, false);
    }

    private bool Validate(
        ItemsControl itemsControl,
        DragEventArgs e,
        object? sourceContext,
        object? targetContext,
        bool execute)
    {
        ArgumentNullException.ThrowIfNull(itemsControl, nameof(itemsControl));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        return sourceContext is PageHandlingInfo sourceItem &&
               ValidateInternalItem(itemsControl, sourceItem, e, targetContext, execute);
    }

    private bool ValidateInternalItem(ItemsControl itemsControl, PageHandlingInfo sourceItem, DragEventArgs e, object? targetContext, bool execute)
    {
        ArgumentNullException.ThrowIfNull(itemsControl, nameof(itemsControl));
        ArgumentNullException.ThrowIfNull(sourceItem, nameof(sourceItem));
        ArgumentNullException.ThrowIfNull(e, nameof(e));

        Point itemsControlPosition = e.GetPosition(itemsControl);

        if (targetContext is not IPageCollectionContainer pagesContainer ||
            itemsControl.GetVisualAt(itemsControlPosition) is not Control targetControl ||
            targetControl.DataContext is not PageHandlingInfo targetItem)
        {
            return false;
        }

        int sourceItemIndex = pagesContainer.Pages.IndexOf(sourceItem);
        int targetItemIndex = pagesContainer.Pages.IndexOf(targetItem);

        if (sourceItemIndex < 0 || targetItemIndex < 0)
            return false;

        switch (e.DragEffects)
        {
            case DragDropEffects.Move:
                if (execute)
                    MoveItem(pagesContainer.Pages, sourceItemIndex, targetItemIndex);
                return true;

            case DragDropEffects.Link:
                if (execute)
                    SwapItem(pagesContainer.Pages, sourceItemIndex, targetItemIndex);
                return true;

            default:
                return false;
        }
    }
}
