using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Ypdf.Desktop.Infrastructure.Extensions;

internal static class ObservableCollectionExtensions
{
    internal static void RemoveMany<T>(this ObservableCollection<T> collection, IEnumerable<T>? items)
    {
        ArgumentNullException.ThrowIfNull(collection, nameof(collection));

        foreach (T item in items ?? [])
        {
            collection.Remove(item);
        }
    }
}
