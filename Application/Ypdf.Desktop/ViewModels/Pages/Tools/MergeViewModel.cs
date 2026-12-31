using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Extensions;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class MergeViewModel : PdfToolViewModel, IFilePathCollectionContainer
{
    private string _outputFilePath = string.Empty;
    private bool _isOutputFilePathSelected;
    private bool _isAnyInputFilesAdded;
    private bool _isAnyInputFilesSelected;
    private int _inputFilesCount;
    private int _selectedInputFilesCount;
    private IList _selectedInputFiles = new List<InputFile>();

    // Constructor for Designer
    public MergeViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public MergeViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        InputFiles = new ObservableCollection<InputFile>();
        InputFiles.CollectionChanged += InputFilesCollectionChanged;

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        DeleteSelectedInputFilesCommand = new RelayCommand(DeleteSelectedInputFiles);
        AddInputFilesCommand = new RelayCommand(AddInputFiles);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        UpdateSelectedInputFilesCountCommand = new RelayCommand(UpdateSelectedInputFilesCount);
    }

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand DeleteSelectedInputFilesCommand { get; }
    public IRelayCommand AddInputFilesCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }
    public IRelayCommand UpdateSelectedInputFilesCountCommand { get; }

    public string OutputFilePath
    {
        get => _outputFilePath;
        private set
        {
            SetProperty(ref _outputFilePath, value);
            IsOutputFilePathSelected = !string.IsNullOrEmpty(value);
        }
    }

    public bool IsOutputFilePathSelected
    {
        get => _isOutputFilePathSelected;
        private set => SetProperty(ref _isOutputFilePathSelected, value);
    }

    public bool IsAnyInputFilesAdded
    {
        get => _isAnyInputFilesAdded;
        private set => SetProperty(ref _isAnyInputFilesAdded, value);
    }

    public bool IsAnyInputFilesSelected
    {
        get => _isAnyInputFilesSelected;
        private set => SetProperty(ref _isAnyInputFilesSelected, value);
    }

    public int InputFilesCount
    {
        get => _inputFilesCount;
        private set
        {
            SetProperty(ref _inputFilesCount, value);
            IsAnyInputFilesAdded = value > 0;
        }
    }

    public int SelectedInputFilesCount
    {
        get => _selectedInputFilesCount;
        private set
        {
            SetProperty(ref _selectedInputFilesCount, value);
            IsAnyInputFilesSelected = value > 0;
        }
    }

    public IList SelectedInputFiles
    {
        get => _selectedInputFiles;
        set => SetProperty(ref _selectedInputFiles, value);
    }

    public ObservableCollection<InputFile> InputFiles { get; }

    protected override ToolType ToolType => ToolType.Merge;
    protected override string InputFilesPresenter => string.Join(", ", InputFiles.Select(t => t.File.Name));

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath())
            return Task.CompletedTask;

        var tool = new MergeTool();

        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");
        IEnumerable<string> intputFiles = InputFiles.Select(t => t.File.FullName);

        return new Task(() =>
        {
            tool.Execute(intputFiles, outputFilePath);
        });
    }

    protected override void Reset()
    {
        InputFiles.Clear();
        OutputFilePath = string.Empty;
    }

    private void InputFilesCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        InputFilesCount = InputFiles.Count;
    }

    private void DeleteSelectedInputFiles()
    {
        InputFiles.RemoveMany(SelectedInputFiles.Cast<InputFile>());
    }

    private void UpdateSelectedInputFilesCount()
    {
        SelectedInputFilesCount = SelectedInputFiles.Count;
    }

    private void AddInputFiles()
    {
        _ = DialogProvider.GetPdfFilePaths(true).ContinueWith(t =>
        {
            if (t.Result is null || t.Result.Length == 0)
                return;

            foreach (string path in t.Result)
            {
                try
                {
                    InputFiles.Add(new InputFile(path));
                }
                catch (Exception ex)
                {
                    Dispatcher.UIThread.Post(() => MainWindowMessage.ShowErrorDialog(ex.Message));
                }
            }
        });
    }

    private void SelectOutputFilePath()
    {
        const string initialFileName = "Merged";

        _ = DialogProvider.GetOutputFilePath(initialFileName, DialogProvider.PdfFilters).ContinueWith(t =>
        {
            if (t.Result is null || string.IsNullOrEmpty(t.Result))
                return;

            OutputFilePath = t.Result;
        });
    }

    private bool VerifyOutputFilePath()
    {
        return InformIfIncorrect(IsOutputFilePathSelected, SettingsVM.Locale.SpecifyOutputFilePathMessage);
    }
}
