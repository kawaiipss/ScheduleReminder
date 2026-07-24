using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using WeeklyWorkReminder.Models;

namespace WeeklyWorkReminder.ViewModels;

public partial class TaskEditViewModel : ObservableObject
{
    public ObservableCollection<DayOption> DayOptions { get; } = new()
    {
        new DayOption(DayOfWeek.Monday, "월"),
        new DayOption(DayOfWeek.Tuesday, "화"),
        new DayOption(DayOfWeek.Wednesday, "수"),
        new DayOption(DayOfWeek.Thursday, "목"),
        new DayOption(DayOfWeek.Friday, "금"),
        new DayOption(DayOfWeek.Saturday, "토"),
        new DayOption(DayOfWeek.Sunday, "일"),
    };

    public IReadOnlyList<int> Hours { get; } = Enumerable.Range(0, 24).ToList();

    public IReadOnlyList<int> Minutes { get; } = Enumerable.Range(0, 60).ToList();

    [ObservableProperty]
    private int selectedHour = DateTime.Now.Hour;

    [ObservableProperty]
    private int selectedMinute = 0;

    [ObservableProperty]
    private string message = string.Empty;

    [ObservableProperty]
    private bool isRecurring = true;

    public bool IsEditMode { get; }

    private readonly Guid _existingId;

    public TaskEditViewModel(ReminderTask? existing)
    {
        IsEditMode = existing is not null;
        _existingId = existing?.Id ?? Guid.NewGuid();

        if (existing is null)
        {
            return;
        }

        SelectedHour = existing.Time.Hour;
        SelectedMinute = existing.Time.Minute;
        Message = existing.Message;
        IsRecurring = existing.IsRecurring;

        foreach (var option in DayOptions)
        {
            option.IsSelected = existing.Days.Contains(option.Day);
        }
    }

    public string? Validate()
    {
        if (!DayOptions.Any(d => d.IsSelected))
        {
            return "요일을 하나 이상 선택해 주세요.";
        }

        if (string.IsNullOrWhiteSpace(Message))
        {
            return "업무 내용을 입력해 주세요.";
        }

        return null;
    }

    public ReminderTask BuildTask()
    {
        return new ReminderTask
        {
            Id = _existingId,
            Days = DayOptions.Where(d => d.IsSelected).Select(d => d.Day).ToList(),
            Time = new TimeOnly(SelectedHour, SelectedMinute),
            Message = Message.Trim(),
            IsRecurring = IsRecurring,
        };
    }
}
