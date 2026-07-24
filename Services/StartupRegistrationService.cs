using System;
using Microsoft.Win32;

namespace WeeklyWorkReminder.Services;

public static class StartupRegistrationService
{
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "WeeklyWorkReminder";

    public static void EnsureRegistered()
    {
        var processPath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(processPath))
        {
            return;
        }

        var fileName = System.IO.Path.GetFileName(processPath);
        if (string.Equals(fileName, "dotnet.exe", StringComparison.OrdinalIgnoreCase))
        {
            // dotnet run 등 개발 중 실행 시에는 자동 시작을 등록하지 않는다.
            return;
        }

        using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true)
                         ?? Registry.CurrentUser.CreateSubKey(RunKeyPath);

        var desiredValue = $"\"{processPath}\"";
        var currentValue = key.GetValue(ValueName) as string;
        if (!string.Equals(currentValue, desiredValue, StringComparison.OrdinalIgnoreCase))
        {
            key.SetValue(ValueName, desiredValue);
        }
    }
}
