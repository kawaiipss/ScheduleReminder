using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WeeklyWorkReminder.Models;
using WeeklyWorkReminder.Services;

namespace WeeklyWorkReminder.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ReminderStorageService _storage;

    public ObservableCollection<ReminderTask> Tasks { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSelection))]
    [NotifyCanExecuteChangedFor(nameof(EditCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCommand))]
    private ReminderTask? selectedTask;

    public bool HasSelection => SelectedTask is not null;

    public MainViewModel(ReminderStorageService storage)
    {
        _storage = storage;
        foreach (var task in _storage.Load())
        {
            Tasks.Add(task);
        }
    }

    [RelayCommand]
    private void Add()
    {
        var editor = new Views.TaskEditWindow(null);
        if (editor.ShowDialog() == true && editor.Result is { } newTask)
        {
            Tasks.Add(newTask);
            SaveAll();
        }
    }

    private bool CanEditOrDelete() => HasSelection;

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void Edit()
    {
        if (SelectedTask is null) return;

        var editor = new Views.TaskEditWindow(SelectedTask);
        if (editor.ShowDialog() == true && editor.Result is { } updated)
        {
            var index = Tasks.IndexOf(SelectedTask);
            Tasks[index] = updated;
            SaveAll();
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void Delete()
    {
        if (SelectedTask is null) return;

        Tasks.Remove(SelectedTask);
        SelectedTask = null;
        SaveAll();
    }

    public void MarkFired(ReminderTask task)
    {
        task.LastFiredDate = DateOnly.FromDateTime(DateTime.Now);
        SaveAll();
    }

    private void SaveAll() => _storage.Save(Tasks);
}
