using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class ExtractImagesViewModel : PdfToolViewModel, IFilePathContainer
{
    private bool _isInputFilePathSelected;
    private bool _isOutputDirectoryPathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputDirectoryPath = string.Empty;

    // Constructor for Designer
    public ExtractImagesViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public ExtractImagesViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        ExecuteCommand = new RelayCommand(ExecuteTool);
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputDirectoryPathCommand = new RelayCommand(SelectOutputDirectoryPath);
    }

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputDirectoryPathCommand { get; }

    public bool IsInputFilePathSelected
    {
        get => _isInputFilePathSelected;
        private set => SetProperty(ref _isInputFilePathSelected, value);
    }

    public bool IsOutputDirectoryPathSelected
    {
        get => _isOutputDirectoryPathSelected;
        private set => SetProperty(ref _isOutputDirectoryPathSelected, value);
    }

    public string InputFilePath
    {
        get => _inputFilePath;
        private set
        {
            SetProperty(ref _inputFilePath, value);
            IsInputFilePathSelected = !string.IsNullOrEmpty(value);
        }
    }

    public string OutputDirectoryPath
    {
        get => _outputDirectoryPath;
        private set
        {
            SetProperty(ref _outputDirectoryPath, value);
            IsOutputDirectoryPathSelected = !string.IsNullOrEmpty(value);
        }
    }

    protected override ToolType ToolType => ToolType.ExtractImages;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        var tool = new ExtractImagesTool();

        return new Task(() =>
        {
            tool.Execute(InputFilePath, OutputDirectoryPath);
        });
    }

    protected override void Reset()
    {
        InputFilePath = string.Empty;
        OutputDirectoryPath = string.Empty;
    }

    private bool SetInputFilePath(string path)
    {
        if (!File.Exists(path))
            return false;

        if (!IsPathToPdf(path))
        {
            string message = $"{SettingsVM.Locale.FileNotPdfMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return false;
        }

        InputFilePath = path;
        return true;
    }

    private void SelectInputFilePath()
    {
        _ = DialogProvider.GetPdfFilePaths(false).ContinueWith(t =>
        {
            if (t.Result is null || t.Result.Length == 0)
                return;

            Dispatcher.UIThread.Post(() => SetInputFilePath(t.Result[0]));
        });
    }

    private void SelectOutputDirectoryPath()
    {
        _ = DialogProvider.GetOutputDirectoryPath().ContinueWith(t =>
        {
            if (t.Result is not null && !string.IsNullOrEmpty(t.Result) && Directory.Exists(t.Result))
                OutputDirectoryPath = t.Result;
        });
    }
}
