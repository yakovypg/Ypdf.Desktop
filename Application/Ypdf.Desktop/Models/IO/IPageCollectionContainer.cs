using System.Collections.ObjectModel;
using Ypdf.Desktop.Models.Paging;

namespace Ypdf.Desktop.Models.IO;

internal interface IPageCollectionContainer
{
    ObservableCollection<PageHandlingInfo> Pages { get; }
}
