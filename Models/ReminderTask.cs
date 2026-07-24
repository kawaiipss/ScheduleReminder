using System;
using System.Collections.Generic;
using System.Linq;

namespace WeeklyWorkReminder.Models;

public class ReminderTask
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public List<DayOfWeek> Days { get; set; } = new();

    public TimeOnly Time { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool IsRecurring { get; set; } = true;

    public DateOnly? LastFiredDate { get; set; }

    public string DaysSummary
    {
        get
        {
            if (Days.Count == 7) return "매일";

            var order = new[]
            {
                DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
                DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday
            };
            var labels = new Dictionary<DayOfWeek, string>
            {
                [DayOfWeek.Monday] = "월", [DayOfWeek.Tuesday] = "화", [DayOfWeek.Wednesday] = "수",
                [DayOfWeek.Thursday] = "목", [DayOfWeek.Friday] = "금", [DayOfWeek.Saturday] = "토",
                [DayOfWeek.Sunday] = "일",
            };
            return string.Join(", ", order.Where(Days.Contains).Select(d => labels[d]));
        }
    }

    public string TimeSummary => Time.ToString("HH:mm");

    public string BuildPopupMessage()
    {
        var hour = Time.Hour;
        var minute = Time.Minute;
        var timePart = minute == 0 ? $"{hour}시" : $"{hour}시 {minute}분";
        return $"{timePart}에 {Message} 예정입니다.";
    }
}
