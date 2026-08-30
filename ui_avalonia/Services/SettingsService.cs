using System;
using System.IO;
using System.Text.Json;
using System.Diagnostics;

namespace ui_avalonia.Services
{
    public class AppSettings
    {
        public string LastSelectedCardName { get; set; } = string.Empty;
    }

    public class SettingsService
    {
        private static readonly Lazy<SettingsService> _instance = new(() => new SettingsService());
        public static SettingsService Instance => _instance.Value;

        private AppSettings _settings = new();
        private readonly string _filePath;

        private SettingsService()
        {
            _filePath = GetSettingsFilePath();
            Load();
        }

        public string LastSelectedCardName
        {
            get => _settings.LastSelectedCardName;
            set
            {
                if (_settings.LastSelectedCardName != value)
                {
                    _settings.LastSelectedCardName = value ?? string.Empty;
                    Save();
                }
            }
        }

        private string GetSettingsFilePath()
        {
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(currentDir))
            {
                string configDir = Path.Combine(currentDir, "config");
                if (Directory.Exists(configDir))
                {
                    return Path.Combine(configDir, "settings.json");
                }
                currentDir = Path.GetDirectoryName(currentDir) ?? string.Empty;
            }

            // Mặc định tạo thư mục config cục bộ
            string fallbackConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");
            if (!Directory.Exists(fallbackConfig))
            {
                Directory.CreateDirectory(fallbackConfig);
            }
            return Path.Combine(fallbackConfig, "settings.json");
        }

        public void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        _settings = JsonSerializer.Deserialize<AppSettings>(json, options) ?? new AppSettings();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading settings: {ex.Message}");
            }
        }

        public void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(_filePath) ?? string.Empty;
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_settings, options);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving settings: {ex.Message}");
            }
        }
    }
}
