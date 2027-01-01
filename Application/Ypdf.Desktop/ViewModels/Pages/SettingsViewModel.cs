using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Runtime.Python;
using Ypdf.Desktop.AppConfig;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Infrastructure.Services;
using Ypdf.Desktop.Models.Informing;
using Ypdf.Desktop.Models.Localization;
using Ypdf.Desktop.Models.Settings;
using Ypdf.Desktop.Models.Themes;

namespace Ypdf.Desktop.ViewModels.Pages;

internal sealed class SettingsViewModel : ViewModelBase
{
    private const string VKPAGEURL = "";
    private const string GITHUBPAGEURL = "https://github.com/yakovypg/Ypdf";

    private ILocale _locale = DefaultLocales.English;
    private IWindowTheme _theme = DefaultThemes.Light;
    private IAppInfo _appVersion = AppInfoService.GetAppInfo();
    private bool _resetAfterExecution;
    private string _pythonAlias = string.Empty;
    private string _virtualEnvironmentPath = string.Empty;

    public SettingsViewModel()
    {
        bool isLocalesLoaded = LocalesService.TryLoadLocales(out ObservableCollection<Locale> locales)
            && locales.Count > 0;

        bool isThemesLoaded = ThemesService.TryLoadThemes(out ObservableCollection<WindowTheme> themes)
            && themes.Count > 0;

        Locales = isLocalesLoaded ? locales : DefaultLocales.Locales;
        Themes = isThemesLoaded ? themes : DefaultThemes.Themes;

        if (!isLocalesLoaded && Locales.Count > 0)
            Locale = Locales[0];

        if (!isThemesLoaded && Themes.Count > 0)
            Theme = Themes[0];

        PythonDetector.DetectPythonAlias(out string pythonAlias);
        PythonAlias = pythonAlias;

        VirtualEnvironmentPath = Directories.DefaultVirtualEnvironment;

        SaveSettingsCommand = new RelayCommand(TrySaveSettings);
        OpenVkPageCommand = new RelayCommand(OpenVkPage);
        OpenGitHubPageCommand = new RelayCommand(OpenGitHubPage);
    }

    internal delegate void LocaleUpdatedHandler(ILocale locale);
    internal delegate void ThemeUpdatedHandler(IWindowTheme theme);

    public event LocaleUpdatedHandler? LocaleUpdated;
    public event ThemeUpdatedHandler? ThemeUpdated;

    public IRelayCommand SaveSettingsCommand { get; }
    public IRelayCommand OpenVkPageCommand { get; }
    public IRelayCommand OpenGitHubPageCommand { get; }

    public ILocale Locale
    {
        get => _locale;
        set
        {
            SetProperty(ref _locale, value);
            LocaleUpdated?.Invoke(value);
        }
    }

    public IWindowTheme Theme
    {
        get => _theme;
        set
        {
            SetProperty(ref _theme, value);
            ThemeUpdated?.Invoke(value);
        }
    }

    public IAppInfo AppVersion
    {
        get => _appVersion;
        set => SetProperty(ref _appVersion, value);
    }

    public bool ResetAfterExecution
    {
        get => _resetAfterExecution;
        set => SetProperty(ref _resetAfterExecution, value);
    }

    public string PythonAlias
    {
        get => _pythonAlias;
        set => SetProperty(ref _pythonAlias, value);
    }

    public string VirtualEnvironmentPath
    {
        get => _virtualEnvironmentPath;
        set => SetProperty(ref _virtualEnvironmentPath, value);
    }

    public ObservableCollection<Locale> Locales { get; }
    public ObservableCollection<WindowTheme> Themes { get; }

    private void TrySaveSettings()
    {
        // TODO: add localized message
        if (string.IsNullOrWhiteSpace(PythonAlias))
        {
            MainWindowMessage.ShowWarningDialog("TODO");
        }

        // TODO: add localized message
        if (string.IsNullOrWhiteSpace(VirtualEnvironmentPath))
        {
            MainWindowMessage.ShowWarningDialog("TODO");
        }

        try
        {
            var updates = new ApplicationSettings()
            {
                PythonAlias = PythonAlias,
                VirtualEnvironmentPath = VirtualEnvironmentPath
            };

            ApplicationSettingsService.SaveNotNullValues(updates);
        }
        catch (Exception ex)
        {
            MainWindowMessage.ShowErrorDialog(ex.Message);
        }
    }

    private void OpenVkPage()
    {
        _ = UrlService.TryOpenUrl(VKPAGEURL);
    }

    private void OpenGitHubPage()
    {
        _ = UrlService.TryOpenUrl(GITHUBPAGEURL);
    }
}
