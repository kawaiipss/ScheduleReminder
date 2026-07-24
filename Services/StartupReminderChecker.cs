using System;
using System.Collections.Generic;
using System.Linq;
using WeeklyWorkReminder.Models;

namespace WeeklyWorkReminder.Services;

public static class StartupReminderChecker
{
    public static List<ReminderTask> GetTodaysTasks(IEnumerable<ReminderTask> tasks)
    {
        var today = DateTime.Now.DayOfWeek;
        return tasks.Where(t => t.Days.Contains(today)).ToList();
    }
}
