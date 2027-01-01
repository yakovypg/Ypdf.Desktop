using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Enumeration;
using Ypdf.Core.Informing;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.Enumeration;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class SplitViewModel : PdfToolViewModel, IFilePathContainer
{
    private int _filePages;
    private bool _isInputFileSelected;
    private string _inputFilePath = string.Empty;
    private string _outputDirectoryPath = string.Empty;

    // Constructor for Designer
    public SplitViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public SplitViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        PageRanges = new ObservableCollection<IRange>();

        ExecuteCommand = new RelayCommand(ExecuteTool);
        ResetCommand = new RelayCommand(Reset);
        SelectFileCommand = new RelayCommand(SelectFile);
        SelectOutputDirectoryCommand = new RelayCommand(SelectOutputDirectory);
        AddPageRangeCommand = new RelayCommand(AddPageRange);
        DeletePageRangeCommand = new RelayCommand<IRange>(DeletePageRange);
    }

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectFileCommand { get; }
    public IRelayCommand SelectOutputDirectoryCommand { get; }
    public IRelayCommand AddPageRangeCommand { get; }
    public IRelayCommand<IRange> DeletePageRangeCommand { get; }

    public bool IsAnyIncorrectRange => PageRanges.Any(t => !t.IsCorrect);

    public bool IsInputFileSelected
    {
        get => _isInputFileSelected;
        private set => SetProperty(ref _isInputFileSelected, value);
    }

    public string InputFilePath
    {
        get => _inputFilePath;
        private set
        {
            SetProperty(ref _inputFilePath, value);
            IsInputFileSelected = !string.IsNullOrEmpty(value);
        }
    }

    public string OutputDirectoryPath
    {
        get => _outputDirectoryPath;
        private set => SetProperty(ref _outputDirectoryPath, value);
    }

    public ObservableCollection<IRange> PageRanges { get; }

    protected override ToolType ToolType => ToolType.Split;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyRanges())
            return Task.CompletedTask;

        var ranges = PageRanges.Select(t => new PageRange(t.Start, t.End));
        var tool = new SplitTool(ranges);

        return new Task(() =>
        {
            tool.Execute(InputFilePath, OutputDirectoryPath);
        });
    }

    protected override void Reset()
    {
        PageRanges.Clear();

        InputFilePath = string.Empty;
        OutputDirectoryPath = string.Empty;

        _filePages = 0;
    }

    private bool SetInputFilePath(string path)
    {
        if (!File.Exists(path))
            return false;

        try
        {
            if (!IsPathToPdf(path))
                throw new FileLoadException(SettingsVM.Locale.FileNotPdfMessage, path);

            int filePages = PdfInfo.GetNumberOfPages(path);

            if (filePages == 0)
                throw new FileLoadException(SettingsVM.Locale.FileEmptyMessage, path);

            PageRanges.Clear();
            PageRanges.Add(new Models.Enumeration.Range(1, filePages));

            if (string.IsNullOrEmpty(OutputDirectoryPath))
                OutputDirectoryPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            _filePages = filePages;
            InputFilePath = path;

            return true;
        }
        catch (Exception ex)
        {
            MainWindowMessage.ShowErrorDialog(ex.Message);
            return false;
        }
    }

    private void SelectFile()
    {
        _ = DialogProvider.GetPdfFilePaths().ContinueWith(t =>
        {
            if (t.Result is null || t.Result.Length == 0)
                return;

            Dispatcher.UIThread.Post(() => SetInputFilePath(t.Result[0]));
        });
    }

    private void SelectOutputDirectory()
    {
        _ = DialogProvider.GetOutputDirectoryPath().ContinueWith(t =>
        {
            if (t.Result is not null && !string.IsNullOrEmpty(t.Result) && Directory.Exists(t.Result))
                OutputDirectoryPath = t.Result;
        });
    }

    private bool VerifyRanges()
    {
        return InformIfIncorrect(!IsAnyIncorrectRange, SettingsVM.Locale.IncorrectPageRangeMessage);
    }

    private void AddPageRange()
    {
        var range = new Models.Enumeration.Range(1, _filePages);
        PageRanges.Add(range);
    }

    private void DeletePageRange(IRange? range)
    {
        if (range is not null)
            PageRanges.Remove(range);
    }
}
