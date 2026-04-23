using System;
using System.IO;
using System.Text.Json;
using TaskerApp.Models;

namespace TaskerApp.Services
{
    public class SettingsService
    {
        private readonly string _settingsDirectory;
        private readonly string _settingsFile;

        public SettingsService()
        {
            _settingsDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TaskerApp");
            _settingsFile = Path.Combine(_settingsDirectory, "settings.json");

            if (!Directory.Exists(_settingsDirectory))
                Directory.CreateDirectory(_settingsDirectory);
        }

        public AppSettings Load()
        {
            if (!File.Exists(_settingsFile))
                return new AppSettings(); // defaults

            try
            {
                var json = File.ReadAllText(_settingsFile);
                var settings = JsonSerializer.Deserialize<AppSettings>(json);
                return settings ?? new AppSettings();
            }
            catch
            {
                return new AppSettings();
            }
        }

        public void Save(AppSettings settings)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            var json = JsonSerializer.Serialize(settings, options);
            File.WriteAllText(_settingsFile, json);
        }
    }
}
