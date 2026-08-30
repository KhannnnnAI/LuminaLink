using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Styling;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FluentIcons.Common;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public class ParsedLogItem
    {
        public string RawText { get; set; } = string.Empty;
        public string Timestamp { get; set; } = string.Empty;
        public string Status { get; set; } = "INFO";
        public bool IsSuccess => Status == "OK";
        public bool IsFail => Status == "FAIL";
        public bool IsInfo => !IsSuccess && !IsFail;

        public string Interface { get; set; } = string.Empty;
        public string ActionText { get; set; } = string.Empty;
        public string Note { get; set; } = string.Empty;
        public string ErrorMsg { get; set; } = string.Empty;

        public bool HasInterface => !string.IsNullOrWhiteSpace(Interface);
        public bool HasNote => !string.IsNullOrWhiteSpace(Note);
        public bool HasError => !string.IsNullOrWhiteSpace(ErrorMsg);

        // Visual helpers
        public IBrush StatusColor => IsSuccess 
            ? Brush.Parse("#00FF9D") 
            : (IsFail ? Brush.Parse("#FF4B4B") : Brush.Parse("#00D2FF"));

        public IBrush StatusBg => IsSuccess 
            ? Brush.Parse("#1500FF9D") 
            : (IsFail ? Brush.Parse("#1AFF4B4B") : Brush.Parse("#1A00D2FF"));

        public IBrush StatusBorder => IsSuccess 
            ? Brush.Parse("#4D00FF9D") 
            : (IsFail ? Brush.Parse("#4DFF4B4B") : Brush.Parse("#4D00D2FF"));

        public Symbol StatusIcon => IsSuccess 
            ? Symbol.CheckmarkCircle 
            : (IsFail ? Symbol.DismissCircle : Symbol.Info);
    }

    public partial class HistorySettingsViewModel : ViewModelBase
    {
        private readonly LoggerService _loggerService = new();
        private readonly List<ParsedLogItem> _allParsedLogs = new();

        [ObservableProperty]
        private ObservableCollection<ParsedLogItem> _filteredLogEntries = new();

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _selectedFilter = "ALL"; // ALL, OK, FAIL

        [ObservableProperty]
        private string _selectedLanguage = "vi";

        [ObservableProperty]
        private string _selectedTheme = "Dark";

        [ObservableProperty]
        private string _logPath = string.Empty;

        [ObservableProperty]
        private string _statusNotification = string.Empty;

        [ObservableProperty]
        private bool _isNotificationVisible;

        [ObservableProperty]
        private int _totalLogsCount;

        [ObservableProperty]
        private int _successCount;

        [ObservableProperty]
        private int _failCount;

        [ObservableProperty]
        private int _logLimit = 100;

        public LocalizationService Local => LocalizationService.Instance;

        public bool HasLogs => FilteredLogEntries.Count > 0;
        public bool IsFilterAll => SelectedFilter == "ALL";
        public bool IsFilterOk => SelectedFilter == "OK";
        public bool IsFilterFail => SelectedFilter == "FAIL";

        // Properties for Language Tile binding
        public bool IsLanguageVi => SelectedLanguage == "vi";
        public bool IsLanguageEn => SelectedLanguage == "en";

        // Properties for Theme Tile binding
        public bool IsThemeDark => SelectedTheme == "Dark";
        public bool IsThemeLight => SelectedTheme == "Light";
        public bool IsThemeSystem => SelectedTheme == "System";

        public HistorySettingsViewModel()
        {
            SelectedLanguage = LocalizationService.Instance.CurrentLang;

            if (Application.Current != null)
            {
                var currentTheme = Application.Current.RequestedThemeVariant;
                if (currentTheme == ThemeVariant.Dark) SelectedTheme = "Dark";
                else if (currentTheme == ThemeVariant.Light) SelectedTheme = "Light";
                else SelectedTheme = "System";
            }

            RefreshLogs();
        }

        [RelayCommand]
        public void RefreshLogs()
        {
            _allParsedLogs.Clear();
            var rawLogs = _loggerService.ReadHistory(LogLimit);

            // Regex: [2026-06-22 10:13:12] [OK] Interface=Wi-Fi | STATIC -> DHCP
            var logPattern = new Regex(@"^\[(\d{4}-\d{2}-\d{2}\s+\d{2}:\d{2}:\d{2})\]\s*(?:\[(OK|FAIL)\])?\s*(.*)$", RegexOptions.Compiled);

            foreach (var line in rawLogs)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var item = new ParsedLogItem { RawText = line };
                var match = logPattern.Match(line);

                if (match.Success)
                {
                    item.Timestamp = match.Groups[1].Value;
                    item.Status = !string.IsNullOrEmpty(match.Groups[2].Value) ? match.Groups[2].Value : "INFO";

                    string remaining = match.Groups[3].Value.Trim();
                    var parts = remaining.Split('|', StringSplitOptions.TrimEntries);

                    foreach (var part in parts)
                    {
                        if (part.StartsWith("Interface=", StringComparison.OrdinalIgnoreCase))
                        {
                            item.Interface = part.Substring("Interface=".Length).Trim();
                        }
                        else if (part.StartsWith("Note=", StringComparison.OrdinalIgnoreCase))
                        {
                            item.Note = part.Substring("Note=".Length).Trim();
                        }
                        else if (part.StartsWith("Error=", StringComparison.OrdinalIgnoreCase))
                        {
                            item.ErrorMsg = part.Substring("Error=".Length).Trim();
                        }
                        else if (string.IsNullOrEmpty(item.ActionText))
                        {
                            item.ActionText = part;
                        }
                        else
                        {
                            item.ActionText += " | " + part;
                        }
                    }

                    if (string.IsNullOrEmpty(item.ActionText) && !string.IsNullOrEmpty(remaining))
                    {
                        item.ActionText = remaining;
                    }
                }
                else
                {
                    item.Timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    item.ActionText = line;
                    item.Status = "INFO";
                }

                _allParsedLogs.Add(item);
            }

            // Reverse to show latest logs first
            _allParsedLogs.Reverse();

            LogPath = _loggerService.GetLogPath();
            TotalLogsCount = _allParsedLogs.Count;
            SuccessCount = _allParsedLogs.Count(x => x.IsSuccess);
            FailCount = _allParsedLogs.Count(x => x.IsFail);

            ApplyFilter();
        }

        [RelayCommand]
        public void ClearHistoryLogs()
        {
            if (_loggerService.ClearHistory())
            {
                RefreshLogs();
                ShowNotification("Đã xoá sạch lịch sử nhật ký!");
            }
        }

        [RelayCommand]
        public void SetFilter(string filter)
        {
            SelectedFilter = filter;
            OnPropertyChanged(nameof(IsFilterAll));
            OnPropertyChanged(nameof(IsFilterOk));
            OnPropertyChanged(nameof(IsFilterFail));
            ApplyFilter();
        }

        [RelayCommand]
        public void SetLanguage(string lang)
        {
            SelectedLanguage = lang;
        }

        [RelayCommand]
        public void SetTheme(string theme)
        {
            SelectedTheme = theme;
        }

        [RelayCommand]
        public void OpenLogFolder()
        {
            try
            {
                var filePath = LogPath;
                if (File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{filePath}\"") { UseShellExecute = true });
                }
                else
                {
                    var dir = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    {
                        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{dir}\"") { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Lỗi mở thư mục: {ex.Message}");
            }
        }

        [RelayCommand]
        public void OpenLogFile()
        {
            try
            {
                var filePath = LogPath;
                if (File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                }
                else
                {
                    ShowNotification("Tệp log chưa tồn tại!");
                }
            }
            catch (Exception ex)
            {
                ShowNotification($"Lỗi mở tệp: {ex.Message}");
            }
        }

        [RelayCommand]
        public async Task CopyLogPath()
        {
            try
            {
                if (Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                {
                    var clipboard = desktop.MainWindow?.Clipboard;
                    if (clipboard != null)
                    {
                        await clipboard.SetTextAsync(LogPath);
                        ShowNotification(Local["hist_copied"]);
                    }
                }
            }
            catch
            {
                ShowNotification("Không thể sao chép đường dẫn.");
            }
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        partial void OnSelectedLanguageChanged(string value)
        {
            if (value == "vi" || value == "en")
            {
                LocalizationService.Instance.CurrentLang = value;
                OnPropertyChanged(nameof(IsLanguageVi));
                OnPropertyChanged(nameof(IsLanguageEn));
            }
        }

        partial void OnSelectedThemeChanged(string value)
        {
            if (Application.Current == null) return;

            if (value == "Dark")
            {
                Application.Current.RequestedThemeVariant = ThemeVariant.Dark;
            }
            else if (value == "Light")
            {
                Application.Current.RequestedThemeVariant = ThemeVariant.Light;
            }
            else
            {
                Application.Current.RequestedThemeVariant = ThemeVariant.Default;
            }

            OnPropertyChanged(nameof(IsThemeDark));
            OnPropertyChanged(nameof(IsThemeLight));
            OnPropertyChanged(nameof(IsThemeSystem));
        }

        private void ApplyFilter()
        {
            IEnumerable<ParsedLogItem> query = _allParsedLogs;

            // Apply Status Filter
            if (SelectedFilter == "OK")
            {
                query = query.Where(x => x.IsSuccess);
            }
            else if (SelectedFilter == "FAIL")
            {
                query = query.Where(x => x.IsFail);
            }

            // Apply Search Text
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var queryText = SearchText.Trim();
                query = query.Where(x => 
                    x.ActionText.Contains(queryText, StringComparison.OrdinalIgnoreCase) ||
                    x.Interface.Contains(queryText, StringComparison.OrdinalIgnoreCase) ||
                    x.Timestamp.Contains(queryText, StringComparison.OrdinalIgnoreCase) ||
                    x.Note.Contains(queryText, StringComparison.OrdinalIgnoreCase) ||
                    x.ErrorMsg.Contains(queryText, StringComparison.OrdinalIgnoreCase) ||
                    x.RawText.Contains(queryText, StringComparison.OrdinalIgnoreCase)
                );
            }

            FilteredLogEntries = new ObservableCollection<ParsedLogItem>(query);
            OnPropertyChanged(nameof(HasLogs));
        }

        private async void ShowNotification(string msg)
        {
            StatusNotification = msg;
            IsNotificationVisible = true;
            await Task.Delay(3000);
            IsNotificationVisible = false;
        }
    }
}
