using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Threading;
using MsBox.Avalonia.Enums;
using Ypdf.Desktop.Infrastructure.Communication;
using Ypdf.Desktop.Infrastructure.Search;
using Ypdf.Desktop.Infrastructure.Services;
using Ypdf.Desktop.Models;
using Ypdf.Desktop.Models.Informing;
using Ypdf.Desktop.ViewModels.Pages;

namespace Ypdf.Desktop.ViewModels.Base;

internal abstract class PdfToolViewModel : ViewModelBase
{
    public PdfToolViewModel(SettingsViewModel settingsVM, TasksViewModel tasksVM)
    {
        SettingsVM = settingsVM;
        TasksVM = tasksVM;
    }

    public SettingsViewModel SettingsVM { get; }
    public TasksViewModel TasksVM { get; }

    protected abstract ToolType ToolType { get; }
    protected abstract string InputFilesPresenter { get; }

    protected static bool InformIfIncorrect(bool isCorrect, string? message)
    {
        if (isCorrect)
            return true;

        MainWindowMessage.ShowInformationDialog(message + ".");
        return false;
    }

    protected static string CorrectOutputFilePath(string outputFilePath, string expectedExtension)
    {
        if (string.IsNullOrEmpty(outputFilePath))
            return outputFilePath;

        string expectedPathEnding = $".{expectedExtension}";

        return !outputFilePath.EndsWith(expectedPathEnding, StringComparison.OrdinalIgnoreCase)
            ? outputFilePath + expectedPathEnding
            : outputFilePath;
    }

    protected static bool IsPathToPdf(string path)
    {
        return path.EndsWith("pdf", StringComparison.OrdinalIgnoreCase);
    }

    protected static bool IsPathToTxt(string path)
    {
        return path.EndsWith("txt", StringComparison.OrdinalIgnoreCase);
    }

    protected static bool LocalizeCollectionItem<T>(
        ObservableCollection<T> collection,
        int itemIndex,
        T localizedValue)
    {
        if (collection.Count <= itemIndex)
            return false;

        if (!(collection[itemIndex]?.Equals(localizedValue) ?? false))
        {
            collection[itemIndex] = localizedValue;
            return true;
        }

        return false;
    }

    protected abstract Task CreateToolExecutionTask();
    protected abstract void Reset();

    protected async Task<bool> CheckFileExists(string? path)
    {
        if (!File.Exists(path))
            return true;

        if (WindowFinder.FindMainWindow() is not Window mainWindow)
            return false;

        string? fileExistsMessage = SettingsVM.Locale.FileExistsMessage;
        string? replaceMessage = SettingsVM.Locale.ReplaceItMessage;

        QuickMessage quickMessage = new($"{fileExistsMessage}: {path}. {replaceMessage}?");
        ButtonResult msgResult = await quickMessage.ShowQuestionDialog(mainWindow);

        return msgResult == ButtonResult.Yes;
    }

    protected void VerifyOutputFileNotExistsAndExecuteTool(string outputFilePath)
    {
        _ = CheckFileExists(outputFilePath).ContinueWith(t =>
        {
            if (t.Result)
            {
                ExecuteTool();
                PreformPostExecutionActions();
            }
            else
            {
                Dispatcher.UIThread.Post(() =>
                {
                    string? message = SettingsVM.Locale.FileExistsMessage;
                    MainWindowMessage.ShowErrorDialog($"{message}: {outputFilePath}");
                });
            }
        });
    }

    protected void ExecuteTool()
    {
        string? toolIcon = ToolInfoService.GetIconName(ToolType);
        string? toolName = ToolInfoService.GetToolName(ToolType, SettingsVM.Locale);

        Task executionTask = CreateToolExecutionTask();

        var taskExecutionInfo = new ToolExecutionInfo(toolName, toolIcon, InputFilesPresenter, executionTask, ToolExecutionStatus.Running)
        {
            StatusBrush = ToolInfoService.GetExecutionStatusColor(ToolExecutionStatus.Running, SettingsVM.Theme)
        };

        taskExecutionInfo.StatusChanged += newStatus =>
        {
            taskExecutionInfo.StatusBrush = ToolInfoService.GetExecutionStatusColor(newStatus, SettingsVM.Theme);
        };

        TasksVM.Tasks.Insert(0, taskExecutionInfo);

        executionTask.Start();

        _ = executionTask.ContinueWith(t =>
        {
            if (t.IsCompletedSuccessfully)
            {
                taskExecutionInfo.MakeCompleted();

                TasksVM.RunningTasksCount--;
                TasksVM.CompletedTasksCount++;
            }
            else
            {
                taskExecutionInfo.MakeFaulted();

                TasksVM.RunningTasksCount--;
                TasksVM.FaultedTasksCount++;
            }
        });
    }

    private void PreformPostExecutionActions()
    {
        if (SettingsVM.ResetAfterExecution)
            Reset();
    }
}
