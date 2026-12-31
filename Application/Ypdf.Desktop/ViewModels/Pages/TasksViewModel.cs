using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using CommunityToolkit.Mvvm.Input;
using Ypdf.Desktop.Infrastructure.Extensions;
using Ypdf.Desktop.Models.Informing;

namespace Ypdf.Desktop.ViewModels.Pages;

internal sealed class TasksViewModel : ViewModelBase
{
    private int _runningTasksCount;
    private int _completedTasksCount;
    private int _faultedTasksCount;

    // Constructor for Designer
    public TasksViewModel()
        : this(new SettingsViewModel())
    {
    }

    public TasksViewModel(SettingsViewModel settingsVM)
    {
        SettingsVM = settingsVM;
        Tasks = new ObservableCollection<ToolExecutionInfo>();

        Tasks.CollectionChanged += TasksCollectionChanged;

        DeleteTasksCommand = new RelayCommand<IList>(DeleteTasks);
        DeleteFinishedTasksCommand = new RelayCommand(DeleteFinishedTasks);
    }

    public IRelayCommand<IList> DeleteTasksCommand { get; }
    public IRelayCommand DeleteFinishedTasksCommand { get; }

    public SettingsViewModel SettingsVM { get; }

    public int RunningTasksCount
    {
        get => _runningTasksCount;
        set => SetProperty(ref _runningTasksCount, value);
    }

    public int CompletedTasksCount
    {
        get => _completedTasksCount;
        set => SetProperty(ref _completedTasksCount, value);
    }

    public int FaultedTasksCount
    {
        get => _faultedTasksCount;
        set => SetProperty(ref _faultedTasksCount, value);
    }

    public ObservableCollection<ToolExecutionInfo> Tasks { get; }

    private static (int RunningTasks, int CompletedTasks, int FaultedTasks) ClassifyTasks(IList? tasks)
    {
        if (tasks is null)
            return (0, 0, 0);

        ToolExecutionInfo[] tasksEnumerable = tasks
            .Cast<ToolExecutionInfo>()
            .ToArray();

        int runningTasks = tasksEnumerable.Count(t => t.Status == ToolExecutionStatus.Running);
        int completedTasks = tasksEnumerable.Count(t => t.Status == ToolExecutionStatus.Completed);
        int faultedTasks = tasksEnumerable.Count(t => t.Status == ToolExecutionStatus.Faulted);

        return (runningTasks, completedTasks, faultedTasks);
    }

    private void DeleteTasks(IList? tasksList)
    {
        IEnumerable<ToolExecutionInfo>? tasksToDelete = tasksList?.Cast<ToolExecutionInfo>();
        Tasks.RemoveMany(tasksToDelete);
    }

    private void DeleteFinishedTasks()
    {
        IEnumerable<ToolExecutionInfo> tasksToDelete = Tasks.Where(t => t.Status != ToolExecutionStatus.Running);
        Tasks.RemoveMany(tasksToDelete);
    }

    private void TasksCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        var (oldRunningTasks, oldCompletedTasks, oldFaultedTasks) = ClassifyTasks(e.OldItems);
        var (newRunningTasks, newCompletedTasks, newFaultedTasks) = ClassifyTasks(e.NewItems);

        switch (e.Action)
        {
            case NotifyCollectionChangedAction.Move:
                break;

            case NotifyCollectionChangedAction.Reset:
                RunningTasksCount = 0;
                CompletedTasksCount = 0;
                FaultedTasksCount = 0;
                break;

            default:
                RunningTasksCount += newRunningTasks - oldRunningTasks;
                CompletedTasksCount += newCompletedTasks - oldCompletedTasks;
                FaultedTasksCount += newFaultedTasks - oldFaultedTasks;
                break;
        }
    }
}
