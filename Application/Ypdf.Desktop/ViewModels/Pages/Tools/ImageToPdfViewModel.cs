using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.Kernel.Geom;
using iText.Layout.Properties;
using Ypdf.Core.Design;
using Ypdf.Core.Design.Pages;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Infrastructure.Extensions;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Localization;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class ImageToPdfViewModel : PdfToolViewModel, IFilePathCollectionContainer, ILazyLocalizable
{
    private const int DEFAULTPAGEWIDTH = 2480;
    private const int DEFAULTPAGEHEIGHT = 3508;
    private const int AUTOPAGESIZEINDEX = 0;
    private const int CUSTOMPAGESIZEINDEX = 1;

    private string _outputFilePath = string.Empty;
    private bool _isOutputFilePathSelected;
    private bool _isAnyInputFilesAdded;
    private bool _isAnyInputFilesSelected;
    private int _inputFilesCount;
    private int _selectedInputFilesCount;
    private IList _selectedInputFiles = new List<InputFile>();
    private bool _autoincreaseSize = true;
    private HorizontalAlignment _horizontalAlignment = HorizontalAlignment.CENTER;
    private float? _leftMargin;
    private float? _topMargin;
    private float? _rightMargin;
    private float? _bottomMargin;
    private string _pageSize = string.Empty;
    private int _pageWidth = DEFAULTPAGEWIDTH;
    private int _pageHeight = DEFAULTPAGEHEIGHT;
    private bool _isPageSizeAuto;
    private bool _isPageSizeCustom;

    // Constructor for Designer
    public ImageToPdfViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public ImageToPdfViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        InputFiles = new ObservableCollection<InputFile>();
        InputFiles.CollectionChanged += InputFilesCollectionChanged;

        var horizontalAlignments = EnumValues.HorizontalAlignments;
        HorizontalAlignments = new ObservableCollection<HorizontalAlignment>(horizontalAlignments);

        var pageSizes = DefaultPageSizes.PageSizes.Keys;
        PageSizes = new ObservableCollection<string>(pageSizes);
        PageSizes.Insert(AUTOPAGESIZEINDEX, SettingsVM.Locale.Auto ?? DefaultLocales.English.Auto!);
        PageSizes.Insert(CUSTOMPAGESIZEINDEX, SettingsVM.Locale.Custom ?? DefaultLocales.English.Custom!);

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        DeleteSelectedInputFilesCommand = new RelayCommand(DeleteSelectedInputFiles);
        AddInputFilesCommand = new RelayCommand(AddInputFiles);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        UpdateSelectedInputFilesCountCommand = new RelayCommand(UpdateSelectedInputFilesCount);

        SetDefaultItems();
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

    public bool AutoincreaseSize
    {
        get => _autoincreaseSize;
        set => SetProperty(ref _autoincreaseSize, value);
    }

    public HorizontalAlignment HorizontalAlignment
    {
        get => _horizontalAlignment;
        set => SetProperty(ref _horizontalAlignment, value);
    }

    public float? LeftMargin
    {
        get => _leftMargin;
        set => SetProperty(ref _leftMargin, value);
    }

    public float? TopMargin
    {
        get => _topMargin;
        set => SetProperty(ref _topMargin, value);
    }

    public float? RightMargin
    {
        get => _rightMargin;
        set => SetProperty(ref _rightMargin, value);
    }

    public float? BottomMargin
    {
        get => _bottomMargin;
        set => SetProperty(ref _bottomMargin, value);
    }

    public string PageSize
    {
        get => _pageSize;
        set
        {
            SetProperty(ref _pageSize, value);
            IsPageSizeAuto = value == (SettingsVM.Locale.Auto ?? DefaultLocales.English.Auto);
            IsPageSizeCustom = value == (SettingsVM.Locale.Custom ?? DefaultLocales.English.Custom);
        }
    }

    public int PageWidth
    {
        get => _pageWidth;
        set => SetProperty(ref _pageWidth, value);
    }

    public int PageHeight
    {
        get => _pageHeight;
        set => SetProperty(ref _pageHeight, value);
    }

    public bool IsPageSizeAuto
    {
        get => _isPageSizeAuto;
        private set => SetProperty(ref _isPageSizeAuto, value);
    }

    public bool IsPageSizeCustom
    {
        get => _isPageSizeCustom;
        private set => SetProperty(ref _isPageSizeCustom, value);
    }

    public ObservableCollection<InputFile> InputFiles { get; }
    public ObservableCollection<HorizontalAlignment> HorizontalAlignments { get; }
    public ObservableCollection<string> PageSizes { get; }

    protected override ToolType ToolType => ToolType.ImageToPdf;
    protected override string InputFilesPresenter => string.Join(", ", InputFiles.Select(t => t.File.Name));

    public void Localize()
    {
        int selectedPageSizeIndex = PageSizes.IndexOf(PageSize);

        bool isSelectedPageSizeChanging = selectedPageSizeIndex == AUTOPAGESIZEINDEX
            || selectedPageSizeIndex == CUSTOMPAGESIZEINDEX;

        bool isLocalized = false;

        if (!string.IsNullOrEmpty(SettingsVM.Locale.Auto)
            && LocalizeCollectionItem(PageSizes, AUTOPAGESIZEINDEX, SettingsVM.Locale.Auto))
        {
            OnPropertyChanged(nameof(PageSizes));
            isLocalized = true;
        }

        if (!string.IsNullOrEmpty(SettingsVM.Locale.Custom)
            && LocalizeCollectionItem(PageSizes, CUSTOMPAGESIZEINDEX, SettingsVM.Locale.Custom))
        {
            OnPropertyChanged(nameof(PageSizes));
            isLocalized = true;
        }

        if (isSelectedPageSizeChanging && isLocalized)
            PageSize = PageSizes[selectedPageSizeIndex];
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath())
            return Task.CompletedTask;

        var margin = new Margin(
            LeftMargin ?? 0,
            TopMargin ?? 0,
            RightMargin ?? 0,
            BottomMargin ?? 0);

        var pageSize = IsPageSizeAuto
            ? null
            : IsPageSizeCustom
                ? new PageSize(PageWidth, PageHeight)
                : DefaultPageSizes.PageSizes[PageSize];

        var parameters = new ImagePageParameters(
            margin,
            pageSize,
            0,
            AutoincreaseSize,
            HorizontalAlignment);

        var tool = new ImageToPdfTool(parameters);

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

        AutoincreaseSize = true;

        LeftMargin = null;
        TopMargin = null;
        RightMargin = null;
        BottomMargin = null;

        PageWidth = DEFAULTPAGEWIDTH;
        PageHeight = DEFAULTPAGEHEIGHT;

        SetDefaultItems();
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
        _ = DialogProvider.GetImageFilePaths(true).ContinueWith(t =>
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
        const string initialFileName = "PdfFromImages";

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

    private void SetDefaultItems()
    {
        SetDefaultHorizontalAlignment();
        SetDefaultPageSize();
    }

    private void SetDefaultHorizontalAlignment()
    {
        if (HorizontalAlignments.Contains(HorizontalAlignment.CENTER))
            HorizontalAlignment = HorizontalAlignment.CENTER;
        else if (HorizontalAlignments.Count > 0)
            HorizontalAlignment = HorizontalAlignments[0];
        else
            HorizontalAlignment = HorizontalAlignment.CENTER;
    }

    private void SetDefaultPageSize()
    {
        string autoSize = SettingsVM.Locale.Auto ?? DefaultLocales.English.Auto!;

        if (PageSizes.Contains(autoSize))
            PageSize = autoSize;
        else if (PageSizes.Count > 0)
            PageSize = PageSizes[^1];
        else
            PageSize = autoSize;
    }
}
