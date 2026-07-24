using System.ComponentModel;
using System.Windows;
using WeeklyWorkReminder.Services;
using WeeklyWorkReminder.ViewModels;

namespace WeeklyWorkReminder;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        WindowChromeHelper.UseSquareCorners(this);
        DataContext = viewModel;
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!App.IsExiting)
        {
            e.Cancel = true;
            Hide();
            return;
        }

        base.OnClosing(e);
    }
}
