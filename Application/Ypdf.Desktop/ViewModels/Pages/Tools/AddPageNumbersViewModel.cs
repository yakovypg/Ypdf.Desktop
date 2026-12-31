using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.IO.Font;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Layout.Properties;
using Ypdf.Core.Design;
using Ypdf.Core.Design.Fonts;
using Ypdf.Core.Design.Pages;
using Ypdf.Core.Informing;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class AddPageNumbersViewModel : PdfToolViewModel, IFilePathContainer
{
    private const float DEFAULTFONTSIZE = 14;
    private const float DEFAULTFONTOPACITY = 1;

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isFontFilePathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string? _fontFilePath;
    private string _fontFamily = string.Empty;
    private string _fontColor = string.Empty;
    private string _fontEncoding = string.Empty;
    private float _fontSize = DEFAULTFONTSIZE;
    private float _fontOpacity = DEFAULTFONTOPACITY;
    private float? _leftMargin;
    private float? _topMargin;
    private float? _rightMargin;
    private float? _bottomMargin;
    private TabAlignment _horizontalAlignment = TabAlignment.CENTER;
    private VerticalAlignment _verticalAlignment = VerticalAlignment.BOTTOM;
    private string _textPresenter = string.Empty;
    private bool _considerLeftPageMargin = true;
    private bool _considerTopPageMargin = true;
    private bool _considerRightPageMargin = true;
    private bool _considerBottomPageMargin = true;
    private bool _isPageShouldBeIncreased;
    private string _fillColor = string.Empty;
    private string _shiftContentPages = string.Empty;
    private float? _horizontalContentShift;
    private float? _verticalContentShift;
    private float? _leftPageIncrease;
    private float? _topPageIncrease;
    private float? _rightPageIncrease;
    private float? _bottomPageIncrease;

    // Constructor for Designer
    public AddPageNumbersViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public AddPageNumbersViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        var horizontalAlignments = EnumValues.TabAlignments;
        HorizontalAlignments = new ObservableCollection<TabAlignment>(horizontalAlignments);

        var verticalAlignments = EnumValues.VerticalAlignments;
        VerticalAlignments = new ObservableCollection<VerticalAlignment>(verticalAlignments);

        var fontFamilies = DefaultFontFamilies.FontFamilies.Keys;
        FontFamilies = new ObservableCollection<string>(fontFamilies);

        var fontColors = DefaultColors.Colors.Keys;
        FontColors = new ObservableCollection<string>(fontColors);

        var fontEncodings = DefaultPdfEncodings.Encodings.Keys;
        FontEncodings = new ObservableCollection<string>(fontEncodings);

        var textPresenters = DefaultPageNumberTextPresenters.PageNumberTextPresenters.Keys;
        TextPresenters = new ObservableCollection<string>(textPresenters);

        var fillColors = DefaultColors.Colors.Keys;
        FillColors = new ObservableCollection<string>(fillColors);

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

    public TabAlignment HorizontalAlignment
    {
        get => _horizontalAlignment;
        set => SetProperty(ref _horizontalAlignment, value);
    }

    public VerticalAlignment VerticalAlignment
    {
        get => _verticalAlignment;
        set => SetProperty(ref _verticalAlignment, value);
    }

    public string TextPresenter
    {
        get => _textPresenter;
        set => SetProperty(ref _textPresenter, value);
    }

    public bool ConsiderLeftPageMargin
    {
        get => _considerLeftPageMargin;
        set => SetProperty(ref _considerLeftPageMargin, value);
    }

    public bool ConsiderTopPageMargin
    {
        get => _considerTopPageMargin;
        set => SetProperty(ref _considerTopPageMargin, value);
    }

    public bool ConsiderRightPageMargin
    {
        get => _considerRightPageMargin;
        set => SetProperty(ref _considerRightPageMargin, value);
    }

    public bool ConsiderBottomPageMargin
    {
        get => _considerBottomPageMargin;
        set => SetProperty(ref _considerBottomPageMargin, value);
    }

    public bool IsPageShouldBeIncreased
    {
        get => _isPageShouldBeIncreased;
        set => SetProperty(ref _isPageShouldBeIncreased, value);
    }

    public string FillColor
    {
        get => _fillColor;
        set => SetProperty(ref _fillColor, value);
    }

    public string ShiftContentPages
    {
        get => _shiftContentPages;
        set => SetProperty(ref _shiftContentPages, value);
    }

    public float? HorizontalContentShift
    {
        get => _horizontalContentShift;
        set => SetProperty(ref _horizontalContentShift, value);
    }

    public float? VerticalContentShift
    {
        get => _verticalContentShift;
        set => SetProperty(ref _verticalContentShift, value);
    }

    public float? LeftPageIncrease
    {
        get => _leftPageIncrease;
        set => SetProperty(ref _leftPageIncrease, value);
    }

    public float? TopPageIncrease
    {
        get => _topPageIncrease;
        set => SetProperty(ref _topPageIncrease, value);
    }

    public float? RightPageIncrease
    {
        get => _rightPageIncrease;
        set => SetProperty(ref _rightPageIncrease, value);
    }

    public float? BottomPageIncrease
    {
        get => _bottomPageIncrease;
        set => SetProperty(ref _bottomPageIncrease, value);
    }

    public ObservableCollection<TabAlignment> HorizontalAlignments { get; }
    public ObservableCollection<VerticalAlignment> VerticalAlignments { get; }

    public ObservableCollection<string> FontFamilies { get; }
    public ObservableCollection<string> FontColors { get; }
    public ObservableCollection<string> FontEncodings { get; }
    public ObservableCollection<string> TextPresenters { get; }
    public ObservableCollection<string> FillColors { get; }

    protected override ToolType ToolType => ToolType.AddPageNumbers;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !TryGetNumberOfPages(out int numberOfPages))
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

        var pageNumberStyle = new PageNumberStyle()
        {
            FontInfo = textFontInfo,
            HorizontalAlignment = HorizontalAlignment,
            VerticalAlignment = VerticalAlignment,
            Margin = margin,
            ConsiderLeftPageMargin = ConsiderLeftPageMargin,
            ConsiderTopPageMargin = ConsiderTopPageMargin,
            ConsiderRightPageMargin = ConsiderRightPageMargin,
            ConsiderBottomPageMargin = ConsiderBottomPageMargin,
            TextPresenter = DefaultPageNumberTextPresenters.PageNumberTextPresenters[TextPresenter]
        };

        PageContentShift[]? pageContentShifts = null;

        if (!string.IsNullOrEmpty(ShiftContentPages))
        {
            if (!TryParsePageContentShifts(out pageContentShifts))
            {
                string message = $"{SettingsVM.Locale.IncorrectShiftContentPagesMessage}.";
                MainWindowMessage.ShowWarningDialog(message);
                return Task.CompletedTask;
            }
        }

        Ypdf.Core.Tools.ITool tool;
        var addPageNumbersTool = new AddPageNumbersTool(pageNumberStyle, pageContentShifts);

        if (IsPageShouldBeIncreased)
        {
            IEnumerable<PageSizeAdjustment> pageSizeAdjustments = Enumerable
                .Range(1, numberOfPages)
                .Select(i =>
                {
                    return new PageSizeAdjustment(
                        i,
                        LeftPageIncrease ?? 0,
                        TopPageIncrease ?? 0,
                        RightPageIncrease ?? 0,
                        BottomPageIncrease ?? 0);
                });

            var increasePageSizeTool = new IncreasePageSizeTool(
                pageSizeAdjustments,
                DefaultColors.Colors[FillColor]);

            tool = new ToolsPipeline([increasePageSizeTool, addPageNumbersTool]);
        }
        else
        {
            tool = addPageNumbersTool;
        }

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

        ConsiderLeftPageMargin = true;
        ConsiderTopPageMargin = true;
        ConsiderRightPageMargin = true;
        ConsiderBottomPageMargin = true;
        IsPageShouldBeIncreased = false;

        ShiftContentPages = string.Empty;
        HorizontalContentShift = null;
        VerticalContentShift = null;

        LeftPageIncrease = null;
        TopPageIncrease = null;
        RightPageIncrease = null;
        BottomPageIncrease = null;

        SetDefaultItems();
    }

    private bool TryGetNumberOfPages(out int numberOfPages)
    {
        try
        {
            numberOfPages = PdfInfo.GetNumberOfPages(InputFilePath);
            return true;
        }
        catch
        {
            numberOfPages = default;
            return false;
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
        const string initialFileName = "PdfWithPageNumbers";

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

    private bool TryParsePageContentShifts(out PageContentShift[] contentShifts)
    {
        string data = $"{ShiftContentPages}:{HorizontalContentShift},{VerticalContentShift}";

        try
        {
            contentShifts = PageContentShift.ParseMany(data).ToArray();
            return true;
        }
        catch
        {
            contentShifts = Array.Empty<PageContentShift>();
            return false;
        }
    }

    private void SetDefaultItems()
    {
        SetDefaultFontFamily();
        SetDefaultFontColor();
        SetDefaultFontEncoding();
        SetDefaultHorizontalAlignment();
        SetDefaultVerticalAlignment();
        SetDefaultTextPresenter();
        SetDefaultFillColor();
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

    private void SetDefaultHorizontalAlignment()
    {
        if (HorizontalAlignments.Contains(TabAlignment.CENTER))
            HorizontalAlignment = TabAlignment.CENTER;
        else if (HorizontalAlignments.Count > 0)
            HorizontalAlignment = HorizontalAlignments[0];
        else
            HorizontalAlignment = TabAlignment.CENTER;
    }

    private void SetDefaultVerticalAlignment()
    {
        if (VerticalAlignments.Contains(VerticalAlignment.BOTTOM))
            VerticalAlignment = VerticalAlignment.BOTTOM;
        else if (VerticalAlignments.Count > 0)
            VerticalAlignment = VerticalAlignments[0];
        else
            VerticalAlignment = VerticalAlignment.BOTTOM;
    }

    private void SetDefaultTextPresenter()
    {
        var defaultPresenter = DefaultPageNumberTextPresenters.PageNumberTextPresenters
            .First(t => t.Key == nameof(PageNumberTextPresenter.Default));

        if (TextPresenters.Contains(defaultPresenter.Key))
            TextPresenter = defaultPresenter.Key;
        else if (TextPresenters.Count > 0)
            TextPresenter = TextPresenters[0];
        else if (DefaultPageNumberTextPresenters.PageNumberTextPresenters.Count > 0)
            TextPresenter = DefaultPageNumberTextPresenters.PageNumberTextPresenters.First().Key;
        else
            TextPresenter = string.Empty;
    }

    private void SetDefaultFillColor()
    {
        var black = DefaultColors.Colors.First(t => t.Value == ColorConstants.BLACK);

        if (FillColors.Contains(black.Key))
            FillColor = black.Key;
        else if (FillColors.Count > 0)
            FillColor = FillColors[0];
        else
            FillColor = ColorConstants.BLACK.ToString() ?? string.Empty;
    }
}
