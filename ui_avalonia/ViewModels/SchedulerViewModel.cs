using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Models;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public partial class SchedulerViewModel : ViewModelBase
    {
        private readonly SchedulerService _schedulerService = SchedulerService.Instance;
        private readonly ProfileService _profileService = ProfileService.Instance;
        private readonly NetworkService _networkService = new();

        [ObservableProperty]
        private bool _isEngineRunning;

        [ObservableProperty]
        private ObservableCollection<IPProfile> _profiles = new();

        [ObservableProperty]
        private IPProfile? _selectedProfile;

        [ObservableProperty]
        private string _timeOfDayStr = "08:00";

        [ObservableProperty]
        private ObservableCollection<DayToggle> _dayToggles = new();

        [ObservableProperty]
        private int _rotationIntervalMinutes = 60;

        [ObservableProperty]
        private string _jobName = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private string _statusBackground = "Transparent";

        [ObservableProperty]
        private string _statusBorder = "Transparent";

        [ObservableProperty]
        private string _statusIcon = "ℹ️";

        [ObservableProperty]
        private string _statusIconColor = "Gray";

        [ObservableProperty]
        private string _engineStatusColor = "#64748b";

        [ObservableProperty]
        private string _engineStatusText = "Đã dừng";

        // Smart Trigger configs
        [ObservableProperty]
        private bool _disconnectEnabled;

        [ObservableProperty]
        private IPProfile? _selectedFailoverProfile;

        [ObservableProperty]
        private int _failoverRetryCount = 3;

        [ObservableProperty]
        private bool _networkChangeEnabled;

        [ObservableProperty]
        private string _targetGatewayMac = string.Empty;

        [ObservableProperty]
        private IPProfile? _selectedNetworkChangeProfile;

        [ObservableProperty]
        private bool _wifiChangeEnabled;

        [ObservableProperty]
        private string _targetSsid = string.Empty;

        [ObservableProperty]
        private IPProfile? _selectedWifiChangeProfile;

        // Realtime
        [ObservableProperty]
        private string _nextRunTime = "--:--:--";

        [ObservableProperty]
        private string _nextRunJobName = string.Empty;

        [ObservableProperty]
        private ObservableCollection<RunHistoryItem> _runHistoryItems = new();

        [ObservableProperty]
        private ObservableCollection<SchedulerLogEntry> _liveLogEntries = new();

        [ObservableProperty]
        private bool _isError;

        
        [ObservableProperty]
        private string _liveLogMessage = string.Empty;

        public LocalizationService Local => LocalizationService.Instance;

        private DispatcherTimer _countdownTimer;
        private SchedulerJob? _lastSelectedJobForDisplay;

        public SchedulerViewModel()
        {
            LoadProfiles();
            InitializeDayToggles();
            InitializeSmartTriggerState();
            InitializeTimers();
            RefreshStatus();

            _schedulerService.LogAdded += OnLogAdded;
            _schedulerService.JobRan += OnJobRan;
            _schedulerService.JobsChanged += OnJobsChanged;

            // Đăng ký lắng nghe thay đổi từ Quản Lý Profile
            _profileService.ProfilesChanged += OnProfilesChanged;

            LocalizationService.Instance.PropertyChanged += (s, e) =>
            {
                _schedulerService.UpdateAllJobDisplays();
                OnPropertyChanged(nameof(NextRunTime));
                OnPropertyChanged(nameof(NextRunJobName));
            };
        }

        private void InitializeDayToggles()
        {
            string[] viDays = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            string[] enDays = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            for (int i = 0; i < 7; i++)
            {
                DayToggles.Add(new DayToggle
                {
                    Index = i,
                    LabelVi = viDays[i],
                    LabelEn = enDays[i],
                    IsChecked = true
                });
            }
        }

        private void InitializeSmartTriggerState()
        {
            var disconnectJob = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnDisconnect);
            if (disconnectJob != null)
            {
                DisconnectEnabled = disconnectJob.IsEnabled;
                FailoverRetryCount = disconnectJob.DisconnectThreshold;
                SelectedFailoverProfile = Profiles.FirstOrDefault(p => p.ProfileName == disconnectJob.ProfileName);
            }

            var networkJob = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnNetworkChange);
            if (networkJob != null)
            {
                NetworkChangeEnabled = networkJob.IsEnabled;
                TargetGatewayMac = networkJob.WatchGatewayMac;
                SelectedNetworkChangeProfile = Profiles.FirstOrDefault(p => p.ProfileName == networkJob.ProfileName);
            }

            var wifiJob = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnWifiChange);
            if (wifiJob != null)
            {
                WifiChangeEnabled = wifiJob.IsEnabled;
                TargetSsid = wifiJob.WatchSsid;
                SelectedWifiChangeProfile = Profiles.FirstOrDefault(p => p.ProfileName == wifiJob.ProfileName);
            }
        }

        private void InitializeTimers()
        {
            _countdownTimer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Background, (s, e) => UpdateCountdown());
            _countdownTimer.Start();
        }

        private void LoadProfiles()
        {
            Profiles.Clear();
            var list = _profileService.LoadProfiles();
            foreach (var p in list)
            {
                Profiles.Add(p);
            }
        }

        /// <summary>
        /// Được gọi khi ProfileService phát tín hiệu ProfilesChanged.
        /// Tải lại danh sách Profile trên luồng UI để đồng bộ xuống Scheduler.
        /// </summary>
        private void OnProfilesChanged()
        {
            Dispatcher.UIThread.Post(() =>
            {
                var prevSelected = SelectedProfile;
                var prevFailover = SelectedFailoverProfile;
                var prevNetworkChange = SelectedNetworkChangeProfile;
                var prevWifi = SelectedWifiChangeProfile;

                LoadProfiles();

                // Khôi phục các lựa chọn cũ nếu Profile vẫn tồn tại
                SelectedProfile = Profiles.FirstOrDefault(p => p.ProfileName == prevSelected?.ProfileName);
                SelectedFailoverProfile = Profiles.FirstOrDefault(p => p.ProfileName == prevFailover?.ProfileName);
                SelectedNetworkChangeProfile = Profiles.FirstOrDefault(p => p.ProfileName == prevNetworkChange?.ProfileName);
                SelectedWifiChangeProfile = Profiles.FirstOrDefault(p => p.ProfileName == prevWifi?.ProfileName);
            });
        }

        private void RefreshStatus()
        {
            IsEngineRunning = _schedulerService.IsRunning;
            UpdateStatusDisplay();
            OnPropertyChanged(nameof(NextRunTime));
            OnPropertyChanged(nameof(NextRunJobName));
        }

        partial void OnIsEngineRunningChanged(bool value)
        {
            if (value && !_schedulerService.IsRunning)
            {
                _schedulerService.Start();
                LogAction("Engine tự động hóa đã được bật lại.");
            }
            else if (!value && _schedulerService.IsRunning)
            {
                _schedulerService.Stop();
                LogAction("Engine tự động hóa đã tạm dừng.");
            }
            UpdateStatusDisplay();
        }

        private void UpdateStatusDisplay()
        {
            if (IsEngineRunning)
            {
                EngineStatusText = "ENGINE RUNNING";
                EngineStatusColor = "#00ff9d";
            }
            else
            {
                EngineStatusText = "ENGINE STOPPED";
                EngineStatusColor = "#ff4b4b";
            }
        }

        private void LogAction(string message)
        {
            LiveLogMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            // Cập nhật vào LiveLogEntries
            Dispatcher.UIThread.Post(() =>
            {
                LiveLogEntries.Insert(0, new SchedulerLogEntry { Timestamp = DateTime.Now, Message = message });
                while (LiveLogEntries.Count > 100)
                    LiveLogEntries.RemoveAt(LiveLogEntries.Count - 1);
            });
        }
        
        // Giữ lại SetStatus tương thích ngược nếu còn sót
        private void SetStatus(string msg, bool isError)
        {
            if (isError) LogAction("[LỖI] " + msg);
            else LogAction(msg);
        }

        private void UpdateCountdown()
        {
            var enabledJobs = _schedulerService.Jobs.Where(j => j.IsEnabled && j.NextRun.HasValue).ToList();
            if (enabledJobs.Count == 0)
            {
                NextRunTime = Local["sched_no_upcoming"];
                NextRunJobName = string.Empty;
                return;
            }

            var soonest = enabledJobs.OrderBy(j => j.NextRun).First();
            var remaining = soonest.NextRun.Value - DateTime.Now;
            if (remaining.TotalSeconds <= 0)
            {
                NextRunTime = Local["sched_due_now"];
            }
            else
            {
                NextRunTime = $"{remaining.Hours:D2}:{remaining.Minutes:D2}:{remaining.Seconds:D2}";
            }
            NextRunJobName = soonest.Name;
        }

        private void OnLogAdded(SchedulerLogEntry entry)
        {
            Dispatcher.UIThread.Post(() =>
            {
                LiveLogEntries.Insert(0, entry);
                while (LiveLogEntries.Count > 100)
                {
                    LiveLogEntries.RemoveAt(LiveLogEntries.Count - 1);
                }
            });
        }

        private void OnJobRan(SchedulerJob job)
        {
            Dispatcher.UIThread.Post(() =>
            {
                RunHistoryItems.Clear();
                foreach (var item in _schedulerService.RunHistory.OrderByDescending(x => x.Timestamp))
                {
                    RunHistoryItems.Add(item);
                }
            });
        }

        private void OnJobsChanged()
        {
            Dispatcher.UIThread.Post(() =>
            {
                OnPropertyChanged(nameof(_schedulerService.Jobs));
                UpdateCountdown();
            });
        }

        [RelayCommand]
        public void ToggleScheduler()
        {
            if (IsEngineRunning)
            {
                _schedulerService.Stop();
                SetStatus(Local["sched_stopped_msg"], false);
            }
            else
            {
                _schedulerService.Start();
                SetStatus(Local["sched_started_msg"], false);
            }
            RefreshStatus();
        }

        [RelayCommand]
        public void SaveDailySchedule()
        {
            if (SelectedProfile == null)
            {
                SetStatus(Local["sched_select_profile_err"], true);
                return;
            }

            if (!TimeSpan.TryParse(TimeOfDayStr, out var time))
            {
                SetStatus(Local["sched_time_invalid"], true);
                return;
            }

            var days = DayToggles.Select(d => d.IsChecked).ToArray();
            if (!days.Any(d => d))
            {
                SetStatus(Local["sched_select_day_err"], true);
                return;
            }

            string name = string.IsNullOrWhiteSpace(JobName)
                ? $"{Local["sched_daily"]} {SelectedProfile.ProfileName} {time:hh\\:mm}"
                : JobName;

            _schedulerService.AddDailyJob(name, SelectedProfile.ProfileName, time, days, SelectedProfile.Interface);
            JobName = string.Empty;
            LogAction($"Lịch hẹn giờ hàng ngày đã được lưu thành công.");
        }

        [RelayCommand]
        public void SaveRotation()
        {
            var profiles = Profiles.Where(p => true).ToList();
            if (profiles.Count < 2)
            {
                SetStatus(Local["sched_need_2_profiles"], true);
                return;
            }

            if (RotationIntervalMinutes <= 0)
            {
                SetStatus(Local["sched_interval_invalid"], true);
                return;
            }

            string name = string.IsNullOrWhiteSpace(JobName)
                ? $"{Local["sched_rotation"]} {profiles.Count} {Local["sched_profiles"]} {RotationIntervalMinutes} {Local["sched_min"]}"
                : JobName;

            var profileNames = profiles.Select(p => p.ProfileName).ToList();
            _schedulerService.AddRotationJob(name, profileNames, RotationIntervalMinutes);
            JobName = string.Empty;
            LogAction($"Đã thiết lập chu kỳ xoay vòng: {RotationIntervalMinutes} phút/lần.");
        }

        [RelayCommand]
        public void SaveFailover()
        {
            if (SelectedFailoverProfile == null)
            {
                SetStatus(Local["sched_select_failover_profile"], true);
                return;
            }

            if (FailoverRetryCount <= 0) FailoverRetryCount = 3;

            if (DisconnectEnabled)
            {
                var job = _schedulerService.AddDisconnectJob(
                    $"{Local["sched_trigger_disconnect"]}: {SelectedFailoverProfile.ProfileName}",
                    SelectedFailoverProfile.ProfileName,
                    FailoverRetryCount);
                job.IsEnabled = true;
            }
            else
            {
                var job = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnDisconnect);
                if (job != null)
                {
                    job.IsEnabled = false;
                    _schedulerService.UpdateJob(job);
                }
            }
            LogAction($"Trigger Failover đã lưu: {FailoverRetryCount} lần thử lại.");
        }

        [RelayCommand]
        public void SaveGatewayTrigger()
        {
            if (SelectedNetworkChangeProfile == null)
            {
                SetStatus(Local["sched_select_profile_err"], true);
                return;
            }

            if (string.IsNullOrWhiteSpace(TargetGatewayMac))
            {
                SetStatus(Local["sched_enter_gateway_mac"], true);
                return;
            }

            if (NetworkChangeEnabled)
            {
                var job = _schedulerService.AddNetworkChangeJob(
                    $"{Local["sched_trigger_ip_change"]}: {SelectedNetworkChangeProfile.ProfileName}",
                    SelectedNetworkChangeProfile.ProfileName,
                    TargetGatewayMac);
                job.IsEnabled = true;
            }
            else
            {
                var job = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnNetworkChange);
                if (job != null)
                {
                    job.IsEnabled = false;
                    _schedulerService.UpdateJob(job);
                }
            }
            LogAction($"Đã áp dụng Trigger Router MAC: {TargetGatewayMac}");
        }

        [RelayCommand]
        public void SaveWifiTrigger()
        {
            if (SelectedWifiChangeProfile == null)
            {
                SetStatus(Local["sched_select_profile_err"], true);
                return;
            }

            if (string.IsNullOrWhiteSpace(TargetSsid))
            {
                SetStatus(Local["sched_enter_ssid"], true);
                return;
            }

            if (WifiChangeEnabled)
            {
                var job = _schedulerService.AddWifiChangeJob(
                    $"{Local["sched_trigger_wifi_change"]}: {SelectedWifiChangeProfile.ProfileName}",
                    SelectedWifiChangeProfile.ProfileName,
                    TargetSsid);
                job.IsEnabled = true;
            }
            else
            {
                var job = _schedulerService.Jobs.FirstOrDefault(j => j.TriggerType == SchedulerTriggerType.OnWifiChange);
                if (job != null)
                {
                    job.IsEnabled = false;
                    _schedulerService.UpdateJob(job);
                }
            }
            LogAction($"Đã áp dụng Trigger Wi-Fi SSID: {TargetSsid}");
        }

        [RelayCommand]
        public void DetectMac()
        {
            var mac = NetworkMonitorService.GetGatewayMac();
            if (!string.IsNullOrEmpty(mac))
            {
                TargetGatewayMac = mac;
                SetStatus(string.Format(Local["sched_gateway_detected"], mac), false);
            }
            else
            {
                SetStatus(Local["sched_gateway_not_found"], true);
            }
        }

        [RelayCommand]
        public void GetCurrentWifi()
        {
            var ssid = NetworkMonitorService.GetCurrentSsid();
            if (!string.IsNullOrEmpty(ssid))
            {
                TargetSsid = ssid;
                SetStatus(string.Format(Local["sched_ssid_detected"], ssid), false);
            }
            else
            {
                SetStatus(Local["sched_ssid_not_found"], true);
            }
        }

        [RelayCommand]
        public void DeleteJob(SchedulerJob job)
        {
            if (_schedulerService.RemoveJob(job.Id))
            {
                SetStatus(string.Format(Local["sched_job_deleted"], job.Name), false);
            }
        }

        [RelayCommand]
        public void ToggleJob(SchedulerJob job)
        {
            _schedulerService.ToggleJob(job);
            SetStatus(string.Format(Local["sched_job_toggled"], job.Name, job.IsEnabled ? Local["sched_enabled"] : Local["sched_disabled"]), false);
        }

        [RelayCommand]
        public void ClearJobs()
        {
            _schedulerService.ClearJobs();
            SetStatus(Local["sched_cleared_all"], false);
        }

        public ObservableCollection<SchedulerJob> Jobs => _schedulerService.Jobs;
    }

    public partial class DayToggle : ObservableObject
    {
        [ObservableProperty]
        private int _index;

        [ObservableProperty]
        private string _labelVi = string.Empty;

        [ObservableProperty]
        private string _labelEn = string.Empty;

        [ObservableProperty]
        private bool _isChecked;

        public string DisplayLabel => LocalizationService.Instance.CurrentLang == "en" ? LabelEn : LabelVi;
    }
}