using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Media;

namespace Ypdf.Desktop.Models.Informing;

internal interface IToolExecutionInfo
{
    string? ToolName { get; }
    string? ToolIcon { get; }
    string ToolOutput { get; set; }

    Task ExecutionTask { get; }

    string InputFilesPresenter { get; }

    string? StatusIcon { get; }
    ToolExecutionStatus Status { get; }
    ISolidColorBrush? StatusBrush { get; set; }

    void MakeRunning();
    void MakeCompleted();
    void MakeFaulted();
}
