using System.Threading.Tasks;
using Avalonia.Media;
using Ypdf.Desktop.Infrastructure.Services;
using Ypdf.Desktop.Models.Base;

namespace Ypdf.Desktop.Models.Informing;

internal sealed class ToolExecutionInfo : ReactiveModel, IToolExecutionInfo
{
    private string _inputFilesPresenter = string.Empty;
    private string _toolOutput = string.Empty;
    private string? _statusIcon;
    private ToolExecutionStatus _status;
    private ISolidColorBrush? _statusBrush = Brushes.White;

    public ToolExecutionInfo(string? toolName, string? toolIcon, string inputFilesPresenter, Task executionTask, ToolExecutionStatus taskStatus)
    {
        ToolName = toolName;
        ToolIcon = toolIcon;
        Status = taskStatus;
        ExecutionTask = executionTask;

        InputFilesPresenter = inputFilesPresenter;
        StatusIcon = ToolInfoService.GetExecutionStatusIconName(Status);
    }

    internal delegate void StatusChangedHandler(ToolExecutionStatus newValue);
    public event StatusChangedHandler? StatusChanged;

    public string? ToolName { get; }
    public string? ToolIcon { get; }

    public Task ExecutionTask { get; }

    public string InputFilesPresenter
    {
        get => _inputFilesPresenter;
        set => RaiseAndSetIfChanged(ref _inputFilesPresenter, value);
    }

    public string ToolOutput
    {
        get => _toolOutput;
        set => RaiseAndSetIfChanged(ref _toolOutput, value);
    }

    public string? StatusIcon
    {
        get => _statusIcon;
        private set => RaiseAndSetIfChanged(ref _statusIcon, value);
    }

    public ToolExecutionStatus Status
    {
        get => _status;
        private set
        {
            if (!RaiseAndSetIfChanged(ref _status, value))
                return;

            StatusIcon = ToolInfoService.GetExecutionStatusIconName(value);
            StatusChanged?.Invoke(value);
        }
    }

    public ISolidColorBrush? StatusBrush
    {
        get => _statusBrush;
        set => RaiseAndSetIfChanged(ref _statusBrush, value);
    }

    public void MakeRunning()
    {
        Status = ToolExecutionStatus.Completed;
    }

    public void MakeCompleted()
    {
        Status = ToolExecutionStatus.Completed;
    }

    public void MakeFaulted()
    {
        Status = ToolExecutionStatus.Faulted;
    }
}
