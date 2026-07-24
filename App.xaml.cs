using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Hardcodet.Wpf.TaskbarNotification;
using WeeklyWorkReminder.Services;
using WeeklyWorkReminder.ViewModels;
using WeeklyWorkReminder.Views;

namespace WeeklyWorkReminder;

public partial class App : Application
{
    public static bool IsExiting { get; private set; }

    private TaskbarIcon? _taskbarIcon;
    private MainViewModel? _mainViewModel;
    private MainWindow? _mainWindow;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        StartupRegistrationService.EnsureRegistered();

        var storage = new ReminderStorageService();
        _mainViewModel = new MainViewModel(storage);
        _mainWindow = new MainWindow(_mainViewModel);

        ShowTodaysReminders();
        SetupTaskbarIcon();
    }

    private void ShowTodaysReminders()
    {
        if (_mainViewModel is null) return;

        var todaysTasks = StartupReminderChecker.GetTodaysTasks(_mainViewModel.Tasks);
        var stackIndex = 0;
        foreach (var task in todaysTasks)
        {
            if (!task.IsRecurring && task.LastFiredDate is not null)
            {
                continue; // one-time reminder already shown on a previous startup
            }

            new ReminderPopupWindow(task, stackIndex).Show();
            stackIndex++;

            if (!task.IsRecurring)
            {
                _mainViewModel.MarkFired(task);
            }
        }
    }

    private void SetupTaskbarIcon()
    {
        _taskbarIcon = new TaskbarIcon
        {
            IconSource = new BitmapImage(new Uri("pack://application:,,,/Assets/tray.ico")),
            ToolTipText = "주간 업무 알리미",
        };
        _taskbarIcon.TrayMouseDoubleClick += (_, _) => ShowMainWindow();

        var openItem = new MenuItem { Header = "열기" };
        openItem.Click += (_, _) => ShowMainWindow();

        var exitItem = new MenuItem { Header = "종료" };
        exitItem.Click += (_, _) => ExitApplication();

        _taskbarIcon.ContextMenu = new ContextMenu
        {
            Items = { openItem, exitItem },
        };
    }

    private void ShowMainWindow()
    {
        if (_mainWindow is null) return;

        _mainWindow.Show();
        if (_mainWindow.WindowState == WindowState.Minimized)
        {
            _mainWindow.WindowState = WindowState.Normal;
        }
        _mainWindow.Activate();
    }

    private void ExitApplication()
    {
        IsExiting = true;
        _taskbarIcon?.Dispose();
        _mainWindow?.Close();
        Shutdown();
    }
}
