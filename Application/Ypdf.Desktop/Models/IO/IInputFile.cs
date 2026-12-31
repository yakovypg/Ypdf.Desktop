using System.IO;

namespace Ypdf.Desktop.Models.IO;

internal interface IInputFile
{
    FileInfo File { get; }
    InputFile Self { get; }
}
