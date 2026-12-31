using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Layout.Properties;
using Ypdf.Core.Design.Fonts;
using Ypdf.Core.Design.Watermarks;
using Ypdf.Core.Enumeration;
using Ypdf.Core.Geometry;
using Ypdf.Core.Informing;
using Ypdf.Core.Parsers;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Converters;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Infrastructure.Geometry;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Paging;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class AddWatermarkViewModel : PdfToolViewModel, IFilePathContainer
{
    /*
     * TODO Add watermark border support
     * TODO Fix bounded rectangle
     */

    private const float DEFAULTFONTSIZE = 14;
    private const float DEFAULTFONTOPACITY = 1;
    private const string DEFAULTWATERMARKTEXT = "My Watermark";

    private const bool USEEXHAUSTIVEWATERMARKAREA = true;
    private const float EXHAUSTIVEWATERMARKAREAWIDTH = 10000;
    private const float EXHAUSTIVEWATERMARKAREAHEIGHT = 10000;

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isFontFilePathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string? _fontFilePath;
    private Rect _watermarkGhostTextBlockBounds;
    private double _watermarkGhostTextWidth;
    private double _watermarkGhostTextHeight;
    private Rect _watermarkBounds;
    private Rect _watermarkTextBounds;
    private FloatRectangle _watermarkRotatedTextBounds;
    private double _watermarkTextTopLeftX;
    private double _watermarkTextTopLeftY;
    private Thickness _watermarkTextTopLeftMargin = new(0);
    private Thickness _watermarkBoundsTopLeftMargin = new(0);
    private double _rotationCenterX;
    private double _rotationCenterY;
    private float _firstPdfPageWidth;
    private float _firstPdfPageHeight;
    private string _firstPdfPageImage = string.Empty;
    private string _selectedPages = string.Empty;
    private double _rotationAngle;
    private string _watermarkText = DEFAULTWATERMARKTEXT;
    private string _fontFamily = string.Empty;
    private Color _fontColor = ColorConstants.BLACK;
    private string _fontEncoding = string.Empty;
    private float _fontSize = DEFAULTFONTSIZE;
    private float _fontOpacity = DEFAULTFONTOPACITY;
    private bool _makeAsAnnotation;
    private bool _isWatermarkBoundsVisible = true;
    private bool _isWatermarkTextBoundsVisible = true;
    private bool _isWatermarkRotatedTextBoundsVisible = true;

    // Constructor for Designer
    public AddWatermarkViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public AddWatermarkViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        PdfPages = new ObservableCollection<IPageInfo>();

        var fontFamilies = DefaultFontFamilies.FontFamilies.Keys;
        FontFamilies = new ObservableCollection<string>(fontFamilies);

        var fontColors = DefaultColors.Colors.Keys;
        FontColors = new ObservableCollection<string>(fontColors);

        var fontEncodings = DefaultPdfEncodings.Encodings.Keys;
        FontEncodings = new ObservableCollection<string>(fontEncodings);

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        SelectFontFilePathCommand = new RelayCommand(SelectFontFilePath);

        SetDefaultItems();
    }

    public static double MinFontSize => 6;
    public static double MaxFontSize => 72;

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }
    public IRelayCommand SelectFontFilePathCommand { get; }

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

    public bool IsFontFilePathSelected
    {
        get => _isFontFilePathSelected;
        private set => SetProperty(ref _isFontFilePathSelected, value);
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

    public string? FontFilePath
    {
        get => _fontFilePath;
        private set
        {
            SetProperty(ref _fontFilePath, value);
            IsFontFilePathSelected = !string.IsNullOrEmpty(value);
        }
    }

    public Rect WatermarkGhostTextBlockBounds
    {
        get => _watermarkGhostTextBlockBounds;
        set
        {
            SetProperty(ref _watermarkGhostTextBlockBounds, value);

            WatermarkGhostTextWidth = value.Width;
            WatermarkGhostTextHeight = value.Height;
        }
    }

    public double WatermarkGhostTextWidth
    {
        get => _watermarkGhostTextWidth;
        set
        {
            if (value > 0 && double.IsFinite(value))
                SetProperty(ref _watermarkGhostTextWidth, value);
        }
    }

    public double WatermarkGhostTextHeight
    {
        get => _watermarkGhostTextHeight;
        set
        {
            if (value > 0 && double.IsFinite(value))
                SetProperty(ref _watermarkGhostTextHeight, value);
        }
    }

    public Rect WatermarkBounds
    {
        get => _watermarkBounds;
        set
        {
            SetProperty(ref _watermarkBounds, value);
            UpdateWatermarkTopLeftMargin();
        }
    }

    public Rect WatermarkTextBounds
    {
        get => _watermarkTextBounds;
        set
        {
            SetProperty(ref _watermarkTextBounds, value);

            UpdateWatermarkBounds();
            UpdateRotationCenter();
        }
    }

    public FloatRectangle WatermarkRotatedTextBounds
    {
        get => _watermarkRotatedTextBounds;
        set => SetProperty(ref _watermarkRotatedTextBounds, value);
    }

    public double WatermarkTextTopLeftX
    {
        get => _watermarkTextTopLeftX;
        set
        {
            SetProperty(ref _watermarkTextTopLeftX, value);
            UpdateWatermarkTopLeftMargin();
        }
    }

    public double WatermarkTextTopLeftY
    {
        get => _watermarkTextTopLeftY;
        set
        {
            SetProperty(ref _watermarkTextTopLeftY, value);
            UpdateWatermarkTopLeftMargin();
        }
    }

    public Thickness WatermarkTextTopLeftMargin
    {
        get => _watermarkTextTopLeftMargin;
        private set => SetProperty(ref _watermarkTextTopLeftMargin, value);
    }

    public Thickness WatermarkBoundsTopLeftMargin
    {
        get => _watermarkBoundsTopLeftMargin;
        private set => SetProperty(ref _watermarkBoundsTopLeftMargin, value);
    }

    public double RotationCenterX
    {
        get => _rotationCenterX;
        private set => SetProperty(ref _rotationCenterX, value);
    }

    public double RotationCenterY
    {
        get => _rotationCenterY;
        private set => SetProperty(ref _rotationCenterY, value);
    }

    public float FirstPdfPageWidth
    {
        get => _firstPdfPageWidth;
        private set => SetProperty(ref _firstPdfPageWidth, value);
    }

    public float FirstPdfPageHeight
    {
        get => _firstPdfPageHeight;
        private set => SetProperty(ref _firstPdfPageHeight, value);
    }

    public string FirstPdfPageImage
    {
        get => _firstPdfPageImage;
        private set => SetProperty(ref _firstPdfPageImage, value);
    }

    public string SelectedPages
    {
        get => _selectedPages;
        private set => SetProperty(ref _selectedPages, value);
    }

    public double RotationAngle
    {
        get => _rotationAngle;
        set
        {
            SetProperty(ref _rotationAngle, value);
            UpdateWatermarkBounds();
        }
    }

    public string WatermarkText
    {
        get => _watermarkText;
        set => SetProperty(ref _watermarkText, value);
    }

    public string FontFamily
    {
        get => _fontFamily;
        set => SetProperty(ref _fontFamily, value);
    }

    public Color FontColor
    {
        get => _fontColor;
        set => SetProperty(ref _fontColor, value);
    }

    public string FontEncoding
    {
        get => _fontEncoding;
        set => SetProperty(ref _fontEncoding, value);
    }

    public float FontSize
    {
        get => _fontSize;
        set => SetProperty(ref _fontSize, value);
    }

    public float FontOpacity
    {
        get => _fontOpacity;
        set => SetProperty(ref _fontOpacity, value);
    }

    public bool MakeAsAnnotation
    {
        get => _makeAsAnnotation;
        set => SetProperty(ref _makeAsAnnotation, value);
    }

    public bool IsWatermarkBoundsVisible
    {
        get => _isWatermarkBoundsVisible;
        set => SetProperty(ref _isWatermarkBoundsVisible, value);
    }

    public bool IsWatermarkTextBoundsVisible
    {
        get => _isWatermarkTextBoundsVisible;
        set => SetProperty(ref _isWatermarkTextBoundsVisible, value);
    }

    public bool IsWatermarkRotatedTextBoundsVisible
    {
        get => _isWatermarkRotatedTextBoundsVisible;
        set => SetProperty(ref _isWatermarkRotatedTextBoundsVisible, value);
    }

    public ObservableCollection<IPageInfo> PdfPages { get; }

    public ObservableCollection<string> FontFamilies { get; }
    public ObservableCollection<string> FontColors { get; }
    public ObservableCollection<string> FontEncodings { get; }

    protected override ToolType ToolType => ToolType.AddWatermark;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath())
            return Task.CompletedTask;

        return MakeAsAnnotation
            ? CreateAddWatermarkAnnotationToolExecutionTask()
            : CreateAddWatermarkToolExecutionTask();
    }

    protected override void Reset()
    {
        InputFilePath = string.Empty;
        OutputFilePath = string.Empty;
        FontFilePath = string.Empty;

        WatermarkTextTopLeftX = 0;
        WatermarkTextTopLeftY = 0;

        FirstPdfPageWidth = 0;
        FirstPdfPageHeight = 0;
        FirstPdfPageImage = string.Empty;

        SelectedPages = string.Empty;
        RotationAngle = 0;

        WatermarkText = DEFAULTWATERMARKTEXT;
        FontSize = DEFAULTFONTSIZE;
        FontOpacity = DEFAULTFONTOPACITY;

        MakeAsAnnotation = false;
        IsWatermarkBoundsVisible = true;
        IsWatermarkTextBoundsVisible = true;
        IsWatermarkRotatedTextBoundsVisible = true;

        SetDefaultItems();
    }

    private static bool TryParsePageRanges(string data, out PageRange[] pageRanges)
    {
        try
        {
            pageRanges = AbstractParser.ParseMany(data, ',', PageRange.Parse).ToArray();
            return true;
        }
        catch
        {
            pageRanges = Array.Empty<PageRange>();
            return false;
        }
    }

    private static WatermarkTextAllocator CreateWatermarkTextAllocator()
    {
        return USEEXHAUSTIVEWATERMARKAREA
            ? new WatermarkTextAllocator(TextAlignment.LEFT, HorizontalAlignment.LEFT, VerticalAlignment.BOTTOM)
            : new();
    }

    private TextFontInfo CreateTextFontInfo()
    {
        return IsFontFilePathSelected
            ? new TextFontInfo(
                FontFilePath!,
                DefaultPdfEncodings.Encodings[FontEncoding],
                FontColor,
                FontSize,
                FontOpacity)
            : new TextFontInfo(
                DefaultFontFamilies.FontFamilies[FontFamily],
                FontColor,
                FontSize,
                FontOpacity);
    }

    private bool TryConfigurePages(out PageRange[] pageRanges)
    {
        if (string.IsNullOrEmpty(SelectedPages))
        {
            pageRanges = [new PageRange(1, PdfPages.Count)];
            return true;
        }

        if (!TryParsePageRanges(SelectedPages, out pageRanges))
        {
            string message = $"{SettingsVM.Locale.IncorrectPagesMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return false;
        }

        return true;
    }

    private FloatPoint CalculateWatermarkLowerLeftPoint()
    {
        double x = WatermarkTextBounds.BottomLeft.X;
        double y = FirstPdfPageHeight - WatermarkTextBounds.BottomLeft.Y;

        return FloatPoint.FromDoubleCoordinates(x, y);
    }

    private FloatPoint CalculateWatermarkAnnotationLowerLeftPoint()
    {
        double x = WatermarkBounds.BottomLeft.X;
        double y = FirstPdfPageHeight - WatermarkBounds.BottomLeft.Y;

        return FloatPoint.FromDoubleCoordinates(x, y);
    }

    private Size CalculateWatermarkSize()
    {
        return USEEXHAUSTIVEWATERMARKAREA
            ? new Size(EXHAUSTIVEWATERMARKAREAWIDTH, EXHAUSTIVEWATERMARKAREAHEIGHT)
            : new Size(WatermarkRotatedTextBounds.Width, WatermarkRotatedTextBounds.Height);
    }

    private Size CalculateWatermarkAnnotationSize()
    {
        return USEEXHAUSTIVEWATERMARKAREA
            ? new Size(EXHAUSTIVEWATERMARKAREAWIDTH, EXHAUSTIVEWATERMARKAREAHEIGHT)
            : new Size(WatermarkBounds.Width, WatermarkBounds.Height);
    }

    private Task CreateAddWatermarkAnnotationToolExecutionTask()
    {
        if (!TryConfigurePages(out PageRange[] pageRanges))
            return Task.CompletedTask;

        TextFontInfo textFontInfo = CreateTextFontInfo();
        FloatPoint lowerLeftPoint = CalculateWatermarkAnnotationLowerLeftPoint();
        Size size = CalculateWatermarkAnnotationSize();

        var watermark = new WatermarkAnnotation(WatermarkText, textFontInfo, RotationAngle, lowerLeftPoint);
        watermark.SetWidth(Convert.ToSingle(size.Width));
        watermark.SetHeight(Convert.ToSingle(size.Height));

        var tool = new AddWatermarkAnnotationTool(watermark, pageRanges);
        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            tool.Execute(InputFilePath, outputFilePath);
        });
    }

    private Task CreateAddWatermarkToolExecutionTask()
    {
        if (!TryConfigurePages(out PageRange[] pageRanges))
            return Task.CompletedTask;

        WatermarkTextAllocator watermarkTextAllocator = CreateWatermarkTextAllocator();
        TextFontInfo textFontInfo = CreateTextFontInfo();
        FloatPoint lowerLeftPoint = CalculateWatermarkLowerLeftPoint();
        Size size = CalculateWatermarkSize();

        var watermark = new IndelibleWatermark(
            watermarkTextAllocator,
            textFontInfo,
            Convert.ToSingle(size.Width),
            Convert.ToSingle(size.Height),
            WatermarkText,
            RotationAngle,
            lowerLeftPoint);

        var tool = new AddIndelibleWatermarkTool(watermark, pageRanges);
        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            tool.Execute(InputFilePath, outputFilePath);
        });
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

    private bool SetFontFilePath(string path)
    {
        if (!File.Exists(path))
            return false;

        FontFilePath = path;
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
        const string initialFileName = "PdfWithWatermark";

        _ = DialogProvider.GetOutputFilePath(initialFileName, DialogProvider.PdfFilters).ContinueWith(t =>
        {
            if (t.Result is null || string.IsNullOrEmpty(t.Result))
                return;

            OutputFilePath = t.Result;
        });
    }

    private void SelectFontFilePath()
    {
        _ = DialogProvider.GetInputFilePaths(false).ContinueWith(t =>
        {
            if (t.Result is null || t.Result.Length == 0)
                return;

            Dispatcher.UIThread.Post(() => SetFontFilePath(t.Result[0]));
        });
    }

    private bool VerifyOutputFilePath()
    {
        return InformIfIncorrect(IsOutputFilePathSelected, SettingsVM.Locale.SpecifyOutputFilePathMessage);
    }

    private bool TryLoadPdfConfig(string path)
    {
        try
        {
            Rectangle[] pageSizes = PdfInfo.GetPageSizes(path);

            if (pageSizes.Length == 0)
                return false;

            PdfPages.Clear();

            for (int i = 0; i < pageSizes.Length; ++i)
            {
                Rectangle currPageSize = pageSizes[i];
                float currPageWidth = currPageSize.GetWidth();
                float currPageHeight = currPageSize.GetHeight();

                var pageInfo = new PageInfo(i + 1, currPageWidth, currPageHeight);
                PdfPages.Add(pageInfo);
            }
        }
        catch
        {
            return false;
        }

        FirstPdfPageWidth = PdfPages[0].Width;
        FirstPdfPageHeight = PdfPages[0].Height;
        FirstPdfPageImage = string.Empty; // TODO

        UpdateWatermarkTopLeftMargin();

        return true;
    }

    private void UpdateWatermarkBounds()
    {
        FloatPoint textTopLeft = FloatPoint.FromDoubleCoordinates(
            WatermarkTextBounds.TopLeft.X,
            WatermarkTextBounds.TopLeft.Y);

        FloatPoint textBottomRight = FloatPoint.FromDoubleCoordinates(
            WatermarkTextBounds.BottomRight.X,
            WatermarkTextBounds.BottomRight.Y);

        FloatPoint rotationCenter = FloatPoint.FromDoubleCoordinates(
            WatermarkTextBounds.BottomLeft.X,
            WatermarkTextBounds.BottomLeft.Y);

        Angle angle = Angle.FromDegrees(-RotationAngle);
        RotationRectangleTransform rectangleTransform = new(angle, rotationCenter);

        FloatRectangle textBounds = new(textTopLeft, textBottomRight);
        FloatRectangle rotatedTextBounds = rectangleTransform.Transform(textBounds);
        FloatRectangle watermarkBounds = BoundedRectangle.FromRectangle(rotatedTextBounds);

        Avalonia.Point boundsTopLeft = new(watermarkBounds.TopLeft.X, watermarkBounds.TopLeft.Y);
        Avalonia.Point boundsBottomRight = new(watermarkBounds.BottomRight.X, watermarkBounds.BottomRight.Y);

        WatermarkBounds = new Rect(boundsTopLeft, boundsBottomRight);
        WatermarkRotatedTextBounds = rotatedTextBounds;
    }

    private void UpdateRotationCenter()
    {
        RotationCenterX = -WatermarkTextBounds.Width / 2.0;
        RotationCenterY = WatermarkTextBounds.Height / 2.0;
    }

    private void UpdateWatermarkTopLeftMargin()
    {
        double textLeftMargin = WatermarkTextTopLeftX;
        double textTopMargin = WatermarkTextTopLeftY;

        double boundsLeftMargin = _watermarkBounds.TopLeft.X;
        double boundsTopMargin = _watermarkBounds.TopLeft.Y;

        WatermarkTextTopLeftMargin = new Thickness(textLeftMargin, textTopMargin, 0, 0);
        WatermarkBoundsTopLeftMargin = new Thickness(boundsLeftMargin, boundsTopMargin, 0, 0);
    }

    private void SetDefaultItems()
    {
        SetDefaultFontFamily();
        SetDefaultFontColor();
        SetDefaultFontEncoding();
    }

    private void SetDefaultFontFamily()
    {
        var timesRoman = DefaultFontFamilies.FontFamilies.First(t => t.Value == StandardFonts.TIMES_ROMAN);

        if (FontFamilies.Contains(timesRoman.Key))
            FontFamily = timesRoman.Key;
        else if (FontFamilies.Count > 0)
            FontFamily = FontFamilies[0];
        else
            FontFamily = StandardFonts.TIMES_ROMAN.ToString();
    }

    private void SetDefaultFontColor()
    {
        Color color = ColorConstants.BLACK;

        var converter = new ColorValueConverter();
        string colorKey = converter.Convert(color) as string ?? string.Empty;

        if (FontColors.Contains(colorKey))
            FontColor = color;
        else if (FontColors.Count > 0)
            FontColor = converter.ConvertBack(FontColors[0]) as Color ?? color;
        else
            FontColor = color;
    }

    private void SetDefaultFontEncoding()
    {
        var identityH = DefaultPdfEncodings.Encodings.First(t => t.Value == PdfEncodings.IDENTITY_H);

        if (FontEncodings.Contains(identityH.Key))
            FontEncoding = identityH.Key;
        else if (FontEncodings.Count > 0)
            FontEncoding = FontEncodings[0];
        else
            FontEncoding = PdfEncodings.IDENTITY_H.ToString();
    }
}
