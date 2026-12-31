using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Core.Imaging;
using Ypdf.Core.Tools;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.IO;
using Ypdf.Desktop.ViewModels.Base;

namespace Ypdf.Desktop.ViewModels.Pages.Tools;

internal sealed class CompressViewModel : PdfToolViewModel, IFilePathContainer
{
    private const float DEFAULTQUALITYFACTOR = 0.75f;
    private const float DEFAULTSIZEFACTOR = 1.0f;
    private const string DEFAULTEXTENSION = "jpg";
    private const bool DEFAULTCHECKCOMPRESSIONVALIDITYVALUE = true;

    private bool _isInputFilePathSelected;
    private bool _isOutputFilePathSelected;
    private bool _isQualityFactorCorrect = true;
    private bool _isSizeFactorCorrect = true;
    private string _inputFilePath = string.Empty;
    private string _outputFilePath = string.Empty;
    private float _qualityFactor = DEFAULTQUALITYFACTOR;
    private float _sizeFactor = DEFAULTSIZEFACTOR;
    private string _extension = DEFAULTEXTENSION;
    private bool _checkCompressionValidity = DEFAULTCHECKCOMPRESSIONVALIDITYVALUE;

    // Constructor for Designer
    public CompressViewModel()
        : this(new SettingsViewModel(), new TasksViewModel())
    {
    }

    public CompressViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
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

    public bool IsQualityFactorCorrect
    {
        get => _isQualityFactorCorrect;
        private set => SetProperty(ref _isQualityFactorCorrect, value);
    }

    public bool IsSizeFactorCorrect
    {
        get => _isSizeFactorCorrect;
        private set => SetProperty(ref _isSizeFactorCorrect, value);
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

    public float QualityFactor
    {
        get => _qualityFactor;
        set
        {
            SetProperty(ref _qualityFactor, value);
            IsQualityFactorCorrect = value > 0 && value <= 1;
        }
    }

    public float SizeFactor
    {
        get => _sizeFactor;
        set
        {
            SetProperty(ref _sizeFactor, value);
            IsSizeFactorCorrect = _sizeFactor > 0;
        }
    }

    public string Extension
    {
        get => _extension;
        set => SetProperty(ref _extension, value);
    }

    public bool CheckCompressionValidity
    {
        get => _checkCompressionValidity;
        set => SetProperty(ref _checkCompressionValidity, value);
    }

    protected override ToolType ToolType => ToolType.Compress;
    protected override string InputFilesPresenter => InputFilePath;

    public bool SetFilePath(string path)
    {
        return SetInputFilePath(path);
    }

    protected override Task CreateToolExecutionTask()
    {
        if (!VerifyOutputFilePath() || !VerifyQualityFactor() || !VerifySizeFactor())
            return Task.CompletedTask;

        var imageCompression = new ImageCompression(QualityFactor, SizeFactor, Extension);
        var tool = new CompressTool(imageCompression, CheckCompressionValidity);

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
        QualityFactor = DEFAULTQUALITYFACTOR;
        SizeFactor = DEFAULTSIZEFACTOR;
        Extension = DEFAULTEXTENSION;
        CheckCompressionValidity = DEFAULTCHECKCOMPRESSIONVALIDITYVALUE;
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
        const string initialFileName = "Compressed";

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

    private bool VerifyQualityFactor()
    {
        return InformIfIncorrect(IsQualityFactorCorrect, SettingsVM.Locale.SpecifyCorrectQualityFactorMessage);
    }

    private bool VerifySizeFactor()
    {
        return InformIfIncorrect(IsSizeFactorCorrect, SettingsVM.Locale.SpecifyCorrectSizeFactorMessage);
    }
}
