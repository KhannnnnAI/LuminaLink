using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public class HistoryRecord
    {
        public string TimeStr { get; set; } = string.Empty;
        public string ServerName { get; set; } = string.Empty;
        public string Ping { get; set; } = string.Empty;
        public string Download { get; set; } = string.Empty;
        public string Upload { get; set; } = string.Empty;
        public string TimeColorHex { get; set; } = "#80FFFFFF";

        [System.Text.Json.Serialization.JsonIgnore]
        public IBrush TimeColor => new SolidColorBrush(Color.Parse(TimeColorHex));
    }

    public partial class ToolsViewModel : ViewModelBase
    {
        private readonly SpeedtestService _speedtestService = new();
        private readonly GeoIpService _geoIpService = new();
        private CancellationTokenSource? _speedtestCts;

        private const string HistoryFilePath = "speedtest_history.json";

        // Path arc length in pixels = 481.71. StrokeThickness = 16.
        // StrokeDashArray & Offset in Avalonia are relative to StrokeThickness.
        // So Max Arc Length in dash units = 481.71 / 16 = 30.106875
        private const double MAX_ARC_LENGTH = 30.106875;

        private readonly double[] _breakpoints = { 0, 100, 300, 500, 1000, 2500, 5000, 10000 };

        // ═══ Brush & Color constants — tạo sẵn 1 lần trên UI thread ═══
        // KHÔNG dùng SolidColorBrush.Parse() ở đây. Dùng Color tĩnh + khởi tạo lazy trong ctor.
        private SolidColorBrush _cyanBrush = null!;
        private SolidColorBrush _purpleBrush = null!;
        private SolidColorBrush _emeraldBrush = null!;
        private SolidColorBrush _mutedBrush = null!;
        private SolidColorBrush _whiteBrush = null!;
        private SolidColorBrush _redBrush = null!;

        private static readonly Color CyanColor   = Color.FromArgb(255, 0,   210, 255);
        private static readonly Color PurpleColor = Color.FromArgb(255, 184, 45,  226);
        private static readonly Color EmeraldColor= Color.FromArgb(255, 52,  211, 153);
        private static readonly Color RedColor    = Color.FromArgb(255, 255, 59,  48);

        public ToolsViewModel()
        {
            // Khởi tạo brush trên UI thread (được đảm bảo vì constructor chạy từ UI)
            _cyanBrush    = new SolidColorBrush(CyanColor);
            _purpleBrush  = new SolidColorBrush(PurpleColor);
            _emeraldBrush = new SolidColorBrush(EmeraldColor);
            _redBrush     = new SolidColorBrush(RedColor);

            UpdateThemeColors();

            // Init observable properties mặc định
            _gaugeColor    = _cyanBrush;
            _statusColor   = _mutedBrush;
            _mainTextColor = _whiteBrush;

            if (Application.Current != null)
            {
                Application.Current.ActualThemeVariantChanged += (s, e) => UpdateThemeColors();
            }

            LocalizationService.Instance.PropertyChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(ButtonText));
                if (!IsLoadingServers)
                {
                    if (AvailableServers.Count > 0)
                        ServerLoadStatus = string.Format(Local["tools_srv_found"], AvailableServers.Count);
                    else
                        ServerLoadStatus = Local["tools_srv_not_found"];
                }
                else
                {
                    ServerLoadStatus = Local["tools_srv_loading"];
                }
                
                if (GeoIpStatus == "Tra cứu thành công!" || GeoIpStatus == "Query successful!") 
                    GeoIpStatus = Local["tools_geoip_success"];
                else if (GeoIpStatus == "Đang tra cứu..." || GeoIpStatus == "Querying...") 
                    GeoIpStatus = Local["tools_geoip_querying"];
                else if (GeoIpStatus == "Tra cứu thất bại." || GeoIpStatus == "Query failed.") 
                    GeoIpStatus = Local["tools_geoip_error"];
            };

            LoadHistory();
        }

        private void UpdateThemeColors()
        {
            bool isLight = Application.Current?.ActualThemeVariant == Avalonia.Styling.ThemeVariant.Light;
            var newWhite = new SolidColorBrush(isLight ? Color.Parse("#0F172A") : Colors.White);
            var newMuted = new SolidColorBrush(isLight ? Color.Parse("#475569") : Color.FromArgb(128, 255, 255, 255));

            bool updateMain = _mainTextColor == _whiteBrush || _mainTextColor == null;
            bool updateStatus = _statusColor == _mutedBrush || _statusColor == null;

            _whiteBrush = newWhite;
            _mutedBrush = newMuted;

            if (updateMain) MainTextColor = _whiteBrush;
            if (updateStatus) StatusColor = _mutedBrush;
        }

        // ═══════════════════════ Server List ═══════════════════════

        public ObservableCollection<SpeedtestServer> AvailableServers { get; } = new();

        [ObservableProperty]
        private SpeedtestServer? _selectedServer;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanRunTest))]
        private bool _isLoadingServers;

        [ObservableProperty]
        private string _serverLoadStatus = string.Empty;

        // ═══════════════════════ UI Properties ═════════════════════

        [ObservableProperty] private string _pingValue = "--";
        [ObservableProperty] private string _jitterValue = "--";
        [ObservableProperty] private string _mainSpeed = "0";
        [ObservableProperty] private string _mainDecimal = ".00";
        [ObservableProperty] private IBrush _mainTextColor = null!;
        [ObservableProperty] private string _downloadSpeed = "0";
        [ObservableProperty] private string _downloadDecimal = ".00";
        [ObservableProperty] private string _uploadSpeed = "0";
        [ObservableProperty] private string _uploadDecimal = ".00";
        [ObservableProperty] private double _gaugeOffset = MAX_ARC_LENGTH;
        [ObservableProperty] private IBrush _gaugeColor = null!;
        [ObservableProperty] private Color  _glowColor = CyanColor;
        [ObservableProperty] private string _statusKey = "tools_status_ready";
        public string StatusText => Local[StatusKey];

        [ObservableProperty] private IBrush _statusColor = null!;
        
        [ObservableProperty] private string _buttonKey = "tools_btn_start";
        public string ButtonText => Local[ButtonKey];

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanRunTest))]
        private bool _isTesting;

        public bool CanRunTest => !IsTesting && !IsLoadingServers;

        // ═══════════════════════ History ═══════════════════════════

        public ObservableCollection<HistoryRecord> HistoryList { get; } = new();

        private void LoadHistory()
        {
            try
            {
                if (File.Exists(HistoryFilePath))
                {
                    var json = File.ReadAllText(HistoryFilePath);
                    var items = JsonSerializer.Deserialize<HistoryRecord[]>(json);
                    if (items != null)
                        foreach (var item in items)
                            HistoryList.Add(item);
                }
            }
            catch { /* Bỏ qua nếu file hỏng */ }
        }

        private void SaveHistory()
        {
            try
            {
                var json = JsonSerializer.Serialize(HistoryList);
                File.WriteAllText(HistoryFilePath, json);
            }
            catch { }
        }

        [RelayCommand]
        public void ClearHistory()
        {
            HistoryList.Clear();
            SaveHistory();
        }

        // ═══════════════════════ GeoIP ═════════════════════════════

        [ObservableProperty] private string _publicIp    = "N/A";
        [ObservableProperty] private string _country     = "N/A";
        [ObservableProperty] private string _region      = "N/A";
        [ObservableProperty] private string _city        = "N/A";
        [ObservableProperty] private string _isp         = "N/A";
        [ObservableProperty] private string _coordinates = "N/A";
        [ObservableProperty] private string _timezone    = "N/A";
        [ObservableProperty] private string _mapsUrl     = string.Empty;
        [ObservableProperty] private string _geoIpStatus = string.Empty;
        [ObservableProperty] private bool   _isGeoIpQuerying;

        public LocalizationService Local => LocalizationService.Instance;

        // ═══════════════════════ Commands ══════════════════════════

        [RelayCommand]
        public async Task LoadServersAsync()
        {
            if (IsLoadingServers) return;

            IsLoadingServers = true;
            ServerLoadStatus = Local["tools_srv_loading"];
            AvailableServers.Clear();
            SelectedServer = null;

            try
            {
                var servers = await _speedtestService.GetServersAsync();
                foreach (var s in servers)
                    AvailableServers.Add(s);

                if (AvailableServers.Count > 0)
                {
                    SelectedServer = AvailableServers[0];
                    ServerLoadStatus = string.Format(Local["tools_srv_found"], AvailableServers.Count);
                }
                else
                {
                    ServerLoadStatus = Local["tools_srv_not_found"];
                }
            }
            catch (Exception ex)
            {
                ServerLoadStatus = string.Format(Local["tools_srv_error"], ex.Message);
            }
            finally
            {
                IsLoadingServers = false;
            }
        }

        // ═══════════════════════ Gauge Animation ═══════════════════

        private double SpeedToPct(double speed)
        {
            for (int i = 0; i < _breakpoints.Length - 1; i++)
            {
                if (speed <= _breakpoints[i + 1])
                {
                    double pctInRange = (speed - _breakpoints[i]) / (_breakpoints[i + 1] - _breakpoints[i]);
                    return (i + pctInRange) / (_breakpoints.Length - 1);
                }
            }
            return 1.0;
        }

        private static void ParseValue(double val, out string intPart, out string decPart)
        {
            // InvariantCulture để đảm bảo luôn dùng dấu chấm, tránh lỗi ở máy cài locale tiếng Việt
            string formatted = val.ToString("0.00", CultureInfo.InvariantCulture);
            var idx = formatted.IndexOf('.');
            intPart = idx >= 0 ? formatted[..idx] : formatted;
            decPart = idx >= 0 ? formatted[idx..] : ".00";
        }

        // Dùng field riêng để tránh event handler bị gắn nhiều lần (memory leak/double-fire)
        private DispatcherTimer? _gaugeTimer;
        private double _gaugeStart;
        private double _gaugeTarget;
        private int    _gaugeFrame;
        private int    _gaugeTotalFrames;

        /// <summary>
        /// Phải được gọi từ UI Thread.
        /// </summary>
        private void AnimateGaugeTo(double targetSpeed, int frames = 10)
        {
            // Dừng timer cũ và gỡ handler để tránh memory leak
            if (_gaugeTimer != null)
            {
                _gaugeTimer.Stop();
                _gaugeTimer.Tick -= OnGaugeTick;
                _gaugeTimer = null;
            }

            _gaugeStart       = MAX_ARC_LENGTH - GaugeOffset;
            _gaugeTarget      = MAX_ARC_LENGTH * SpeedToPct(targetSpeed);
            _gaugeFrame       = 0;
            _gaugeTotalFrames = Math.Max(frames, 1);

            _gaugeTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
            _gaugeTimer.Tick += OnGaugeTick;
            _gaugeTimer.Start();
        }

        private void OnGaugeTick(object? sender, EventArgs e)
        {
            _gaugeFrame++;
            double t      = Math.Clamp((double)_gaugeFrame / _gaugeTotalFrames, 0.0, 1.0);
            double eased  = 1.0 - Math.Pow(1.0 - t, 3.0);
            double curLen = _gaugeStart + (_gaugeTarget - _gaugeStart) * eased;
            GaugeOffset   = MAX_ARC_LENGTH - curLen;

            if (_gaugeFrame >= _gaugeTotalFrames)
            {
                _gaugeTimer?.Stop();
                _gaugeTimer!.Tick -= OnGaugeTick;
                _gaugeTimer = null;
            }
        }

        // ═══════════════════════ Main Test Command ══════════════════

        [RelayCommand]
        public async Task StartTestAsync()
        {
            if (IsTesting || IsLoadingServers) return;

            // Reset UI state
            IsTesting     = true;
            ButtonKey     = "tools_btn_measuring";
            OnPropertyChanged(nameof(ButtonText));
            PingValue     = "--";
            JitterValue   = "--";
            UploadSpeed   = "0";  UploadDecimal   = ".00";
            DownloadSpeed = "0";  DownloadDecimal = ".00";
            MainSpeed     = "0";  MainDecimal     = ".00";
            StatusKey     = "tools_status_connecting";
            OnPropertyChanged(nameof(StatusText));
            StatusColor   = _cyanBrush;
            GaugeColor    = _cyanBrush;
            GlowColor     = CyanColor;
            MainTextColor = _whiteBrush;
            GaugeOffset   = MAX_ARC_LENGTH;

            _speedtestCts = new CancellationTokenSource();

            double finalDl = 0, finalUl = 0;

            try
            {
                var result = await _speedtestService.RunSpeedtestAsync(
                    serverId: SelectedServer?.Id,
                    progressCallback: state =>
                    {
                        // Tất cả cập nhật UI phải chạy trên UIThread
                        Dispatcher.UIThread.Post(() =>
                        {
                            try
                            {
                                HandleProgressState(state);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"[UI Update Error] {ex}");
                            }
                        });
                    },
                    ct: _speedtestCts.Token
                );

                // Kết quả cuối — đã ở trên UI thread (await tiếp tục trên SynchronizationContext)
                if (result.Success)
                {
                    finalDl = result.DownloadMbps;
                    finalUl = result.UploadMbps;

                    ParseValue(finalDl, out string dlI, out string dlD);
                    DownloadSpeed   = dlI; DownloadDecimal = dlD;

                    ParseValue(finalUl, out string ulI, out string ulD);
                    UploadSpeed     = ulI; UploadDecimal   = ulD;

                    PingValue       = result.PingMs.ToString("0.0", CultureInfo.InvariantCulture);
                    MainSpeed       = "0"; MainDecimal = ".00";
                    MainTextColor   = _whiteBrush;
                    StatusKey       = "tools_status_completed";
                    OnPropertyChanged(nameof(StatusText));
                    StatusColor     = _emeraldBrush;

                    AnimateGaugeTo(0, 20);

                    HistoryList.Insert(0, new HistoryRecord
                    {
                        TimeStr    = $"{DateTime.Now:dd/MM, HH:mm}",
                        ServerName = result.ServerName ?? (SelectedServer?.DisplayName ?? "Tự động"),
                        Ping       = PingValue,
                        Download   = finalDl.ToString("0.00", CultureInfo.InvariantCulture),
                        Upload     = finalUl.ToString("0.00", CultureInfo.InvariantCulture),
                        TimeColorHex = "#34D399"
                    });

                    SaveHistory();
                }
                else
                {
                    StatusKey  = result.Error.Length > 0 ? "tools_status_failed" : "tools_status_error";
                    OnPropertyChanged(nameof(StatusText));
                    StatusColor = _redBrush;
                }
            }
            catch (OperationCanceledException)
            {
                StatusKey  = "tools_status_canceled";
                OnPropertyChanged(nameof(StatusText));
                StatusColor = _mutedBrush;
            }
            catch (Exception ex)
            {
                StatusKey  = "tools_status_error";
                OnPropertyChanged(nameof(StatusText));
                StatusColor = _redBrush;
                System.Diagnostics.Debug.WriteLine($"[StartTestAsync] {ex}");
            }
            finally
            {
                ButtonKey = "tools_btn_retry";
                OnPropertyChanged(nameof(ButtonText));
                IsTesting  = false;
                _speedtestCts?.Dispose();
                _speedtestCts = null;
            }
        }

        /// <summary>
        /// Xử lý từng bước progress — luôn được gọi trên UI thread.
        /// </summary>
        private void HandleProgressState(SpeedtestProgressState state)
        {
            switch (state.Type)
            {
                case "ping":
                    PingValue   = state.PingMs.ToString("0.0", CultureInfo.InvariantCulture);
                    JitterValue = state.JitterMs.ToString("0.00", CultureInfo.InvariantCulture);
                    break;

                case "download":
                    StatusKey     = "tools_status_dl";
                    OnPropertyChanged(nameof(StatusText));
                    StatusColor   = _cyanBrush;
                    GaugeColor    = _cyanBrush;
                    GlowColor     = CyanColor;
                    MainTextColor = _whiteBrush;

                    ParseValue(state.CurrentSpeedMbps, out string dlI, out string dlD);
                    MainSpeed     = dlI; MainDecimal     = dlD;
                    DownloadSpeed = dlI; DownloadDecimal = dlD;

                    AnimateGaugeTo(state.CurrentSpeedMbps, 10);
                    break;

                case "upload":
                    StatusKey     = "tools_status_ul";
                    OnPropertyChanged(nameof(StatusText));
                    StatusColor   = _purpleBrush;
                    GaugeColor    = _purpleBrush;
                    GlowColor     = PurpleColor;
                    MainTextColor = _mutedBrush;

                    ParseValue(state.CurrentSpeedMbps, out string ulI, out string ulD);
                    MainSpeed   = ulI; MainDecimal   = ulD;
                    UploadSpeed = ulI; UploadDecimal = ulD;

                    AnimateGaugeTo(state.CurrentSpeedMbps, 10);
                    break;
            }
        }

        // ═══════════════════════ GeoIP Command ═════════════════════

        [RelayCommand]
        public async Task QueryGeoIpAsync()
        {
            IsGeoIpQuerying = true;
            GeoIpStatus     = Local["tools_geoip_querying"];

            var info = await _geoIpService.GetLocationInfoAsync();

            if (info.Success)
            {
                PublicIp    = info.Ip;
                Country     = info.Country;
                Region      = info.Region;
                City        = info.City;
                Isp         = info.Isp;
                Coordinates = $"{info.Latitude}, {info.Longitude}";
                Timezone    = info.Timezone;
                MapsUrl     = $"https://www.google.com/maps?q={info.Latitude},{info.Longitude}";
                GeoIpStatus = Local["tools_geoip_success"];
            }
            else
            {
                GeoIpStatus = Local["tools_geoip_error"];
            }

            IsGeoIpQuerying = false;
        }

        [RelayCommand]
        public void OpenMaps()
        {
            if (string.IsNullOrEmpty(MapsUrl)) return;
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = MapsUrl,
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }
}
