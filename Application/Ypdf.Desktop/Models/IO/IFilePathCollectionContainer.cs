using System.Collections.ObjectModel;

namespace Ypdf.Desktop.Models.IO;

internal interface IFilePathCollectionContainer
{
    ObservableCollection<InputFile> InputFiles { get; }
}
