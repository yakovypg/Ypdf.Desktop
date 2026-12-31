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

internal sealed class CropPagesViewModel : PdfToolViewModel, IFilePathContainer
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
    private IPageCroppingInfo? _currentPdfPageCroppingInfo = new PageCroppingInfo(0, 0, 0);
    private float _lowerLeftPointX;
    private float _lowerLeftPointY;
    private float _upperRightPointX;
    private float _upperRightPointY;
    private Thickness _lowerLeftPointXDottedLineMargin = new(0, 0, 0, 0);
    private Thickness _lowerLeftPointYDottedLineMargin = new(0, 0, 0, 0);
    private Thickness _upperRightPointXDottedLineMargin = new(0, 0, 0, 0);
    private Thickness _upperRightPointYDottedLineMargin = new(0, 0, 0, 0);
    private string _pagesToApllyCurrentCropping = string.Empty;

    // Constructor for Designer
    public CropPagesViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public CropPagesViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        PdfPageCroppingsInfo = new ObservableCollection<IPageCroppingInfo>();

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        ApplyCurrentCroppingForSelectedPagesCommand = new RelayCommand(ApplyCurrentCroppingForSelectedPages);
        SwitchCroppingExecutionToTrueCommand = new RelayCommand<IList>(SwitchCroppingExecutionToTrue);
        SwitchCroppingExecutionToFalseCommand = new RelayCommand<IList>(SwitchCroppingExecutionToFalse);
    }

    /*
     * If you change the value of PdfPageImageBorderThicknessValue, change it in
     * the CropPagesView.axaml as well (value should be doubled). It is used as
     * a converter parameter in the converter for the PDF page image border width
     * and height
    */
    public static double PdfPageImageBorderThicknessValue => 2;
    public static Thickness PdfPageImageBorderThickness => new(PdfPageImageBorderThicknessValue);

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }
    public IRelayCommand ApplyCurrentCroppingForSelectedPagesCommand { get; }
    public IRelayCommand<IList> SwitchCroppingExecutionToTrueCommand { get; }
    public IRelayCommand<IList> SwitchCroppingExecutionToFalseCommand { get; }

    public bool IsAnyCroppingsSpecified => PdfPageCroppingsInfo.Any(t => t.ExecuteCropping);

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

    public IPageCroppingInfo? CurrentPdfPageCroppingInfo
    {
        get => _currentPdfPageCroppingInfo;
        set
        {
            ApplyCurrentCropping(_currentPdfPageCroppingInfo);
            SetProperty(ref _currentPdfPageCroppingInfo, value);

            CurrentPdfPageWidth = value?.PageWidth ?? 0;
            CurrentPdfPageHeight = value?.PageHeight ?? 0;
            CurrentPdfPageImage = string.Empty; // TODO
            UpperRightPointX = value?.UpperRightPointX ?? 0;
            UpperRightPointY = value?.UpperRightPointY ?? 0;
            LowerLeftPointX = value?.LowerLeftPointX ?? 0;
            LowerLeftPointY = value?.LowerLeftPointY ?? 0;

            UpdateVirtualPdfPageSize();
        }
    }

    public float LowerLeftPointX
    {
        get => _lowerLeftPointX;
        set
        {
            SetProperty(ref _lowerLeftPointX, value);
            UpdateLowerLeftPointXDottedLineMargin();
        }
    }

    public float LowerLeftPointY
    {
        get => _lowerLeftPointY;
        set
        {
            SetProperty(ref _lowerLeftPointY, value);
            UpdateLowerLeftPointYDottedLineMargin();
        }
    }

    public float UpperRightPointX
    {
        get => _upperRightPointX;
        set
        {
            SetProperty(ref _upperRightPointX, value);
            UpdateUpperRightPointXDottedLineMargin();
        }
    }

    public float UpperRightPointY
    {
        get => _upperRightPointY;
        set
        {
            SetProperty(ref _upperRightPointY, value);
            UpdateUpperRightPointYDottedLineMargin();
        }
    }

    public Thickness LowerLeftPointXDottedLineMargin
    {
        get => _lowerLeftPointXDottedLineMargin;
        private set => SetProperty(ref _lowerLeftPointXDottedLineMargin, value);
    }

    public Thickness LowerLeftPointYDottedLineMargin
    {
        get => _lowerLeftPointYDottedLineMargin;
        private set => SetProperty(ref _lowerLeftPointYDottedLineMargin, value);
    }

    public Thickness UpperRightPointXDottedLineMargin
    {
        get => _upperRightPointXDottedLineMargin;
        private set => SetProperty(ref _upperRightPointXDottedLineMargin, value);
    }

    public Thickness UpperRightPointYDottedLineMargin
    {
        get => _upperRightPointYDottedLineMargin;
        private set => SetProperty(ref _upperRightPointYDottedLineMargin, value);
    }

    public string PagesToApllyCurrentCropping
    {
        get => _pagesToApllyCurrentCropping;
        private set => SetProperty(ref _pagesToApllyCurrentCropping, value);
    }

    public ObservableCollection<IPageCroppingInfo> PdfPageCroppingsInfo { get; }

    protected override ToolType ToolType => ToolType.CropPages;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !VerifyCropsCount())
            return Task.CompletedTask;

        IEnumerable<PageCropping> croppings = PdfPageCroppingsInfo
            .Where(t => t.ExecuteCropping)
            .Select(t => t.GetCropping());

        var tool = new CropPageTool(croppings);
        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            tool.Execute(InputFilePath, outputFilePath);
        });
    }

    protected override void Reset()
    {
        PdfPageCroppingsInfo.Clear();

        InputFilePath = string.Empty;
        OutputFilePath = string.Empty;
        PagesToApllyCurrentCropping = string.Empty;
        CurrentPdfPageCroppingInfo = new PageCroppingInfo(0, 0, 0);
    }

    private static void SwitchCroppingExecution(IList? croppingsList, Func<bool, bool> func)
    {
        IEnumerable<IPageCroppingInfo>? croppings = croppingsList?.Cast<IPageCroppingInfo>();

        foreach (var cropping in croppings ?? [])
        {
            cropping.ExecuteCropping = func.Invoke(cropping.ExecuteCropping);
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
        const string initialFileName = "CroppedPdf";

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

    private bool VerifyCropsCount()
    {
        return InformIfIncorrect(IsAnyCroppingsSpecified, SettingsVM.Locale.SpecifyAtLeastOneCroppingMessage);
    }

    private void ApplyCurrentCroppingForSelectedPages()
    {
        if (CurrentPdfPageCroppingInfo is null)
            return;

        string pagesToApllyCurrentCropping = PagesToApllyCurrentCropping.Replace(" ", null, StringComparison.OrdinalIgnoreCase);

        if (string.IsNullOrEmpty(pagesToApllyCurrentCropping))
        {
            CurrentPdfPageCroppingInfo.ExecuteCropping = true;
            ApplyCurrentCropping(CurrentPdfPageCroppingInfo);
            return;
        }

        PageRange[] ranges;

        try
        {
            ranges = AbstractParser.ParseMany(pagesToApllyCurrentCropping, ',', PageRange.Parse).ToArray();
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

        var croppings = PdfPageCroppingsInfo.Where(t => pages.Contains(t.PageNumber));

        foreach (var cropping in croppings)
        {
            cropping.ExecuteCropping = true;
            ApplyCurrentCropping(cropping);
        }
    }

    private void ApplyCurrentCropping(IPageCroppingInfo? cropping)
    {
        if (cropping is null)
            return;

        cropping.UpperRightPointX = UpperRightPointX;
        cropping.UpperRightPointY = UpperRightPointY;
        cropping.LowerLeftPointX = LowerLeftPointX;
        cropping.LowerLeftPointY = LowerLeftPointY;
    }

    private void SwitchCroppingExecutionToTrue(IList? croppingsList)
    {
        SwitchCroppingExecution(croppingsList, t => true);
    }

    private void SwitchCroppingExecutionToFalse(IList? croppingsList)
    {
        SwitchCroppingExecution(croppingsList, t => false);
    }

    private bool TryLoadPdfConfig(string path)
    {
        try
        {
            Rectangle[] pageSizes = PdfInfo.GetPageSizes(path);

            if (pageSizes.Length == 0)
                return false;

            PdfPageCroppingsInfo.Clear();

            for (int i = 0; i < pageSizes.Length; ++i)
            {
                Rectangle currPageSize = pageSizes[i];
                float currPageWidth = currPageSize.GetWidth();
                float currPageHeight = currPageSize.GetHeight();

                var croppingInfo = new PageCroppingInfo(i + 1, currPageWidth, currPageHeight);
                PdfPageCroppingsInfo.Add(croppingInfo);
            }
        }
        catch
        {
            return false;
        }

        CurrentPdfPageCroppingInfo = PdfPageCroppingsInfo[0];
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

        UpdateUpperRightPointXDottedLineMargin();
        UpdateUpperRightPointYDottedLineMargin();
        UpdateLowerLeftPointXDottedLineMargin();
        UpdateLowerLeftPointYDottedLineMargin();
    }

    private void UpdateUpperRightPointXDottedLineMargin()
    {
        double p = CurrentPdfPageWidth != 0
            ? UpperRightPointX / CurrentPdfPageWidth
            : 0;

        double leftMargin = CurrentVirtualPdfPageWidth * p;

        if (leftMargin >= CurrentVirtualPdfPageWidth)
            leftMargin = CurrentVirtualPdfPageWidth - 1;

        UpperRightPointXDottedLineMargin = new Thickness(leftMargin, 0, 0, 0);
    }

    private void UpdateUpperRightPointYDottedLineMargin()
    {
        double p = CurrentPdfPageHeight != 0
            ? UpperRightPointY / CurrentPdfPageHeight
            : 0;

        double bottomMargin = CurrentVirtualPdfPageHeight * p;

        if (bottomMargin >= CurrentVirtualPdfPageHeight)
            bottomMargin = CurrentVirtualPdfPageHeight - 1;

        UpperRightPointYDottedLineMargin = new Thickness(0, 0, 0, bottomMargin);
    }

    private void UpdateLowerLeftPointXDottedLineMargin()
    {
        double p = CurrentPdfPageWidth != 0
            ? LowerLeftPointX / CurrentPdfPageWidth
            : 0;

        double leftMargin = CurrentVirtualPdfPageWidth * p;

        if (leftMargin >= CurrentVirtualPdfPageWidth)
            leftMargin = CurrentVirtualPdfPageWidth - 1;

        LowerLeftPointXDottedLineMargin = new Thickness(leftMargin, 0, 0, 0);
    }

    private void UpdateLowerLeftPointYDottedLineMargin()
    {
        double p = CurrentPdfPageHeight != 0
            ? LowerLeftPointY / CurrentPdfPageHeight
            : 0;

        double bottomMargin = CurrentVirtualPdfPageHeight * p;

        if (bottomMargin >= CurrentVirtualPdfPageHeight)
            bottomMargin = CurrentVirtualPdfPageHeight - 1;

        LowerLeftPointYDottedLineMargin = new Thickness(0, 0, 0, bottomMargin);
    }
}
