using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WeeklyWorkReminder.Models;

namespace WeeklyWorkReminder.Services;

public class ReminderStorageService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public ReminderStorageService()
    {
        var appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "WeeklyWorkReminder");
        Directory.CreateDirectory(appDataDir);
        _filePath = Path.Combine(appDataDir, "tasks.json");

        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() },
        };
    }

    public List<ReminderTask> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<ReminderTask>();
        }

        try
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<ReminderTask>>(json, _jsonOptions) ?? new List<ReminderTask>();
        }
        catch (JsonException)
        {
            return new List<ReminderTask>();
        }
    }

    public void Save(IEnumerable<ReminderTask> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }
}
