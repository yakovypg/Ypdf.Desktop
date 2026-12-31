using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Design.Pages;
using Ypdf.Core.Enumeration;
using Ypdf.Core.Informing;
using Ypdf.Core.Parsers;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Collections;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.Models.Paging;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class HandlePagesViewModel : PdfToolViewModel, IFilePathContainer, IPageCollectionContainer
{
    private int _sourcePdfFilePageCount;

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string _orderOfPages = string.Empty;

    // Constructor for Designer
    public HandlePagesViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public HandlePagesViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        Pages = new ExtendedObservableCollection<PageHandlingInfo>();
        Pages.CollectionChanged += (s, e) => UpdatePagePositions();

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
        ReorderPagesCommand = new RelayCommand<string>(ReorderPages);
        TurnPagesLeftCommand = new RelayCommand<string>(TurnPagesLeft);
        TurnPagesRightCommand = new RelayCommand<string>(TurnPagesRight);
        RemovePagesCommand = new RelayCommand<string>(RemovePages);
        TurnPageLeftCommand = new RelayCommand<int>(TurnPageLeft);
        TurnPageRightCommand = new RelayCommand<int>(TurnPageRight);
        RemovePageCommand = new RelayCommand<int>(RemovePage);
    }

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }
    public IRelayCommand<string> ReorderPagesCommand { get; }
    public IRelayCommand<string> TurnPagesLeftCommand { get; }
    public IRelayCommand<string> TurnPagesRightCommand { get; }
    public IRelayCommand<string> RemovePagesCommand { get; }
    public IRelayCommand<int> TurnPageLeftCommand { get; }
    public IRelayCommand<int> TurnPageRightCommand { get; }
    public IRelayCommand<int> RemovePageCommand { get; }

    public bool IsAnyPagesLeft => Pages.Count > 0;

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

    public string OrderOfPages
    {
        get => _orderOfPages;
        private set => SetProperty(ref _orderOfPages, value);
    }

    public ExtendedObservableCollection<PageHandlingInfo> Pages { get; }
    ObservableCollection<PageHandlingInfo> IPageCollectionContainer.Pages => Pages;

    protected override ToolType ToolType => ToolType.HandlePages;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !VerifyPageCount())
            return Task.CompletedTask;

        RemovePageTool removePageTool = CreateRemovePageTool();
        MovePageTool movePageTool = CreateMovePageTool();
        RotateTool rotateTool = CreateRotateTool();

        var toolPipeline = new ToolsPipeline([removePageTool, movePageTool, rotateTool]);
        string outputFilePath = CorrectOutputFilePath(OutputFilePath, "pdf");

        return new Task(() =>
        {
            toolPipeline.Execute(InputFilePath, outputFilePath);
        });
    }

    protected override void Reset()
    {
        _sourcePdfFilePageCount = 0;

        Pages.Clear();

        InputFilePath = string.Empty;
        OutputFilePath = string.Empty;
        OrderOfPages = string.Empty;
    }

    private static bool TryParsePageRanges(string? data, out PageRange[] pageRanges)
    {
        if (string.IsNullOrWhiteSpace(data))
        {
            pageRanges = Array.Empty<PageRange>();
            return false;
        }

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

    private RemovePageTool CreateRemovePageTool()
    {
        IEnumerable<int> allPages = Enumerable.Range(1, _sourcePdfFilePageCount);
        IEnumerable<int> currPages = Pages.Select(t => t.PageNumber);
        IEnumerable<int> pagesToRemove = allPages.Except(currPages);

        return new RemovePageTool(pagesToRemove);
    }

    private MovePageTool CreateMovePageTool()
    {
        var orderedPages = Pages
            .OrderBy(t => t.PageNumber)
            .Select((t, i) => (Page: t, PageNumber: i + 1))
            .ToArray();

        int[] normalizedPageOrder = new int[Pages.Count];

        for (int i = 0; i < Pages.Count; ++i)
        {
            int normalizedPageNumber = orderedPages.First(t => t.Page == Pages[i]).PageNumber;
            normalizedPageOrder[i] = normalizedPageNumber;
        }

        var pageOrder = new PageOrder(normalizedPageOrder);

        return new MovePageTool(pageOrder);
    }

    private RotateTool CreateRotateTool()
    {
        IEnumerable<PageRotation> pageRotations = Pages
            .Select(t => new PageRotation(t.Position, t.RotationAngle));

        return new RotateTool(pageRotations);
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
        const string initialFileName = "HandledPdf";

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

    private bool VerifyPageCount()
    {
        string? allPagedRemoved = SettingsVM.Locale.AllPagedRemovedMessage;
        string? operationCouldNotBePerformed = SettingsVM.Locale.OperationCouldNotBePerformedMessage;
        string message = $"{allPagedRemoved}. {operationCouldNotBePerformed}";

        return InformIfIncorrect(IsAnyPagesLeft, message);
    }

    private void ReorderPages(string? pagesStr)
    {
        if (!TryParsePageRanges(pagesStr, out PageRange[] pageRanges))
        {
            string message = $"{SettingsVM.Locale.IncorrectPagesMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return;
        }

        List<int> currPages = Pages.Select(t => t.PageNumber).ToList();

        IEnumerable<int> newOrder = PageRange.GetAllItems(pageRanges)
            .Where(t => currPages.Contains(t))
            .Distinct();

        if (newOrder.Count() < currPages.Count)
        {
            var remainingPages = currPages.Except(newOrder).OrderBy(t => t);
            newOrder = newOrder.Concat(remainingPages);
        }

        PageHandlingInfo[] orderedPages = newOrder
            .Select(n => Pages.First(t => t.PageNumber == n))
            .ToArray();

        Pages.ReplaceItems(orderedPages);
    }

    private void TurnPagesLeft(string? pagesStr)
    {
        TurnPages(pagesStr, TurnPageLeft);
    }

    private void TurnPagesRight(string? pagesStr)
    {
        TurnPages(pagesStr, TurnPageRight);
    }

    private void TurnPages(string? pagesStr, Action<int> turnAction)
    {
        if (!TryParsePageRanges(pagesStr, out PageRange[] pageRanges))
        {
            string message = $"{SettingsVM.Locale.IncorrectPagesMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return;
        }

        int[] pages = PageRange.GetAllItems(pageRanges).ToArray();

        foreach (int page in pages)
        {
            turnAction?.Invoke(page);
        }
    }

    private void RemovePages(string? pagesStr)
    {
        if (!TryParsePageRanges(pagesStr, out PageRange[] pageRanges))
        {
            string message = $"{SettingsVM.Locale.IncorrectPagesMessage}.";
            MainWindowMessage.ShowErrorDialog(message);
            return;
        }

        int[] pages = PageRange.GetAllItems(pageRanges).ToArray();

        foreach (int page in pages)
        {
            RemovePage(page);
        }
    }

    private void TurnPageLeft(int pageNumber)
    {
        PageHandlingInfo? page = Pages.FirstOrDefault(t => t.PageNumber == pageNumber);
        page?.TurnLeft90();
    }

    private void TurnPageRight(int pageNumber)
    {
        PageHandlingInfo? page = Pages.FirstOrDefault(t => t.PageNumber == pageNumber);
        page?.TurnRight90();
    }

    private void RemovePage(int pageNumber)
    {
        PageHandlingInfo? page = Pages.FirstOrDefault(t => t.PageNumber == pageNumber);

        if (page is not null)
            Pages.Remove(page);
    }

    private void UpdatePagePositions()
    {
        for (int i = 0; i < Pages.Count; ++i)
        {
            Pages[i].Position = i + 1;
        }
    }

    private bool TryLoadPdfConfig(string path)
    {
        int pageCount;

        try
        {
            pageCount = PdfInfo.GetNumberOfPages(path);
        }
        catch
        {
            return false;
        }

        if (pageCount == 0)
            return false;

        _sourcePdfFilePageCount = pageCount;

        Pages.Clear();

        for (int i = 1; i <= pageCount; ++i)
            Pages.Add(new PageHandlingInfo(i, i));

        return true;
    }
}
