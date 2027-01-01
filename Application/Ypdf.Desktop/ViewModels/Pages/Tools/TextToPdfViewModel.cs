using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Layout.Properties;
using Ypdf.Core.Design;
using Ypdf.Core.Design.Fonts;
using Ypdf.Core.Design.Pages;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Localization;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class TextToPdfViewModel : PdfToolViewModel, IFilePathContainer, ILazyLocalizable
{
    private const float DEFAULTFONTSIZE = 14;
    private const float DEFAULTFONTOPACITY = 1;
    private const int DEFAULTPAGEWIDTH = 2480;
    private const int DEFAULTPAGEHEIGHT = 3508;
    private const int CUSTOMPAGESIZEINDEX = 0;

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isFontFilePathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string? _fontFilePath;
    private TextAlignment _textAlignment = TextAlignment.LEFT;
    private string _fontFamily = string.Empty;
    private string _fontColor = string.Empty;
    private string _fontEncoding = string.Empty;
    private float _fontSize = DEFAULTFONTSIZE;
    private float _fontOpacity = DEFAULTFONTOPACITY;
    private float? _leftMargin;
    private float? _topMargin;
    private float? _rightMargin;
    private float? _bottomMargin;
    private string _pageSize = string.Empty;
    private int _pageWidth = DEFAULTPAGEWIDTH;
    private int _pageHeight = DEFAULTPAGEHEIGHT;
    private bool _isPageSizeCustom;

    // Constructor for Designer
    public TextToPdfViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public TextToPdfViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        var textAlignments = EnumValues.TextAlignments;
        TextAlignments = new ObservableCollection<TextAlignment>(textAlignments);

        var fontFamilies = DefaultFontFamilies.FontFamilies.Keys;
        FontFamilies = new ObservableCollection<string>(fontFamilies);

        var fontColors = DefaultColors.Colors.Keys;
        FontColors = new ObservableCollection<string>(fontColors);

        var fontEncodings = DefaultPdfEncodings.Encodings.Keys;
        FontEncodings = new ObservableCollection<string>(fontEncodings);

        var pageSizes = DefaultPageSizes.PageSizes.Keys;
        PageSizes = new ObservableCollection<string>(pageSizes);
        PageSizes.Insert(CUSTOMPAGESIZEINDEX, SettingsVM.Locale.Custom ?? DefaultLocales.English.Custom!);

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

    public TextAlignment TextAlignment
    {
        get => _textAlignment;
        set => SetProperty(ref _textAlignment, value);
    }

    public string FontFamily
    {
        get => _fontFamily;
        set => SetProperty(ref _fontFamily, value);
    }

    public string FontColor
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

    public bool IsPageSizeCustom
    {
        get => _isPageSizeCustom;
        private set => SetProperty(ref _isPageSizeCustom, value);
    }

    public ObservableCollection<TextAlignment> TextAlignments { get; }
    public ObservableCollection<string> FontFamilies { get; }
    public ObservableCollection<string> FontColors { get; }
    public ObservableCollection<string> FontEncodings { get; }
    public ObservableCollection<string> PageSizes { get; }

    protected override ToolType ToolType => ToolType.TextToPdf;
    protected override string InputFilesPresenter => InputFilePath;

    public void Localize()
    {
        int selectedPageSizeIndex = PageSizes.IndexOf(PageSize);
        bool isSelectedPageSizeChanging = selectedPageSizeIndex == CUSTOMPAGESIZEINDEX;

        bool isLocalized = false;

        if (!string.IsNullOrEmpty(SettingsVM.Locale.Custom)
            && LocalizeCollectionItem(PageSizes, CUSTOMPAGESIZEINDEX, SettingsVM.Locale.Custom))
        {
            OnPropertyChanged(nameof(PageSizes));
            isLocalized = true;
        }

        if (isSelectedPageSizeChanging && isLocalized)
            PageSize = PageSizes[selectedPageSizeIndex];
    }

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath())
            return Task.CompletedTask;

        var textFontInfo = IsFontFilePathSelected
            ? new TextFontInfo(
                FontFilePath!,
                DefaultPdfEncodings.Encodings[FontEncoding],
                DefaultColors.Colors[FontColor],
                FontSize,
                FontOpacity)
            : new TextFontInfo(
                DefaultFontFamilies.FontFamilies[FontFamily],
                DefaultColors.Colors[FontColor],
                FontSize,
                FontOpacity);

        var margin = new Margin(
            LeftMargin ?? 0,
            TopMargin ?? 0,
            RightMargin ?? 0,
            BottomMargin ?? 0);

        var pageSize = IsPageSizeCustom
            ? new PageSize(PageWidth, PageHeight)
            : DefaultPageSizes.PageSizes[PageSize];

        var parameters = new TextPageParameters(textFontInfo, margin, pageSize, TextAlignment);
        var tool = new TextToPdfTool(parameters);

        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            tool.Execute(InputFilePath, outputFilePath);
        });
    }

    protected override void Reset()
    {
        InputFilePath = string.Empty;
        OutputFilePath = string.Empty;
        FontFilePath = string.Empty;

        FontSize = DEFAULTFONTSIZE;
        FontOpacity = DEFAULTFONTOPACITY;

        LeftMargin = null;
        TopMargin = null;
        RightMargin = null;
        BottomMargin = null;

        PageWidth = DEFAULTPAGEWIDTH;
        PageHeight = DEFAULTPAGEHEIGHT;

        SetDefaultItems();
    }

    private bool SetInputFilePath(string path)
    {
        if (!File.Exists(path))
            return false;

        if (!IsPathToTxt(path))
        {
            string message = $"{SettingsVM.Locale.FileNotTxtMessage}.";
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
        _ = DialogProvider.GetTextFilePaths(false).ContinueWith(t =>
        {
            if (t.Result is null || t.Result.Length == 0)
                return;

            Dispatcher.UIThread.Post(() => SetInputFilePath(t.Result[0]));
        });
    }

    private void SelectOutputFilePath()
    {
        const string initialFileName = "PdfFromTxt";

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

    private void SetDefaultItems()
    {
        SetDefaultFontFamily();
        SetDefaultFontColor();
        SetDefaultTextAlignment();
        SetDefaultFontEncoding();
        SetDefaultPageSize();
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
        var black = DefaultColors.Colors.First(t => t.Value == ColorConstants.BLACK);

        if (FontColors.Contains(black.Key))
            FontColor = black.Key;
        else if (FontColors.Count > 0)
            FontColor = FontColors[0];
        else
            FontColor = ColorConstants.BLACK.ToString() ?? string.Empty;
    }

    private void SetDefaultTextAlignment()
    {
        if (TextAlignments.Contains(TextAlignment.LEFT))
            TextAlignment = TextAlignment.LEFT;
        else if (TextAlignments.Count > 0)
            TextAlignment = TextAlignments[0];
        else
            TextAlignment = TextAlignment.LEFT;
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

    private void SetDefaultPageSize()
    {
        var pageSizeA4 = DefaultPageSizes.PageSizes.First(t => t.Value == iText.Kernel.Geom.PageSize.A4);

        if (PageSizes.Contains(pageSizeA4.Key))
            PageSize = pageSizeA4.Key;
        else if (PageSizes.Count > 0)
            PageSize = PageSizes[^1];
        else
            PageSize = iText.Kernel.Geom.PageSize.A4.ToString();
    }
}
