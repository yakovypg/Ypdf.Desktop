using System.IO;

namespace Ypdf.Desktop.Models.IO;

internal sealed class InputFile : IInputFile
{
    public InputFile(string path)
        : this(new FileInfo(path))
    {
    }

    public InputFile(FileInfo fileInfo)
    {
        File = fileInfo;
    }

    public FileInfo File { get; }
    public InputFile Self => this;
}
