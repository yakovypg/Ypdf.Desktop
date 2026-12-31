using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.Kernel.Geom;
using Ypdf.Core.Design.Pages;
using Ypdf.Core.Enumeration;
using Ypdf.Core.Informing;
using Ypdf.Core.Parsers;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Paging;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class DividePagesViewModel : PdfToolViewModel, IFilePathContainer
{
    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private Rect _virtualPdfPageBounds;
    private double _currentVirtualPdfPageWidth;
    private double _currentVirtualPdfPageHeight;
    private float _currentPdfPageWidth;
    private float _currentPdfPageHeight;
    private string _currentPdfPageImage = string.Empty;
    private PageDivisionOrientation _currentDivisionOrientation = PageDivisionOrientation.Vertical;
    private IPageDivisionInfo? _currentPdfPageDivisionInfo = new PageDivisionInfo(0, 0, 0);
    private int _horizontalDivisionPoint;
    private int _verticalDivisionPoint;
    private Thickness _horizontalDottedLineMargin = new(0, 0, 0, 0);
    private Thickness _verticalDottedLineMargin = new(0, 0, 0, 0);
    private bool _isCurrentDivisionOrientationHorizontal;
    private bool _isCurrentDivisionOrientationVertical = true;
    private string _pagesToApllyCurrentDivision = string.Empty;

    // Constructor for Designer
    public DividePagesViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public DividePagesViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        PdfPageDivisionsInfo = new ObservableCollection<IPageDivisionInfo>();

        var orientations = Enum.GetValues<PageDivisionOrientation>();
        Orientations = new ObservableCollection<PageDivisionOrientation>(orientations);

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        ApplyCurrentDivisionForSelectedPagesCommand = new RelayCommand(ApplyCurrentDivisionForSelectedPages);
        SwitchDivisionExecutionToTrueCommand = new RelayCommand<IList>(SwitchDivisionExecutionToTrue);
        SwitchDivisionExecutionToFalseCommand = new RelayCommand<IList>(SwitchDivisionExecutionToFalse);

        SetDefaultItems();
    }

    /*
     * If you change the value of PdfPageImageBorderThicknessValue, change it in
     * the DividePagesView.axaml as well (value should be doubled). It is used as
     * a converter parameter in the converter for the PDF page image border width
     * and height
    */
    public static double PdfPageImageBorderThicknessValue => 2;
    public static Thickness PdfPageImageBorderThickness => new(PdfPageImageBorderThicknessValue);

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }
    public IRelayCommand ApplyCurrentDivisionForSelectedPagesCommand { get; }
    public IRelayCommand<IList> SwitchDivisionExecutionToTrueCommand { get; }
    public IRelayCommand<IList> SwitchDivisionExecutionToFalseCommand { get; }

    public bool IsAnyDivisionsSpecified => PdfPageDivisionsInfo.Any(t => t.ExecuteDivision);

    public bool IsInputFilePathSelected
    {
        get => _isInputFilePathSelected;
        private set => SetProperty(ref _isInputFilePathSelected, value);
    }

    public bool IsOutputFilePathSelected
    {
        get => _isOutputFilePathSelected;
        private set => SetProperty(ref _isOutputFilePathSelected, value);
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

    public string OutputFilePath
    {
        get => _outputFilePath;
        private set
        {
            SetProperty(ref _outputFilePath, value);
            IsOutputFilePathSelected = !string.IsNullOrEmpty(value);
        }
    }

    public Rect VirtualPdfPageBounds
    {
        get => _virtualPdfPageBounds;
        set
        {
            SetProperty(ref _virtualPdfPageBounds, value);
            UpdateVirtualPdfPageSize();
        }
    }

    public double CurrentVirtualPdfPageWidth
    {
        get => _currentVirtualPdfPageWidth;
        private set => SetProperty(ref _currentVirtualPdfPageWidth, value);
    }

    public double CurrentVirtualPdfPageHeight
    {
        get => _currentVirtualPdfPageHeight;
        private set => SetProperty(ref _currentVirtualPdfPageHeight, value);
    }

    public float CurrentPdfPageWidth
    {
        get => _currentPdfPageWidth;
        private set => SetProperty(ref _currentPdfPageWidth, value);
    }

    public float CurrentPdfPageHeight
    {
        get => _currentPdfPageHeight;
        private set => SetProperty(ref _currentPdfPageHeight, value);
    }

    public string CurrentPdfPageImage
    {
        get => _currentPdfPageImage;
        private set => SetProperty(ref _currentPdfPageImage, value);
    }

    public PageDivisionOrientation CurrentDivisionOrientation
    {
        get => _currentDivisionOrientation;
        private set
        {
            SetProperty(ref _currentDivisionOrientation, value);

            IsCurrentDivisionOrientationHorizontal = value == PageDivisionOrientation.Horizontal;
            IsCurrentDivisionOrientationVertical = value == PageDivisionOrientation.Vertical;
        }
    }

    public IPageDivisionInfo? CurrentPdfPageDivisionInfo
    {
        get => _currentPdfPageDivisionInfo;
        set
        {
            ApplyCurrentDivision(_currentPdfPageDivisionInfo);
            SetProperty(ref _currentPdfPageDivisionInfo, value);

            CurrentPdfPageWidth = value?.PageWidth ?? 0;
            CurrentPdfPageHeight = value?.PageHeight ?? 0;
            CurrentPdfPageImage = string.Empty; // TODO
            HorizontalDivisionPoint = value?.HorizontalDivisionPoint ?? 0;
            VerticalDivisionPoint = value?.VerticalDivisionPoint ?? 0;
            CurrentDivisionOrientation = value?.Orientation ?? 0;

            UpdateVirtualPdfPageSize();
        }
    }

    public int HorizontalDivisionPoint
    {
        get => _horizontalDivisionPoint;
        set
        {
            SetProperty(ref _horizontalDivisionPoint, value);
            UpdateHorizontalDottedLineMargin();
        }
    }

    public int VerticalDivisionPoint
    {
        get => _verticalDivisionPoint;
        set
        {
            SetProperty(ref _verticalDivisionPoint, value);
            UpdateVerticalDottedLineMargin();
        }
    }

    public Thickness HorizontalDottedLineMargin
    {
        get => _horizontalDottedLineMargin;
        private set => SetProperty(ref _horizontalDottedLineMargin, value);
    }

    public Thickness VerticalDottedLineMargin
    {
        get => _verticalDottedLineMargin;
        private set => SetProperty(ref _verticalDottedLineMargin, value);
    }

    public bool IsCurrentDivisionOrientationHorizontal
    {
        get => _isCurrentDivisionOrientationHorizontal;
        private set => SetProperty(ref _isCurrentDivisionOrientationHorizontal, value);
    }

    public bool IsCurrentDivisionOrientationVertical
    {
        get => _isCurrentDivisionOrientationVertical;
        private set => SetProperty(ref _isCurrentDivisionOrientationVertical, value);
    }

    public string PagesToApllyCurrentDivision
    {
        get => _pagesToApllyCurrentDivision;
        private set => SetProperty(ref _pagesToApllyCurrentDivision, value);
    }

    public ObservableCollection<IPageDivisionInfo> PdfPageDivisionsInfo { get; }
    public ObservableCollection<PageDivisionOrientation> Orientations { get; }

    protected override ToolType ToolType => ToolType.DividePages;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !VerifyDivisionsCount())
            return Task.CompletedTask;

        IEnumerable<PageDivision> divisions = PdfPageDivisionsInfo
            .Where(t => t.ExecuteDivision)
            .Select(t => t.GetDivision());

        var tool = new DividePageTool(divisions);
        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            tool.Execute(InputFilePath, outputFilePath);
        });
    }

    protected override void Reset()
    {
        PdfPageDivisionsInfo.Clear();

        InputFilePath = string.Empty;
        OutputFilePath = string.Empty;
        PagesToApllyCurrentDivision = string.Empty;
        CurrentPdfPageDivisionInfo = new PageDivisionInfo(0, 0, 0);

        SetDefaultItems();
    }

    private static void SwitchDivisionExecution(IList? divisionsList, Func<bool, bool> func)
    {
        IEnumerable<IPageDivisionInfo>? divisions = divisionsList?.Cast<IPageDivisionInfo>();

        foreach (var division in divisions ?? [])
        {
            division.ExecuteDivision = func.Invoke(division.ExecuteDivision);
        }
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

        if (!TryLoadPdfConfig(path))
        {
            string message = $"{SettingsVM.Locale.FailedToLoadFileMessage}.";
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

    private void SelectOutputFilePath()
    {
        const string initialFileName = "DividedPdf";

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

    private bool VerifyDivisionsCount()
    {
        return InformIfIncorrect(IsAnyDivisionsSpecified, SettingsVM.Locale.SpecifyAtLeastOneDivisionMessage);
    }

    private void ApplyCurrentDivisionForSelectedPages()
    {
        if (CurrentPdfPageDivisionInfo is null)
            return;

        string pagesToApllyCurrentDivision = PagesToApllyCurrentDivision.Replace(" ", null, StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(pagesToApllyCurrentDivision))
        {
            CurrentPdfPageDivisionInfo.ExecuteDivision = true;
            ApplyCurrentDivision(CurrentPdfPageDivisionInfo);
            return;
        }

        PageRange[] ranges;

        try
        {
            ranges = AbstractParser.ParseMany(pagesToApllyCurrentDivision, ',', PageRange.Parse).ToArray();
        }
        catch
        {
            string message = $"{SettingsVM.Locale.IncorrectPagesMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return;
        }

        List<int> pages = new();

        foreach (var range in ranges)
        {
            pages.AddRange(range.Items);
        }

        var divisions = PdfPageDivisionsInfo.Where(t => pages.Contains(t.PageNumber));

        foreach (var division in divisions)
        {
            division.ExecuteDivision = true;
            ApplyCurrentDivision(division);
        }
    }

    private void ApplyCurrentDivision(IPageDivisionInfo? division)
    {
        if (division is null)
            return;

        division.Orientation = CurrentDivisionOrientation;
        division.HorizontalDivisionPoint = HorizontalDivisionPoint;
        division.VerticalDivisionPoint = VerticalDivisionPoint;
    }

    private void SwitchDivisionExecutionToTrue(IList? divisionsList)
    {
        SwitchDivisionExecution(divisionsList, t => true);
    }

    private void SwitchDivisionExecutionToFalse(IList? divisionsList)
    {
        SwitchDivisionExecution(divisionsList, t => false);
    }

    private bool TryLoadPdfConfig(string path)
    {
        try
        {
            Rectangle[] pageSizes = PdfInfo.GetPageSizes(path);

            if (pageSizes.Length == 0)
                return false;

            PdfPageDivisionsInfo.Clear();

            for (int i = 0; i < pageSizes.Length; ++i)
            {
                Rectangle currPageSize = pageSizes[i];
                float currPageWidth = currPageSize.GetWidth();
                float currPageHeight = currPageSize.GetHeight();

                var divisionInfo = new PageDivisionInfo(i + 1, currPageWidth, currPageHeight);
                PdfPageDivisionsInfo.Add(divisionInfo);
            }
        }
        catch
        {
            return false;
        }

        CurrentPdfPageDivisionInfo = PdfPageDivisionsInfo[0];
        return true;
    }

    private void UpdateVirtualPdfPageSize()
    {
        double maxVirtualPdfPageWidth = VirtualPdfPageBounds.Width
            - PdfPageImageBorderThickness.Left
            - PdfPageImageBorderThickness.Right;

        double maxVirtualPdfPageHeight = VirtualPdfPageBounds.Height
            - PdfPageImageBorderThickness.Top
            - PdfPageImageBorderThickness.Bottom;

        if (CurrentPdfPageHeight >= CurrentPdfPageWidth && CurrentPdfPageHeight != 0)
        {
            CurrentVirtualPdfPageHeight = Math.Min(
                maxVirtualPdfPageHeight,
                CurrentPdfPageHeight);

            CurrentVirtualPdfPageWidth = Math.Min(
                maxVirtualPdfPageWidth,
                CurrentVirtualPdfPageHeight * CurrentPdfPageWidth / CurrentPdfPageHeight);
        }
        else if (CurrentPdfPageWidth >= CurrentPdfPageHeight && CurrentPdfPageWidth != 0)
        {
            CurrentVirtualPdfPageWidth = Math.Min(
                maxVirtualPdfPageWidth,
                CurrentPdfPageWidth);

            CurrentVirtualPdfPageHeight = Math.Min(
                maxVirtualPdfPageHeight,
                CurrentVirtualPdfPageWidth * CurrentPdfPageHeight / CurrentPdfPageWidth);
        }
        else
        {
            CurrentVirtualPdfPageWidth = maxVirtualPdfPageWidth;
            CurrentVirtualPdfPageHeight = maxVirtualPdfPageHeight;
        }

        UpdateHorizontalDottedLineMargin();
        UpdateVerticalDottedLineMargin();
    }

    private void UpdateHorizontalDottedLineMargin()
    {
        double p = CurrentPdfPageHeight != 0
            ? HorizontalDivisionPoint / CurrentPdfPageHeight
            : 0;

        double bottomMargin = CurrentVirtualPdfPageHeight * p;

        if (bottomMargin >= CurrentVirtualPdfPageHeight)
            bottomMargin = CurrentVirtualPdfPageHeight - 1;

        HorizontalDottedLineMargin = new Thickness(0, 0, 0, bottomMargin);
    }

    private void UpdateVerticalDottedLineMargin()
    {
        double p = CurrentPdfPageWidth != 0
            ? VerticalDivisionPoint / CurrentPdfPageWidth
            : 0;

        double leftMargin = CurrentVirtualPdfPageWidth * p;

        if (leftMargin >= CurrentVirtualPdfPageWidth)
            leftMargin = CurrentVirtualPdfPageWidth - 1;

        VerticalDottedLineMargin = new Thickness(leftMargin, 0, 0, 0);
    }

    private void SetDefaultItems()
    {
        SetDefaultDivisionOrientation();
    }

    private void SetDefaultDivisionOrientation()
    {
        if (Orientations.Contains(PageDivisionOrientation.Vertical))
            CurrentDivisionOrientation = PageDivisionOrientation.Vertical;
        else if (Orientations.Count > 0)
            CurrentDivisionOrientation = Orientations[0];
        else
            CurrentDivisionOrientation = PageDivisionOrientation.Vertical;
    }
}
