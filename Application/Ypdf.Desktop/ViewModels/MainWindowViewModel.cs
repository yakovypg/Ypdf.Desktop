using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia.Enums;
using Ypdf.Desktop.AppConfig;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Infrastructure.Reflection;
using Ypdf.Desktop.Infrastructure.Search;
using Ypdf.Desktop.Infrastructure.Services;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.Localization;
using Ypdf.Desktop.Models.Settings;
using Ypdf.Desktop.Models.Themes;
using Ypdf.Desktop.ViewModels.Pages;

namespace Ypdf.Desktop.ViewModels;

internal sealed class MainWindowViewModel : ViewModelBase
{
    private bool _isRunningTasksChecked;

    private bool _isFavoriteToolsVisible = true;
    private bool _isToolsVisible;
    private bool _isSettingsVisible;
    private bool _isTasksVisible;

    public MainWindowViewModel()
    {
        Directories.Prepare();
        FilePaths.Prepare();

        SettingsVM = new SettingsViewModel();
        TasksVM = new TasksViewModel(SettingsVM);

        var allTools = DefaultTools.Get(SettingsVM.Locale, SettingsVM.Theme);
        var favoritesTools = new ObservableCollection<Tool>();

        FavoriteToolsVM = new ToolsViewModel(SettingsVM, TasksVM, favoritesTools, favoritesTools);
        ToolsVM = new ToolsViewModel(SettingsVM, TasksVM, allTools, favoritesTools);

        SettingsVM.LocaleUpdated += FavoriteToolsVM.UpdateLocale;
        SettingsVM.LocaleUpdated += ToolsVM.UpdateLocale;
        SettingsVM.ThemeUpdated += FavoriteToolsVM.UpdateTheme;
        SettingsVM.ThemeUpdated += ToolsVM.UpdateTheme;

        CheckRunningTasksCommand = new RelayCommand<CancelEventArgs>(CheckRunningTasks);
        SaveApplicationConfigurationCommand = new RelayCommand<CancelEventArgs>(SaveApplicationConfiguration);
        ShowFavoriteToolsCommand = new RelayCommand(ShowFavoriteTools);
        ShowToolsCommand = new RelayCommand(ShowTools);
        ShowSettingsCommand = new RelayCommand(ShowSettings);
        ShowTasksCommand = new RelayCommand(ShowTasks);

        LoadApplicationConfiguration();
        LazyLocalizer.LazyLocalize(this);
    }

    public IRelayCommand<CancelEventArgs> CheckRunningTasksCommand { get; }
    public IRelayCommand<CancelEventArgs> SaveApplicationConfigurationCommand { get; }
    public IRelayCommand ShowFavoriteToolsCommand { get; }
    public IRelayCommand ShowToolsCommand { get; }
    public IRelayCommand ShowSettingsCommand { get; }
    public IRelayCommand ShowTasksCommand { get; }

    public ToolsViewModel FavoriteToolsVM { get; }
    public ToolsViewModel ToolsVM { get; }
    public SettingsViewModel SettingsVM { get; }
    public TasksViewModel TasksVM { get; }

    public bool IsFavoriteToolsVisible
    {
        get => _isFavoriteToolsVisible;
        private set => SetProperty(ref _isFavoriteToolsVisible, value);
    }

    public bool IsToolsVisible
    {
        get => _isToolsVisible;
        private set => SetProperty(ref _isToolsVisible, value);
    }

    public bool IsSettingsVisible
    {
        get => _isSettingsVisible;
        private set => SetProperty(ref _isSettingsVisible, value);
    }

    public bool IsTasksVisible
    {
        get => _isTasksVisible;
        private set => SetProperty(ref _isTasksVisible, value);
    }

    private void LoadApplicationConfiguration()
    {
        if (!ApplicationSettingsService.TryLoad(out ApplicationSettings config))
            return;

        Locale? selectedLocale = config.SelectedLocaleId is not null
            ? SettingsVM.Locales.FirstOrDefault(t => t.Id == config.SelectedLocaleId)
            : SettingsVM.Locales.FirstOrDefault(t => t.Id == DefaultLocales.Locales[0].Id);

        if (selectedLocale is not null)
            SettingsVM.Locale = selectedLocale;
        else if (SettingsVM.Locales.Count > 0)
            SettingsVM.Locale = SettingsVM.Locales[0];

        WindowTheme? selectedTheme = config.SelectedThemeId is not null
            ? SettingsVM.Themes.FirstOrDefault(t => t.Id == config.SelectedThemeId)
            : SettingsVM.Themes.FirstOrDefault(t => t.Id == DefaultThemes.Themes[0].Id);

        if (selectedTheme is not null)
            SettingsVM.Theme = selectedTheme;
        else if (SettingsVM.Themes.Count > 0)
            SettingsVM.Theme = SettingsVM.Themes[0];

        if (config.ResetAfterExecution is not null)
        {
            SettingsVM.ResetAfterExecution = config.ResetAfterExecution.Value;
        }

        if (!string.IsNullOrWhiteSpace(config.PythonAlias))
        {
            SettingsVM.PythonAlias = config.PythonAlias;
        }

        if (!string.IsNullOrWhiteSpace(config.VirtualEnvironmentPath))
        {
            SettingsVM.VirtualEnvironmentPath = config.VirtualEnvironmentPath;
        }

        if (config.FavoriteTools is not null)
        {
            foreach (ToolType toolType in config.FavoriteTools)
            {
                Tool? tool = ToolsVM.Tools.FirstOrDefault(t => t.Type == toolType);

                if (tool is not null)
                {
                    tool.IsFavorite = true;
                    FavoriteToolsVM.FavoriteTools.Add(tool);
                }
            }
        }
    }

    private void CheckRunningTasks(CancelEventArgs? e)
    {
        if (e is null)
            return;

        if (_isRunningTasksChecked || TasksVM.RunningTasksCount == 0)
            return;

        if (WindowFinder.FindMainWindow() is not Window window)
            return;

        string? unfinishedTasksMsg = SettingsVM.Locale.UnfinishedTasksMessage;
        string? exitWithoutWaitingForCompletionMsg = SettingsVM.Locale.ExitWithoutWaitingForCompletionMessage;

        QuickMessage quickMessage = new($"{unfinishedTasksMsg}. {exitWithoutWaitingForCompletionMsg}?");

        _ = quickMessage.ShowQuestionDialog(window).ContinueWith(t =>
        {
            if (t.Result == ButtonResult.Yes)
            {
                _isRunningTasksChecked = true;
                Dispatcher.UIThread.Post(window.Close);
            }
        });

        e.Cancel = true;
    }

    private void SaveApplicationConfiguration(CancelEventArgs? e)
    {
        if (e is null || e.Cancel)
            return;

        List<ToolType> favoriteTools = FavoriteToolsVM.FavoriteTools
            .Select(t => t.Type)
            .ToList();

        // PythonAlias and VirtualEnvironmentPath can be saved only from Settings
        var config = new ApplicationSettings()
        {
            SelectedLocaleId = SettingsVM.Locale.Id,
            SelectedThemeId = SettingsVM.Theme.Id,
            ResetAfterExecution = SettingsVM.ResetAfterExecution,
            FavoriteTools = favoriteTools
        };

        _ = ApplicationSettingsService.TrySaveNotNullValues(config);
    }

    private void ShowFavoriteTools()
    {
        HideAllPages();
        IsFavoriteToolsVisible = true;
    }

    private void ShowTools()
    {
        HideAllPages();
        IsToolsVisible = true;
    }

    private void ShowSettings()
    {
        HideAllPages();
        IsSettingsVisible = true;
    }

    private void ShowTasks()
    {
        HideAllPages();
        IsTasksVisible = true;
    }

    private void HideAllToolPages()
    {
        FavoriteToolsVM.HideAllToolsPages();
        ToolsVM.HideAllToolsPages();
    }

    private void HideAllPages()
    {
        HideAllToolPages();

        IsFavoriteToolsVisible = false;
        IsToolsVisible = false;
        IsSettingsVisible = false;
        IsTasksVisible = false;
    }
}
