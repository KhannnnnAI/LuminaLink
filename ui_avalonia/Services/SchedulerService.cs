using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Threading;
using ui_avalonia.Models;

namespace ui_avalonia.Services
{
    public class SchedulerService : IDisposable
    {
        public static SchedulerService Instance { get; } = new SchedulerService();

        private readonly DispatcherTimer _tickTimer;
        private readonly DispatcherTimer _monitorTimer;
        private readonly object _lock = new();
        private readonly ObservableCollection<SchedulerJob> _jobs = new();
        private readonly ObservableCollection<SchedulerLogEntry> _logs = new();
        private readonly ObservableCollection<RunHistoryItem> _runHistory = new();
        private bool _isRunning;
        private bool _isMonitoring;

        private readonly NetworkService _networkService = new();
        private readonly ProfileService _profileService = new();
        private readonly NetworkMonitorService _networkMonitor = new NetworkMonitorService();

        private string _lastSsid = string.Empty;
        private string _lastGatewayMac = string.Empty;
        private int _consecutiveInternetFails = 0;
        private bool _disconnectAlreadyTriggered = false;

        public ObservableCollection<SchedulerJob> Jobs => _jobs;
        public ObservableCollection<SchedulerLogEntry> Logs => _logs;
        public ObservableCollection<RunHistoryItem> RunHistory => _runHistory;

        public event Action? JobsChanged;
        public event Action<SchedulerLogEntry>? LogAdded;
        public event Action<SchedulerJob>? JobRan;

        public bool IsRunning => _isRunning;

        public SchedulerService()
        {
            _tickTimer = new DispatcherTimer(TimeSpan.FromSeconds(10), DispatcherPriority.Background, OnTick);
            _monitorTimer = new DispatcherTimer(TimeSpan.FromSeconds(30), DispatcherPriority.Background, OnMonitorTick);

            LoadJobsFromFile();
            LoadLastNetworkState();
        }

        private void LoadLastNetworkState()
        {
            try
            {
                _lastSsid = NetworkMonitorService.GetCurrentSsid();
                _lastGatewayMac = NetworkMonitorService.GetGatewayMac();
            }
            catch { }
        }

        public void Start()
        {
            lock (_lock)
            {
                if (_isRunning) return;
                _isRunning = true;
                _tickTimer.Start();
                _monitorTimer.Start();
                _isMonitoring = true;
                AddLog("Scheduler started", "#00FF87", "✅");
            }
        }

        public void Stop()
        {
            lock (_lock)
            {
                if (!_isRunning) return;
                _isRunning = false;
                _tickTimer.Stop();
                _monitorTimer.Stop();
                _isMonitoring = false;
                AddLog("Scheduler stopped", "#FFCC00", "⏸️");
            }
        }

        public void ClearJobs()
        {
            lock (_lock)
            {
                _jobs.Clear();
                SaveJobsToFile();
                AddLog("All jobs cleared", "#FFCC00", "🗑️");
                JobsChanged?.Invoke();
            }
        }

        public SchedulerJob AddDailyJob(string name, string profileName, TimeSpan timeOfDay, bool[] daysOfWeek, string interfaceName = "")
        {
            lock (_lock)
            {
                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.Daily,
                    ProfileName = profileName,
                    TimeOfDay = timeOfDay,
                    DaysOfWeek = daysOfWeek,
                    InterfaceName = interfaceName,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created daily job: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public SchedulerJob AddIntervalJob(string name, string profileName, int intervalMinutes, string interfaceName = "")
        {
            lock (_lock)
            {
                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.Interval,
                    ProfileName = profileName,
                    IntervalMinutes = intervalMinutes,
                    InterfaceName = interfaceName,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created interval job: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public SchedulerJob AddRotationJob(string name, List<string> profileNames, int intervalMinutes)
        {
            lock (_lock)
            {
                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.Interval,
                    ProfileList = profileNames,
                    IntervalMinutes = intervalMinutes,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created rotation job: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public SchedulerJob AddDisconnectJob(string name, string profileName, int threshold = 3)
        {
            lock (_lock)
            {
                var existing = _jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnDisconnect);
                if (existing != null)
                {
                    existing.Name = name;
                    existing.ProfileName = profileName;
                    existing.DisconnectThreshold = threshold;
                    existing.IsEnabled = true;
                    UpdateJobDisplay(existing);
                    SaveJobsToFile();
                    AddLog($"Updated disconnect trigger: {name}", "#00D2FF", "🔄");
                    JobsChanged?.Invoke();
                    return existing;
                }

                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.OnDisconnect,
                    ProfileName = profileName,
                    DisconnectThreshold = threshold,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created disconnect trigger: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public SchedulerJob AddNetworkChangeJob(string name, string profileName, string gatewayMac)
        {
            lock (_lock)
            {
                var existing = _jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnNetworkChange);
                if (existing != null)
                {
                    existing.Name = name;
                    existing.ProfileName = profileName;
                    existing.WatchGatewayMac = gatewayMac;
                    existing.IsEnabled = true;
                    UpdateJobDisplay(existing);
                    SaveJobsToFile();
                    AddLog($"Updated network change trigger: {name}", "#00D2FF", "🔄");
                    JobsChanged?.Invoke();
                    return existing;
                }

                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.OnNetworkChange,
                    ProfileName = profileName,
                    WatchGatewayMac = gatewayMac,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created network change trigger: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public SchedulerJob AddWifiChangeJob(string name, string profileName, string ssid)
        {
            lock (_lock)
            {
                var existing = _jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnWifiChange);
                if (existing != null)
                {
                    existing.Name = name;
                    existing.ProfileName = profileName;
                    existing.WatchSsid = ssid;
                    existing.IsEnabled = true;
                    UpdateJobDisplay(existing);
                    SaveJobsToFile();
                    AddLog($"Updated WiFi change trigger: {name}", "#00D2FF", "🔄");
                    JobsChanged?.Invoke();
                    return existing;
                }

                var job = new SchedulerJob
                {
                    Name = name,
                    TriggerType = SchedulerTriggerType.OnWifiChange,
                    ProfileName = profileName,
                    WatchSsid = ssid,
                    ActionType = "ApplyProfile"
                };
                _jobs.Add(job);
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Created WiFi change trigger: {name}", "#00D2FF", "➕");
                return job;
            }
        }

        public bool RemoveJob(string id)
        {
            lock (_lock)
            {
                var job = _jobs.FirstOrDefault(j => j.Id == id);
                if (job != null)
                {
                    _jobs.Remove(job);
                    SaveJobsToFile();
                    AddLog($"Removed job: {job.Name}", "#FFCC00", "🗑️");
                    JobsChanged?.Invoke();
                    return true;
                }
                return false;
            }
        }

        public void ToggleJob(SchedulerJob job)
        {
            lock (_lock)
            {
                job.IsEnabled = !job.IsEnabled;
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
                AddLog($"Job {(job.IsEnabled ? "enabled" : "disabled")}: {job.Name}", job.IsEnabled ? "#00FF87" : "#FFCC00", job.IsEnabled ? "▶️" : "⏸️");
            }
        }

        public void UpdateJob(SchedulerJob job)
        {
            lock (_lock)
            {
                UpdateJobDisplay(job);
                SaveJobsToFile();
                JobsChanged?.Invoke();
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            lock (_lock)
            {
                if (!_isRunning) return;

                var now = DateTime.Now;
                var dueJobs = new List<SchedulerJob>();

                foreach (var job in _jobs.Where(j => j.IsEnabled))
                {
                    bool isDue = false;

                    if (job.TriggerType == SchedulerTriggerType.Daily)
                    {
                        var targetTime = now.Date.Add(job.TimeOfDay);
                        if (now >= targetTime && job.LastRun < now.Date)
                        {
                            int dayIndex = (int)now.DayOfWeek;
                            if (job.DaysOfWeek[dayIndex])
                            {
                                isDue = true;
                            }
                        }
                    }
                    else if (job.TriggerType == SchedulerTriggerType.Interval)
                    {
                        if (job.LastRun == DateTime.MinValue)
                        {
                            isDue = true;
                        }
                        else if (now >= job.LastRun.AddMinutes(job.IntervalMinutes))
                        {
                            isDue = true;
                        }
                    }

                    if (isDue)
                    {
                        dueJobs.Add(job);
                    }
                }

                foreach (var job in dueJobs)
                {
                    ExecuteJob(job, now);
                }

                RecomputeAllNextRuns();
            }
        }

        private void OnMonitorTick(object? sender, EventArgs e)
        {
            if (!_isRunning || !_isMonitoring) return;

            _ = Task.Run(async () =>
            {
                bool internetOk = await CheckInternetAsync();
                string currentSsid = NetworkMonitorService.GetCurrentSsid();
                string currentGatewayMac = NetworkMonitorService.GetGatewayMac();

                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    ProcessSmartTriggers(internetOk, currentSsid, currentGatewayMac);
                });
            });
        }

        private async Task<bool> CheckInternetAsync()
        {
            try
            {
                using var ping = new System.Net.NetworkInformation.Ping();
                var reply = await ping.SendPingAsync("8.8.8.8", 1500);
                return reply.Status == System.Net.NetworkInformation.IPStatus.Success;
            }
            catch
            {
                return false;
            }
        }

        private void ProcessSmartTriggers(bool internetOk, string currentSsid, string currentGatewayMac)
        {
            if (!internetOk)
            {
                _consecutiveInternetFails++;
                if (_consecutiveInternetFails >= 3 && !_disconnectAlreadyTriggered)
                {
                    TriggerDisconnectJobs();
                    _disconnectAlreadyTriggered = true;
                }
            }
            else
            {
                _consecutiveInternetFails = 0;
                _disconnectAlreadyTriggered = false;
            }

            if (!string.IsNullOrEmpty(currentSsid) && currentSsid != _lastSsid)
            {
                TriggerWifiChangeJobs(currentSsid);
                _lastSsid = currentSsid;
            }

            if (!string.IsNullOrEmpty(currentGatewayMac) && currentGatewayMac != _lastGatewayMac)
            {
                TriggerNetworkChangeJobs(currentGatewayMac);
                _lastGatewayMac = currentGatewayMac;
            }
        }

        private void TriggerDisconnectJobs()
        {
            var disconnectJobs = _jobs.Where(j => j.IsEnabled && j.TriggerType == SchedulerTriggerType.OnDisconnect).ToList();
            foreach (var job in disconnectJobs)
            {
                ExecuteJob(job, DateTime.Now);
            }
        }

        private void TriggerWifiChangeJobs(string newSsid)
        {
            var wifiJobs = _jobs.Where(j => j.IsEnabled && j.TriggerType == SchedulerTriggerType.OnWifiChange && j.WatchSsid.Equals(newSsid, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var job in wifiJobs)
            {
                ExecuteJob(job, DateTime.Now);
            }
        }

        private void TriggerNetworkChangeJobs(string newGatewayMac)
        {
            var netJobs = _jobs.Where(j => j.IsEnabled && j.TriggerType == SchedulerTriggerType.OnNetworkChange && j.WatchGatewayMac.Equals(newGatewayMac, StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var job in netJobs)
            {
                ExecuteJob(job, DateTime.Now);
            }
        }

        private void ExecuteJob(SchedulerJob job, DateTime runTime)
        {
            bool success = false;
            string errorMsg = string.Empty;
            string profileApplied = string.Empty;

            try
            {
                if (job.TriggerType == SchedulerTriggerType.Interval && job.ProfileList.Count > 0)
                {
                    var profileName = job.ProfileList[job.RotationIndex % job.ProfileList.Count];
                    job.RotationIndex++;
                    var profile = _profileService.LoadProfiles().FirstOrDefault(p => p.ProfileName == profileName);
                    if (profile != null)
                    {
                        (success, errorMsg) = _networkService.ChangeIp(profile.Interface, profile.Ip, profile.Subnet, profile.Gateway);
                        if (success && profile.AutoFlushDns)
                        {
                            _networkService.FlushDns();
                        }
                        profileApplied = profile.ProfileName;
                    }
                    else
                    {
                        errorMsg = $"Profile '{profileName}' not found";
                    }
                }
                else
                {
                    var profile = _profileService.LoadProfiles().FirstOrDefault(p => p.ProfileName == job.ProfileName);
                    if (profile == null)
                    {
                        errorMsg = $"Profile '{job.ProfileName}' not found";
                    }
                    else if (job.ActionType == "SetDhcp")
                    {
                        string iface = string.IsNullOrEmpty(job.InterfaceName) ? profile.Interface : job.InterfaceName;
                        (success, errorMsg) = _networkService.SetDhcp(iface);
                        profileApplied = "DHCP";
                    }
                    else
                    {
                        (success, errorMsg) = _networkService.ChangeIp(profile.Interface, profile.Ip, profile.Subnet, profile.Gateway);
                        if (success && profile.AutoFlushDns)
                        {
                            _networkService.FlushDns();
                        }
                        profileApplied = profile.ProfileName;
                    }
                }
            }
            catch (Exception ex)
            {
                success = false;
                errorMsg = ex.Message;
            }

            job.LastRun = runTime;
            var nextRun = ComputeNextRun(job);
            job.NextRun = nextRun;
            job.LastRunText = runTime.ToString("HH:mm:ss dd/MM/yyyy");
            job.NextRunText = nextRun?.ToString("HH:mm:ss dd/MM/yyyy") ?? "—";

            if (success)
            {
                job.StatusText = $"Đã chạy lúc {runTime:HH:mm} — {profileApplied}";
                job.StatusColor = "#00FF87";
                AddLog($"✅ {job.Name}: Applied {profileApplied} at {runTime:HH:mm:ss}", "#00FF87", "✅");
                _runHistory.Add(new RunHistoryItem
                {
                    Timestamp = runTime,
                    TimeStr = runTime.ToString("HH:mm"),
                    ProfileName = profileApplied,
                    StatusColor = "#00FF87",
                    StatusIcon = "✅"
                });
                TrimRunHistory();
            }
            else
            {
                job.StatusText = $"Lỗi: {errorMsg}";
                job.StatusColor = "#FF3B30";
                AddLog($"❌ {job.Name}: {errorMsg} at {runTime:HH:mm:ss}", "#FF3B30", "❌");
                _runHistory.Add(new RunHistoryItem
                {
                    Timestamp = runTime,
                    TimeStr = runTime.ToString("HH:mm"),
                    ProfileName = profileApplied,
                    StatusColor = "#FF3B30",
                    StatusIcon = "❌"
                });
                TrimRunHistory();
            }

            UpdateJobDisplay(job);
            JobRan?.Invoke(job);
            SaveJobsToFile();
        }

        private DateTime? ComputeNextRun(SchedulerJob job)
        {
            var now = DateTime.Now;

            if (job.TriggerType == SchedulerTriggerType.Daily)
            {
                for (int i = 0; i < 7; i++)
                {
                    var checkDay = now.Date.AddDays(i);
                    int dayIndex = (int)checkDay.DayOfWeek;
                    if (job.DaysOfWeek[dayIndex])
                    {
                        var candidate = checkDay.Add(job.TimeOfDay);
                        if (candidate > now)
                            return candidate;
                    }
                }
                return null;
            }
            else if (job.TriggerType == SchedulerTriggerType.Interval)
            {
                if (job.LastRun == DateTime.MinValue)
                    return now;
                var next = job.LastRun.AddMinutes(job.IntervalMinutes);
                return next > now ? next : now;
            }

            return null;
        }

        private void RecomputeAllNextRuns()
        {
            foreach (var job in _jobs.Where(j => j.IsEnabled))
            {
                var nextRun = ComputeNextRun(job);
                job.NextRun = nextRun;
                job.NextRunText = nextRun?.ToString("HH:mm:ss dd/MM/yyyy") ?? "—";
            }
        }

        public void UpdateAllJobDisplays()
        {
            foreach (var job in _jobs)
            {
                UpdateJobDisplay(job);
            }
        }

        private void UpdateJobDisplay(SchedulerJob job)
        {
            var local = LocalizationService.Instance;

            job.TriggerTypeText = job.TriggerType switch
            {
                SchedulerTriggerType.Daily => local["sched_trigger_daily"],
                SchedulerTriggerType.Interval => local["sched_trigger_interval"],
                SchedulerTriggerType.OnDisconnect => local["sched_trigger_disconnect"],
                SchedulerTriggerType.OnNetworkChange => local["sched_trigger_ip_change"],
                SchedulerTriggerType.OnWifiChange => local["sched_trigger_wifi_change"],
                _ => job.TriggerType.ToString()
            };

            if (job.IsDaily)
            {
                string days = local.CurrentLang == "en" ? job.GetDayAbbreviationsEn() : job.GetDayAbbreviations();
                job.ScheduleText = $"{job.TimeOfDay:hh\\:mm} ({days})";
            }
            else if (job.IsInterval)
            {
                if (job.ProfileList.Count > 0)
                {
                    job.ScheduleText = $"{local["sched_rotation_every"]} {job.IntervalMinutes} {local["sched_minutes"]} ({local["sched_rotation_mode"]})";
                }
                else
                {
                    job.ScheduleText = $"{local["sched_every"]} {job.IntervalMinutes} {local["sched_minutes"]}";
                }
            }
            else
            {
                job.ScheduleText = job.TriggerType switch
                {
                    SchedulerTriggerType.OnDisconnect => $"{local["sched_when_internet_down"]} ({job.DisconnectThreshold}x)",
                    SchedulerTriggerType.OnNetworkChange => $"{local["sched_when_gateway_change"]}: {job.WatchGatewayMac}",
                    SchedulerTriggerType.OnWifiChange => $"{local["sched_when_wifi_change"]}: {job.WatchSsid}",
                    _ => local["sched_event_based"]
                };
            }

            job.ActionText = job.ActionType == "SetDhcp"
                ? $"{local["sched_action_dhcp"]}: {job.InterfaceName}"
                : $"{local["sched_action_apply"]}: {job.ProfileName}";

            if (job.LastRun == DateTime.MinValue)
            {
                job.LastRunText = local["sched_never_run"];
            }
            else if (string.IsNullOrEmpty(job.LastRunText))
            {
                job.LastRunText = job.LastRun.ToString("HH:mm:ss dd/MM/yyyy");
            }

            if (!job.IsEnabled)
            {
                job.StatusText = local["sched_disabled"];
                job.StatusColor = "#64748b";
            }
            else if (job.LastRun != DateTime.MinValue && string.IsNullOrEmpty(job.StatusText))
            {
                job.StatusText = local["sched_waiting"];
                job.StatusColor = "#64748b";
            }
        }

        private void AddLog(string message, string color, string icon)
        {
            var entry = new SchedulerLogEntry
            {
                TimeStr = DateTime.Now.ToString("HH:mm:ss"),
                Message = message,
                Color = color,
                Icon = icon
            };
            _logs.Add(entry);
            LogAdded?.Invoke(entry);
            TrimLogs();
        }

        private void TrimLogs()
        {
            while (_logs.Count > 200)
            {
                _logs.RemoveAt(0);
            }
        }

        private void TrimRunHistory()
        {
            while (_runHistory.Count > 50)
            {
                _runHistory.RemoveAt(0);
            }
        }

        private string GetJobsFilePath()
        {
            string currentDir = AppDomain.CurrentDomain.BaseDirectory;
            while (!string.IsNullOrEmpty(currentDir))
            {
                string configDir = Path.Combine(currentDir, "config");
                if (Directory.Exists(configDir))
                {
                    return Path.Combine(configDir, "scheduler_jobs.json");
                }
                currentDir = Path.GetDirectoryName(currentDir) ?? string.Empty;
            }

            string fallbackConfig = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config");
            if (!Directory.Exists(fallbackConfig))
            {
                Directory.CreateDirectory(fallbackConfig);
            }
            return Path.Combine(fallbackConfig, "scheduler_jobs.json");
        }

        public void SaveJobsToFile()
        {
            try
            {
                string filePath = GetJobsFilePath();
                string dir = Path.GetDirectoryName(filePath) ?? string.Empty;
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                var jobsToSave = _jobs.Select(j => new
                {
                    j.Id,
                    j.Name,
                    j.TriggerType,
                    j.TimeOfDay,
                    j.DaysOfWeek,
                    j.IntervalMinutes,
                    j.ProfileList,
                    j.ProfileName,
                    j.InterfaceName,
                    j.ActionType,
                    j.WatchSsid,
                    j.WatchGatewayMac,
                    j.DisconnectThreshold,
                    j.IsEnabled
                }).ToList();

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(jobsToSave, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving scheduler jobs: {ex.Message}");
            }
        }

        private void LoadJobsFromFile()
        {
            try
            {
                string filePath = GetJobsFilePath();
                if (!File.Exists(filePath)) return;

                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json)) return;

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var loaded = JsonSerializer.Deserialize<List<JsonElement>>(json, options);
                if (loaded == null) return;

                foreach (var elem in loaded)
                {
                    try
                    {
                        var job = new SchedulerJob
                        {
                            Id = elem.GetProperty("Id").GetString() ?? Guid.NewGuid().ToString(),
                            Name = elem.GetProperty("Name").GetString() ?? string.Empty,
                            TriggerType = Enum.Parse<SchedulerTriggerType>(elem.GetProperty("TriggerType").GetString() ?? "Daily"),
                            TimeOfDay = TimeSpan.TryParse(elem.GetProperty("TimeOfDay").GetString(), out var td) ? td : new TimeSpan(8, 0, 0),
                            DaysOfWeek = elem.TryGetProperty("DaysOfWeek", out var dow) && dow.ValueKind == System.Text.Json.JsonValueKind.Array
                                ? dow.EnumerateArray().Select(x => x.GetBoolean()).Take(7).Concat(new[] { true, true, true, true, true, true, true }).Take(7).ToArray()
                                : new bool[7] { true, true, true, true, true, true, true },
                            IntervalMinutes = elem.GetProperty("IntervalMinutes").GetInt32(),
                            ProfileName = elem.GetProperty("ProfileName").GetString() ?? string.Empty,
                            InterfaceName = elem.GetProperty("InterfaceName").GetString() ?? string.Empty,
                            ActionType = elem.GetProperty("ActionType").GetString() ?? "ApplyProfile",
                            WatchSsid = elem.GetProperty("WatchSsid").GetString() ?? string.Empty,
                            WatchGatewayMac = elem.GetProperty("WatchGatewayMac").GetString() ?? string.Empty,
                            DisconnectThreshold = elem.GetProperty("DisconnectThreshold").GetInt32(),
                            IsEnabled = elem.GetProperty("IsEnabled").GetBoolean()
                        };

                        if (elem.TryGetProperty("ProfileList", out var pl) && pl.ValueKind == System.Text.Json.JsonValueKind.Array)
                        {
                            job.ProfileList = pl.EnumerateArray().Select(x => x.GetString() ?? string.Empty).Where(s => !string.IsNullOrEmpty(s)).ToList();
                        }

                        _jobs.Add(job);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error loading job: {ex.Message}");
                    }
                }

                UpdateAllJobDisplays();
                AddLog($"Loaded {_jobs.Count} jobs from storage", "#00D2FF", "📂");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading scheduler jobs: {ex.Message}");
            }
        }

        public void Dispose()
        {
            Stop();
            _tickTimer?.Stop();
            _monitorTimer?.Stop();
        }
    }
}