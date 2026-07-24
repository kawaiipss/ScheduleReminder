using System.Windows;
using WeeklyWorkReminder.Models;

namespace WeeklyWorkReminder.Views;

public partial class ReminderPopupWindow : Window
{
    public ReminderPopupWindow(ReminderTask task, int stackIndex = 0)
    {
        InitializeComponent();
        MessageText.Text = task.BuildPopupMessage();

        var workArea = SystemParameters.WorkArea;
        Loaded += (_, _) =>
        {
            Left = workArea.Right - Width;
            Top = workArea.Bottom - ActualHeight - stackIndex * ActualHeight;
        };
    }

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
