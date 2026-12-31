using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using iText.Kernel.Pdf;
using Ypdf.Core.Security;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Default;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class SetPasswordViewModel : PdfToolViewModel, IFilePathContainer
{
    private const char DEFAULTPASSWORDCHAR = '*';

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isAnyPasswordSpecified;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private string _ownerPassword = string.Empty;
    private string _userPassword = string.Empty;
    private string _encryptionAlgorithm = string.Empty;
    private bool _showPassword;
    private char? _passwordChar = DEFAULTPASSWORDCHAR;

    // Constructor for Designer
    public SetPasswordViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public SetPasswordViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
        : base(settingsVM, tasksVM)
    {
        var encryptionAlgorithms = DefaultEncryptionAlgorithms.EncryptionAlgorithms.Keys;
        EncryptionAlgorithms = new ObservableCollection<string>(encryptionAlgorithms);

        ExecuteCommand = new RelayCommand(() => VerifyOutputFileNotExistsAndExecuteTool(OutputFilePath));
        ResetCommand = new RelayCommand(Reset);
        SelectInputFilePathCommand = new RelayCommand(SelectInputFilePath);
        SelectOutputFilePathCommand = new RelayCommand(SelectOutputFilePath);

        SetDefaultItems();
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

    public bool IsAnyPasswordSpecified
    {
        get => _isAnyPasswordSpecified;
        private set => SetProperty(ref _isAnyPasswordSpecified, value);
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

    public string OwnerPassword
    {
        get => _ownerPassword;
        set
        {
            SetProperty(ref _ownerPassword, value);
            IsAnyPasswordSpecified = !string.IsNullOrEmpty(OwnerPassword) || !string.IsNullOrEmpty(UserPassword);
        }
    }

    public string UserPassword
    {
        get => _userPassword;
        set
        {
            SetProperty(ref _userPassword, value);
            IsAnyPasswordSpecified = !string.IsNullOrEmpty(OwnerPassword) || !string.IsNullOrEmpty(UserPassword);
        }
    }

    public string EncryptionAlgorithm
    {
        get => _encryptionAlgorithm;
        set => SetProperty(ref _encryptionAlgorithm, value);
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

    public ObservableCollection<string> EncryptionAlgorithms { get; }

    protected override ToolType ToolType => ToolType.SetPassword;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath())
            return Task.CompletedTask;

        int encryptionAlgorithmCode = DefaultEncryptionAlgorithms.EncryptionAlgorithms[EncryptionAlgorithm];
        var encryptionAlgorithm = new EncryptionAlgorithm(encryptionAlgorithmCode);
        var pdfPassword = new PdfPassword(encryptionAlgorithm, UserPassword ?? string.Empty, OwnerPassword ?? string.Empty);
        var tool = new SetPasswordTool(pdfPassword);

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
        OwnerPassword = string.Empty;
        UserPassword = string.Empty;

        SetDefaultItems();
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
        const string initialFileName = "Encrypted";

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

    private bool VerifyPasswords()
    {
        return InformIfIncorrect(IsAnyPasswordSpecified, SettingsVM.Locale.SpecifyAtLeastOnePasswordMessage);
    }

    private void SetDefaultItems()
    {
        SetDefaultEncryptionAlgorithm();
    }

    private void SetDefaultEncryptionAlgorithm()
    {
        var aes256 = DefaultEncryptionAlgorithms.EncryptionAlgorithms
            .First(t => t.Value == EncryptionConstants.ENCRYPTION_AES_256);

        if (EncryptionAlgorithms.Contains(aes256.Key))
            EncryptionAlgorithm = aes256.Key;
        else if (EncryptionAlgorithms.Count > 0)
            EncryptionAlgorithm = EncryptionAlgorithms[0];
        else
            EncryptionAlgorithm = EncryptionConstants.ENCRYPTION_AES_256.ToString(CultureInfo.InvariantCulture);
    }
}
