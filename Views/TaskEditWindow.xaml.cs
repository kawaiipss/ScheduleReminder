using System.Windows;
using WeeklyWorkReminder.Models;
using WeeklyWorkReminder.Services;
using WeeklyWorkReminder.ViewModels;

namespace WeeklyWorkReminder.Views;

public partial class TaskEditWindow : Window
{
    private readonly TaskEditViewModel _viewModel;

    public ReminderTask? Result { get; private set; }

    public TaskEditWindow(ReminderTask? existing)
    {
        InitializeComponent();
        WindowChromeHelper.UseSquareCorners(this);
        _viewModel = new TaskEditViewModel(existing);
        DataContext = _viewModel;
        Title = existing is null ? "업무 추가" : "업무 편집";
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var error = _viewModel.Validate();
        if (error is not null)
        {
            MessageBox.Show(this, error, "입력 확인", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Result = _viewModel.BuildTask();
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}
