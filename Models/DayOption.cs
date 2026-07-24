using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace WeeklyWorkReminder.Models;

public partial class DayOption : ObservableObject
{
    public DayOfWeek Day { get; }

    public string Label { get; }

    [ObservableProperty]
    private bool isSelected;

    public DayOption(DayOfWeek day, string label)
    {
        Day = day;
        Label = label;
    }
}
