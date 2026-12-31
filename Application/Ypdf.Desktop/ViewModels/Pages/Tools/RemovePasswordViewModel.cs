using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Security;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class RemovePasswordViewModel : PdfToolViewModel, IFilePathContainer
{
    private const char DEFAULTPASSWORDCHAR = '*';

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isPasswordSpecified;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string _password = string.Empty;
    private bool _showPassword;
    private char? _passwordChar = DEFAULTPASSWORDCHAR;

    // Constructor for Designer
    public RemovePasswordViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public RemovePasswordViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);
    }

    public IRelayCommand ExecuteCommand { get; }
    public IRelayCommand ResetCommand { get; }
    public IRelayCommand SelectInputFilePathCommand { get; }
    public IRelayCommand SelectOutputFilePathCommand { get; }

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

    public bool IsPasswordSpecified
    {
        get => _isPasswordSpecified;
        private set => SetProperty(ref _isPasswordSpecified, value);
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

    public string Password
    {
        get => _password;
        set
        {
            SetProperty(ref _password, value);
            IsPasswordSpecified = !string.IsNullOrEmpty(value);
        }
    }

    public bool ShowPassword
    {
        get => _showPassword;
        set
        {
            SetProperty(ref _showPassword, value);
            PasswordChar = value ? null : DEFAULTPASSWORDCHAR;
        }
    }

    public char? PasswordChar
    {
        get => _passwordChar;
        private set => SetProperty(ref _passwordChar, value);
    }

    protected override ToolType ToolType => ToolType.RemovePassword;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !VerifyPassword())
            return Task.CompletedTask;

        var pdfPassword = new PdfPassword(Password, Password);
        var tool = new RemovePasswordTool(pdfPassword);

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
        Password = string.Empty;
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
        const string initialFileName = "Decrypted";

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

    private bool VerifyPassword()
    {
        return InformIfIncorrect(IsPasswordSpecified, SettingsVM.Locale.SpecifyPasswordMessage);
    }
}
