using System.Collections.ObjectModel;
using System.Linq;
using Avalonia.Media;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Infrastructure.Reflection;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.Localization;
using Ypdf.Desktop.Models.Themes;
using Ypdf.Desktop.ViewModels.Pages.Tools;

namespace Ypdf.Desktop.ViewModels.Pages;

internal sealed class ToolsViewModel : ViewModelBase, ILazyLocalizable
{
    // Flag to prevent calling the ShowToolPage method
    private bool _isChangeToolAffiliationToFavoritesMethodInvoked;

    private bool _isSplitViewVisible;
    private bool _isMergeViewVisible;
    private bool _isCompressViewVisible;
    private bool _isHandlePagesViewVisible;
    private bool _isCropPagesViewVisible;
    private bool _isDividePagesViewVisible;
    private bool _isAddPageNumbersViewVisible;
    private bool _isAddWatermarkViewVisible;
    private bool _isRemoveWatermarkViewVisible;
    private bool _isImageToPdfViewVisible;
    private bool _isTextToPdfViewVisible;
    private bool _isExtractImagesViewVisible;
    private bool _isExtractTextViewVisible;
    private bool _isSetPasswordViewVisible;
    private bool _isRemovePasswordViewVisible;

    // Constructor for Designer
    public ToolsViewModel()
        : this(new SettingsViewModel(), new TasksViewModel(), null, null)
    {
    }

    public ToolsViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : this(settingsVM, tasksVM, null, null)
    {
    }

    public ToolsViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM, ObservableCollection<Tool>? tools, ObservableCollection<Tool>? favoriteTools = null)
    {
        SettingsVM = settingsVM;
        TasksVM = tasksVM;

        SplitVM = new SplitViewModel(settingsVM, tasksVM);
        MergeVM = new MergeViewModel(settingsVM, tasksVM);
        CompressVM = new CompressViewModel(settingsVM, tasksVM);
        HandlePagesVM = new HandlePagesViewModel(settingsVM, tasksVM);
        CropPagesVM = new CropPagesViewModel(settingsVM, tasksVM);
        DividePagesVM = new DividePagesViewModel(settingsVM, tasksVM);
        AddPageNumbersVM = new AddPageNumbersViewModel(settingsVM, tasksVM);
        AddWatermarkVM = new AddWatermarkViewModel(settingsVM, tasksVM);
        RemoveWatermarkVM = new RemoveWatermarkViewModel(settingsVM, tasksVM);
        ImageToPdfVM = new ImageToPdfViewModel(settingsVM, tasksVM);
        TextToPdfVM = new TextToPdfViewModel(settingsVM, tasksVM);
        ExtractImagesVM = new ExtractImagesViewModel(settingsVM, tasksVM);
        ExtractTextVM = new ExtractTextViewModel(settingsVM, tasksVM);
        SetPasswordVM = new SetPasswordViewModel(settingsVM, tasksVM);
        RemovePasswordVM = new RemovePasswordViewModel(settingsVM, tasksVM);

        Tools = tools ?? DefaultTools.Get(settingsVM.Locale, settingsVM.Theme);
        FavoriteTools = favoriteTools ?? new ObservableCollection<Tool>();

        ChangeToolAffiliationToFavoritesCommand = new RelayCommand<ToolType>(ChangeToolAffiliationToFavorites);
        ShowToolPageCommand = new RelayCommand<ToolType>(ShowToolPage);
    }

    public IRelayCommand<ToolType> ChangeToolAffiliationToFavoritesCommand { get; }
    public IRelayCommand<ToolType> ShowToolPageCommand { get; }

    public SettingsViewModel SettingsVM { get; }
    public TasksViewModel TasksVM { get; }

    public SplitViewModel SplitVM { get; }
    public MergeViewModel MergeVM { get; }
    public CompressViewModel CompressVM { get; }
    public HandlePagesViewModel HandlePagesVM { get; }
    public CropPagesViewModel CropPagesVM { get; }
    public DividePagesViewModel DividePagesVM { get; }
    public AddPageNumbersViewModel AddPageNumbersVM { get; }
    public AddWatermarkViewModel AddWatermarkVM { get; }
    public RemoveWatermarkViewModel RemoveWatermarkVM { get; }
    public ImageToPdfViewModel ImageToPdfVM { get; }
    public TextToPdfViewModel TextToPdfVM { get; }
    public ExtractImagesViewModel ExtractImagesVM { get; }
    public ExtractTextViewModel ExtractTextVM { get; }
    public SetPasswordViewModel SetPasswordVM { get; }
    public RemovePasswordViewModel RemovePasswordVM { get; }

    public bool IsSplitViewVisible
    {
        get => _isSplitViewVisible;
        private set => SetProperty(ref _isSplitViewVisible, value);
    }

    public bool IsMergeViewVisible
    {
        get => _isMergeViewVisible;
        private set => SetProperty(ref _isMergeViewVisible, value);
    }

    public bool IsCompressViewVisible
    {
        get => _isCompressViewVisible;
        private set => SetProperty(ref _isCompressViewVisible, value);
    }

    public bool IsHandlePagesViewVisible
    {
        get => _isHandlePagesViewVisible;
        private set => SetProperty(ref _isHandlePagesViewVisible, value);
    }

    public bool IsCropPagesViewVisible
    {
        get => _isCropPagesViewVisible;
        private set => SetProperty(ref _isCropPagesViewVisible, value);
    }

    public bool IsDividePagesViewVisible
    {
        get => _isDividePagesViewVisible;
        private set => SetProperty(ref _isDividePagesViewVisible, value);
    }

    public bool IsAddPageNumbersViewVisible
    {
        get => _isAddPageNumbersViewVisible;
        private set => SetProperty(ref _isAddPageNumbersViewVisible, value);
    }

    public bool IsAddWatermarkViewVisible
    {
        get => _isAddWatermarkViewVisible;
        private set => SetProperty(ref _isAddWatermarkViewVisible, value);
    }

    public bool IsRemoveWatermarkViewVisible
    {
        get => _isRemoveWatermarkViewVisible;
        private set => SetProperty(ref _isRemoveWatermarkViewVisible, value);
    }

    public bool IsImageToPdfViewVisible
    {
        get => _isImageToPdfViewVisible;
        private set => SetProperty(ref _isImageToPdfViewVisible, value);
    }

    public bool IsTextToPdfViewVisible
    {
        get => _isTextToPdfViewVisible;
        private set => SetProperty(ref _isTextToPdfViewVisible, value);
    }

    public bool IsExtractImagesViewVisible
    {
        get => _isExtractImagesViewVisible;
        private set => SetProperty(ref _isExtractImagesViewVisible, value);
    }

    public bool IsExtractTextViewVisible
    {
        get => _isExtractTextViewVisible;
        private set => SetProperty(ref _isExtractTextViewVisible, value);
    }

    public bool IsSetPasswordViewVisible
    {
        get => _isSetPasswordViewVisible;
        private set => SetProperty(ref _isSetPasswordViewVisible, value);
    }

    public bool IsRemovePasswordViewVisible
    {
        get => _isRemovePasswordViewVisible;
        private set => SetProperty(ref _isRemovePasswordViewVisible, value);
    }

    public ObservableCollection<Tool> Tools { get; }
    public ObservableCollection<Tool> FavoriteTools { get; }

    public void Localize()
    {
        LazyLocalizer.LazyLocalize(this);
    }

    public void UpdateLocale(ILocale locale)
    {
        if (locale is null)
            return;

        foreach (Tool tool in Tools)
        {
            tool.Name = tool.Type switch
            {
                ToolType.Split => locale.Split ?? string.Empty,
                ToolType.Merge => locale.Merge ?? string.Empty,
                ToolType.Compress => locale.Compress ?? string.Empty,
                ToolType.HandlePages => locale.HandlePages ?? string.Empty,
                ToolType.CropPages => locale.CropPages ?? string.Empty,
                ToolType.DividePages => locale.DividePages ?? string.Empty,
                ToolType.AddPageNumbers => locale.AddPageNumbers ?? string.Empty,
                ToolType.AddWatermark => locale.AddWatermark ?? string.Empty,
                ToolType.RemoveWatermark => locale.RemoveWatermark ?? string.Empty,
                ToolType.ImageToPdf => locale.ImageToPdf ?? string.Empty,
                ToolType.TextToPdf => locale.TextToPdf ?? string.Empty,
                ToolType.ExtractImages => locale.ExtractImages ?? string.Empty,
                ToolType.ExtractText => locale.ExtractText ?? string.Empty,
                ToolType.SetPassword => locale.SetPassword ?? string.Empty,
                ToolType.RemovePassword => locale.RemovePassword ?? string.Empty,
                _ => string.Empty,
            };
        }
    }

    public void UpdateTheme(IWindowTheme theme)
    {
        if (theme is null)
            return;

        foreach (Tool tool in Tools)
        {
            tool.FavoriteStarBrush = theme.FavoriteStarIconForeground ?? Brushes.Black;
            tool.NotFavoriteStarBrush = theme.NotFavoriteStarIconForeground ?? Brushes.Black;
        }
    }

    public void HideAllToolsPages()
    {
        IsSplitViewVisible = false;
        IsMergeViewVisible = false;
        IsCompressViewVisible = false;
        IsHandlePagesViewVisible = false;
        IsCropPagesViewVisible = false;
        IsDividePagesViewVisible = false;
        IsAddPageNumbersViewVisible = false;
        IsAddWatermarkViewVisible = false;
        IsRemoveWatermarkViewVisible = false;
        IsImageToPdfViewVisible = false;
        IsTextToPdfViewVisible = false;
        IsExtractImagesViewVisible = false;
        IsExtractTextViewVisible = false;
        IsSetPasswordViewVisible = false;
        IsRemovePasswordViewVisible = false;
    }

    private void ChangeToolAffiliationToFavorites(ToolType toolType)
    {
        _isChangeToolAffiliationToFavoritesMethodInvoked = true;

        Tool? tool = Tools.FirstOrDefault(t => t.Type == toolType);

        if (tool is null)
            return;

        if (tool.IsFavorite)
            FavoriteTools.Remove(tool);
        else
            FavoriteTools.Add(tool);

        tool.IsFavorite = !tool.IsFavorite;
    }

    private void ShowToolPage(ToolType toolType)
    {
        if (_isChangeToolAffiliationToFavoritesMethodInvoked)
        {
            _isChangeToolAffiliationToFavoritesMethodInvoked = false;
            return;
        }

        if (!Tools.Any(t => t.Type == toolType))
            return;

        HideAllToolsPages();

        switch (toolType)
        {
            case ToolType.Split: IsSplitViewVisible = true; break;
            case ToolType.Merge: IsMergeViewVisible = true; break;
            case ToolType.Compress: IsCompressViewVisible = true; break;
            case ToolType.HandlePages: IsHandlePagesViewVisible = true; break;
            case ToolType.CropPages: IsCropPagesViewVisible = true; break;
            case ToolType.DividePages: IsDividePagesViewVisible = true; break;
            case ToolType.AddPageNumbers: IsAddPageNumbersViewVisible = true; break;
            case ToolType.AddWatermark: IsAddWatermarkViewVisible = true; break;
            case ToolType.RemoveWatermark: IsRemoveWatermarkViewVisible = true; break;
            case ToolType.ImageToPdf: IsImageToPdfViewVisible = true; break;
            case ToolType.TextToPdf: IsTextToPdfViewVisible = true; break;
            case ToolType.ExtractImages: IsExtractImagesViewVisible = true; break;
            case ToolType.ExtractText: IsExtractTextViewVisible = true; break;
            case ToolType.SetPassword: IsSetPasswordViewVisible = true; break;
            case ToolType.RemovePassword: IsRemovePasswordViewVisible = true; break;
            default: break;
        }
    }
}
