using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public class RouterPresetItem
    {
        public string Key { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Host { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public int Port { get; set; } = 22;
        public string Pass { get; set; } = string.Empty;
    }

    public class ConsoleLogEntry
    {
        public string Text { get; set; } = string.Empty;
        public IBrush Color { get; set; } = Brush.Parse("#e2e8f0");
        public bool IsCommand { get; set; }
        public string PromptUser { get; set; } = string.Empty;
        public string CommandText { get; set; } = string.Empty;
    }

    public class RouterSshViewModel : ViewModelBase
    {
        private static readonly Regex AnsiRegex = new Regex(@"\x1B(?:[@-Z\\-_]|\[[0-?]*[ -/]*[@-~])", RegexOptions.Compiled);

        private readonly RouterService _routerService = new();
        private CancellationTokenSource? _shellCts;
        private CancellationTokenSource? _telemetryCts;

        public LocalizationService Local => LocalizationService.Instance;

        public ObservableCollection<RouterPresetItem> Presets { get; set; }
        public ObservableCollection<ConsoleLogEntry> ConsoleLogs { get; set; }
        public ObservableCollection<double> ChartBarHeights { get; set; }

        private RouterPresetItem? _selectedPreset;
        public RouterPresetItem? SelectedPreset
        {
            get => _selectedPreset;
            set
            {
                _selectedPreset = value;
                OnPropertyChanged();
                if (value != null)
                {
                    Host = value.Host;
                    User = value.User;
                    Port = value.Port;
                    Password = value.Pass;
                    UpdateFooterTarget();
                    UpdatePromptPrefix();
                }
            }
        }

        private string _host = "192.168.1.1";
        public string Host
        {
            get => _host;
            set { _host = value; OnPropertyChanged(); UpdateFooterTarget(); UpdatePromptPrefix(); }
        }

        private string _user = "root";
        public string User
        {
            get => _user;
            set { _user = value; OnPropertyChanged(); UpdatePromptPrefix(); }
        }

        private int _port = 22;
        public int Port
        {
            get => _port;
            set { _port = value; OnPropertyChanged(); UpdateFooterTarget(); }
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); }
        }

        private bool _isPasswordMasked = true;
        public bool IsPasswordMasked
        {
            get => _isPasswordMasked;
            set { _isPasswordMasked = value; OnPropertyChanged(); }
        }

        private bool _rememberMe = true;
        public bool RememberMe
        {
            get => _rememberMe;
            set { _rememberMe = value; OnPropertyChanged(); }
        }

        private string _wanInterface = "wan";
        public string WanInterface
        {
            get => _wanInterface;
            set { _wanInterface = value; OnPropertyChanged(); }
        }

        private bool _isConnected;
        public bool IsConnected
        {
            get => _isConnected;
            set
            {
                _isConnected = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColor));
                OnPropertyChanged(nameof(FooterStatusText));
                OnPropertyChanged(nameof(FooterStatusColor));
            }
        }

        public string StatusText => IsConnected ? "ĐÃ KẾT NỐI (CONNECTED - SSHv2)" : "CHƯA KẾT NỐI (DISCONNECTED)";
        public IBrush StatusColor => IsConnected ? Brush.Parse("#00FF9D") : Brush.Parse("#FF4B4B");
        
        public string FooterStatusText => IsConnected ? "SSH Terminal Connected" : "SSH Terminal Disconnected";
        public IBrush FooterStatusColor => IsConnected ? Brush.Parse("#00FF9D") : Brush.Parse("#FF4B4B");

        private string _footerTargetText = "192.168.1.1:22";
        public string FooterTargetText
        {
            get => _footerTargetText;
            set { _footerTargetText = value; OnPropertyChanged(); }
        }

        private string _sessionTimeText = "Session: 00:00:00";
        public string SessionTimeText
        {
            get => _sessionTimeText;
            set { _sessionTimeText = value; OnPropertyChanged(); }
        }

        private bool _isSessionTimeVisible;
        public bool IsSessionTimeVisible
        {
            get => _isSessionTimeVisible;
            set { _isSessionTimeVisible = value; OnPropertyChanged(); }
        }

        private string _promptPrefix = "root@192.168.1.1:~#";
        public string PromptPrefix
        {
            get => _promptPrefix;
            set { _promptPrefix = value; OnPropertyChanged(); }
        }

        private string _commandInput = string.Empty;
        public string CommandInput
        {
            get => _commandInput;
            set { _commandInput = value; OnPropertyChanged(); }
        }

        private string _pingResultText = "Sẵn sàng...";
        public string PingResultText
        {
            get => _pingResultText;
            set { _pingResultText = value; OnPropertyChanged(); }
        }

        private IBrush _pingResultColor = Brush.Parse("#E2E8F0");
        public IBrush PingResultColor
        {
            get => _pingResultColor;
            set { _pingResultColor = value; OnPropertyChanged(); }
        }

        private string _selectedTab = "console"; // "console" or "bandwidth"
        public string SelectedTab
        {
            get => _selectedTab;
            set
            {
                _selectedTab = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsConsoleVisible));
                OnPropertyChanged(nameof(IsBandwidthVisible));
            }
        }

        public bool IsConsoleVisible => SelectedTab == "console";
        public bool IsBandwidthVisible => SelectedTab == "bandwidth";

        // Bandwidth & Telemetry
        private string _cpuUsageText = "0.0 %";
        public string CpuUsageText
        {
            get => _cpuUsageText;
            set { _cpuUsageText = value; OnPropertyChanged(); }
        }

        private double _cpuUsageWidth = 2.0;
        public double CpuUsageWidth
        {
            get => _cpuUsageWidth;
            set { _cpuUsageWidth = value; OnPropertyChanged(); }
        }

        private string _ramUsageText = "0 MB / 0 MB";
        public string RamUsageText
        {
            get => _ramUsageText;
            set { _ramUsageText = value; OnPropertyChanged(); }
        }

        private double _ramUsageWidth = 2.0;
        public double RamUsageWidth
        {
            get => _ramUsageWidth;
            set { _ramUsageWidth = value; OnPropertyChanged(); }
        }

        private string _bandwidthSummaryText = "Download: 0.0 Mbps | Upload: 0.0 Mbps";
        public string BandwidthSummaryText
        {
            get => _bandwidthSummaryText;
            set { _bandwidthSummaryText = value; OnPropertyChanged(); }
        }

        private DispatcherTimer? _sessionTimer;
        private int _secondsCounter = 0;

        // Commands
        public ICommand ToggleConnectCommand { get; }
        public ICommand DisconnectCommand { get; }
        public ICommand SendCommand { get; }
        public ICommand QuickCommand { get; }
        public ICommand ClearConsoleCommand { get; }
        public ICommand TestPingCommand { get; }
        public ICommand TogglePasswordMaskCommand { get; }
        public ICommand SwitchTabCommand { get; }
        public ICommand ExternalTerminalCommand { get; }

        public RouterSshViewModel()
        {
            Presets = new ObservableCollection<RouterPresetItem>
            {
                new RouterPresetItem { Key = "openwrt", Name = "🏠 OpenWrt Gateway (192.168.1.1)", Host = "192.168.1.1", User = "root", Port = 22, Pass = "" },
                new RouterPresetItem { Key = "mikrotik", Name = "💼 MikroTik RouterOS (192.168.88.1)", Host = "192.168.88.1", User = "admin", Port = 22, Pass = "" },
                new RouterPresetItem { Key = "cisco", Name = "🏢 Cisco / Linux Gateway (10.0.0.1)", Host = "10.0.0.1", User = "admin", Port = 22, Pass = "" },
                new RouterPresetItem { Key = "custom", Name = "⚙️ Thiết bị tùy chỉnh (Custom Host)", Host = "192.168.1.1", User = "root", Port = 22, Pass = "" }
            };

            ConsoleLogs = new ObservableCollection<ConsoleLogEntry>();
            ChartBarHeights = new ObservableCollection<double> { 10, 10, 10, 10, 10, 10, 10, 10, 10, 10 };

            ToggleConnectCommand = new RelayCommand(async () => await ToggleConnectAsync());
            DisconnectCommand = new RelayCommand(() => DisconnectSsh());
            SendCommand = new RelayCommand(() => ExecuteConsoleCommand());
            QuickCommand = new RelayCommand<string>((param) => ExecuteQuickCommand(param));
            ClearConsoleCommand = new RelayCommand(() => ConsoleLogs.Clear());
            TestPingCommand = new RelayCommand(async () => await RunTestPingAsync());
            TogglePasswordMaskCommand = new RelayCommand(() => IsPasswordMasked = !IsPasswordMasked);
            SwitchTabCommand = new RelayCommand<string>((param) => SelectedTab = param ?? "console");
            ExternalTerminalCommand = new RelayCommand(() => LaunchExternalTerminal());

            // Load saved config if available
            LoadSavedConfig();
            UpdatePromptPrefix();

            // Initial banner
            AddLog("AuraLink SSH Terminal Engine v1.0.4", Brush.Parse("#00D2FF"));
            AddLog("Nhập thông tin kết nối và nhấn 'KẾT NỐI TRỰC TIẾP' để bắt đầu phiên làm việc.", Brush.Parse("#8B949E"));
            AddLog("----------------------------------------------------------------------", Brush.Parse("#222A3A"));
        }

        private void LoadSavedConfig()
        {
            try
            {
                var config = _routerService.LoadSshConfig();
                if (config != null && !string.IsNullOrEmpty(config.GatewayIp))
                {
                    Host = config.GatewayIp;
                    User = string.IsNullOrEmpty(config.SshUsername) ? "root" : config.SshUsername;
                    Port = config.SshPort > 0 ? config.SshPort : 22;
                    Password = config.SshPassword;
                    RememberMe = config.RememberMe;
                    WanInterface = string.IsNullOrEmpty(config.SshInterface) ? "wan" : config.SshInterface;
                }
                UpdateFooterTarget();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error loading saved SSH config: {ex.Message}");
            }
        }

        private void SaveConfigIfEnabled()
        {
            try
            {
                var config = new RouterSshConfig
                {
                    GatewayIp = Host,
                    SshUsername = User,
                    SshPassword = Password,
                    SshPort = Port,
                    RememberMe = RememberMe,
                    SshInterface = WanInterface
                };
                _routerService.SaveSshConfig(config);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error saving SSH config: {ex.Message}");
            }
        }

        private void UpdateFooterTarget()
        {
            FooterTargetText = $"{Host}:{Port}";
        }

        private void UpdatePromptPrefix()
        {
            string cleanUser = string.IsNullOrWhiteSpace(User) ? "root" : User;
            string cleanHost = string.IsNullOrWhiteSpace(Host) ? "router" : Host;
            PromptPrefix = $"{cleanUser}@{cleanHost}:~#";
        }

        private async Task ToggleConnectAsync()
        {
            if (IsConnected)
            {
                DisconnectSsh();
            }
            else
            {
                await ConnectSshAsync();
            }
        }

        private async Task ConnectSshAsync()
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                AddLog("[LỖI] Vui lòng nhập địa chỉ Gateway / Host IP.", Brush.Parse("#FF4B4B"));
                return;
            }

            if (string.IsNullOrWhiteSpace(User))
            {
                AddLog("[LỖI] Vui lòng nhập tên tài khoản SSH (ví dụ: root, admin).", Brush.Parse("#FF4B4B"));
                return;
            }

            AddLog($"[SSH] Đang khởi tạo kết nối SSH tới {User}@{Host}:{Port}...", Brush.Parse("#00D2FF"));

            var (success, error) = await _routerService.ConnectSshInAppAsync(Host, User, Password, Port);

            if (success && _routerService.IsSshConnected)
            {
                IsConnected = true;
                AddLog($"[SSH] Kết nối thành công tới {User}@{Host}:{Port} qua giao thức SSHv2!", Brush.Parse("#00FF9D"));

                // Save config if remember is checked
                if (RememberMe)
                {
                    SaveConfigIfEnabled();
                }

                // Start Session Timer
                _secondsCounter = 0;
                IsSessionTimeVisible = true;
                _sessionTimer?.Stop();
                _sessionTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
                _sessionTimer.Tick += (s, e) =>
                {
                    _secondsCounter++;
                    var hrs = (_secondsCounter / 3600).ToString("D2");
                    var mins = ((_secondsCounter % 3600) / 60).ToString("D2");
                    var secs = (_secondsCounter % 60).ToString("D2");
                    SessionTimeText = $"Session: {hrs}:{mins}:{secs}";
                };
                _sessionTimer.Start();

                // Start shell reading stream loop
                _shellCts?.Cancel();
                _shellCts = new CancellationTokenSource();
                _ = Task.Run(() => ReadShellStreamAsync(_shellCts.Token));

                // Start telemetry loop
                _telemetryCts?.Cancel();
                _telemetryCts = new CancellationTokenSource();
                _ = Task.Run(() => RouterTrafficLoopAsync(_telemetryCts.Token));
            }
            else
            {
                IsConnected = false;
                AddLog($"[SSH LỖI] Không thể kết nối tới {User}@{Host}:{Port}", Brush.Parse("#FF4B4B"));
                if (!string.IsNullOrWhiteSpace(error))
                {
                    AddLog($"Chi tiết lỗi: {error}", Brush.Parse("#FF6B6B"));
                }
                AddLog("Gợi ý: Kiểm tra lại IP Gateway, cổng SSH (mặc định 22), tài khoản và mật khẩu.", Brush.Parse("#FFCC00"));
            }
        }

        private void DisconnectSsh()
        {
            _shellCts?.Cancel();
            _shellCts = null;

            _telemetryCts?.Cancel();
            _telemetryCts = null;

            _sessionTimer?.Stop();
            _sessionTimer = null;
            IsSessionTimeVisible = false;

            _routerService.DisconnectSsh();
            IsConnected = false;

            AddLog("[SSH] Phiên kết nối SSH đã đóng.", Brush.Parse("#FF4B4B"));
        }

        private async Task ReadShellStreamAsync(CancellationToken ct)
        {
            var stream = _routerService.SshShellStream;
            if (stream == null) return;

            try
            {
                while (_routerService.IsSshConnected && stream.CanRead && !ct.IsCancellationRequested)
                {
                    if (stream.DataAvailable)
                    {
                        string raw = stream.Read();
                        if (!string.IsNullOrEmpty(raw))
                        {
                            string cleaned = StripAnsi(raw);
                            Dispatcher.UIThread.Post(() =>
                            {
                                AddTerminalOutput(cleaned);
                            });
                        }
                    }
                    else
                    {
                        await Task.Delay(40, ct);
                    }
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    AddLog($"[Lỗi luồng ShellStream]: {ex.Message}", Brush.Parse("#FF4B4B"));
                });
            }
        }

        private void AddTerminalOutput(string text)
        {
            var lines = text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
                if (string.IsNullOrEmpty(line) && i == lines.Length - 1) continue;

                ConsoleLogs.Add(new ConsoleLogEntry
                {
                    Text = line,
                    Color = Brush.Parse("#E2E8F0"),
                    IsCommand = false
                });

                if (ConsoleLogs.Count > 600)
                {
                    ConsoleLogs.RemoveAt(0);
                }
            }
        }

        private void ExecuteConsoleCommand()
        {
            if (string.IsNullOrWhiteSpace(CommandInput)) return;

            var cmd = CommandInput.Trim();
            CommandInput = string.Empty;

            if (cmd.Equals("clear", StringComparison.OrdinalIgnoreCase))
            {
                ConsoleLogs.Clear();
                return;
            }

            if (!IsConnected || !_routerService.IsSshConnected)
            {
                ConsoleLogs.Add(new ConsoleLogEntry
                {
                    IsCommand = true,
                    PromptUser = PromptPrefix,
                    CommandText = cmd,
                    Color = Brush.Parse("#FFFFFF")
                });
                AddLog("[CẢNH BÁO] Chưa kết nối SSH. Vui lòng kết nối tới Router trước khi gửi lệnh.", Brush.Parse("#FFCC00"));
                return;
            }

            var stream = _routerService.SshShellStream;
            if (stream != null && stream.CanWrite)
            {
                // Write directly to Router SSH shell
                stream.WriteLine(cmd);
            }
            else
            {
                AddLog("[LỖI] Kênh giao tiếp ShellStream không phản hồi.", Brush.Parse("#FF4B4B"));
            }
        }

        private void ExecuteQuickCommand(string? cmd)
        {
            if (string.IsNullOrEmpty(cmd)) return;
            CommandInput = cmd;
            ExecuteConsoleCommand();
        }

        private async Task RunTestPingAsync()
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                PingResultText = "Chưa nhập Host IP";
                PingResultColor = Brush.Parse("#FF4B4B");
                return;
            }

            PingResultText = $"Đang ping {Host}...";
            PingResultColor = Brush.Parse("#00D2FF");

            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(Host, 2000);

                if (reply.Status == IPStatus.Success)
                {
                    PingResultText = $"{reply.RoundtripTime} ms ({Host}) - Phản hồi tốt";
                    PingResultColor = Brush.Parse("#00FF9D");
                }
                else
                {
                    PingResultText = $"{reply.Status} ({Host})";
                    PingResultColor = Brush.Parse("#FF4B4B");
                }
            }
            catch (Exception ex)
            {
                PingResultText = $"Lỗi: {ex.Message}";
                PingResultColor = Brush.Parse("#FF4B4B");
            }
        }

        private void LaunchExternalTerminal()
        {
            if (string.IsNullOrWhiteSpace(Host))
            {
                AddLog("[LỖI] Vui lòng nhập địa chỉ Gateway / Host IP trước khi mở Terminal ngoài.", Brush.Parse("#FF4B4B"));
                return;
            }

            try
            {
                _routerService.ConnectSshNative(Host, User, Port);
                AddLog($"[HỆ THỐNG] Đã mở cửa sổ SSH ngoài tới {User}@{Host}:{Port}.", Brush.Parse("#00D2FF"));
            }
            catch (Exception ex)
            {
                AddLog($"[LỖI MỞ TERMINAL] {ex.Message}", Brush.Parse("#FF4B4B"));
            }
        }

        private long _lastBytesRx = 0;
        private long _lastBytesTx = 0;
        private DateTime _lastPollTime = DateTime.Now;

        private async Task RouterTrafficLoopAsync(CancellationToken ct)
        {
            _lastBytesRx = 0;
            _lastBytesTx = 0;
            _lastPollTime = DateTime.Now;

            while (_routerService.IsSshConnected && !ct.IsCancellationRequested)
            {
                try
                {
                    // 1. Read WAN bytes
                    var (rx, tx) = await _routerService.GetRouterTrafficBytesAsync(WanInterface);

                    double dlSpeed = 0;
                    double ulSpeed = 0;

                    if (rx > 0 && tx > 0)
                    {
                        if (_lastBytesRx > 0 && _lastBytesTx > 0)
                        {
                            double elapsed = (DateTime.Now - _lastPollTime).TotalSeconds;
                            if (elapsed <= 0) elapsed = 1.0;

                            dlSpeed = Math.Max(0, ((rx - _lastBytesRx) * 8.0 / elapsed) / 1_000_000.0);
                            ulSpeed = Math.Max(0, ((tx - _lastBytesTx) * 8.0 / elapsed) / 1_000_000.0);
                        }

                        _lastBytesRx = rx;
                        _lastBytesTx = tx;
                        _lastPollTime = DateTime.Now;
                    }

                    // 2. Read CPU and RAM stats
                    var (cpuPercent, ramUsedMb, ramTotalMb) = await _routerService.GetRouterSystemStatsAsync();

                    Dispatcher.UIThread.Post(() =>
                    {
                        string dlStr = dlSpeed >= 1000 ? $"{(dlSpeed / 1000.0):F2} Gbps" : $"{dlSpeed:F1} Mbps";
                        string ulStr = ulSpeed >= 1000 ? $"{(ulSpeed / 1000.0):F2} Gbps" : $"{ulSpeed:F1} Mbps";
                        BandwidthSummaryText = $"Download: {dlStr} | Upload: {ulStr}";

                        if (cpuPercent > 0)
                        {
                            CpuUsageText = $"{cpuPercent:F1} %";
                            CpuUsageWidth = Math.Clamp(cpuPercent * 1.5, 4, 150);
                        }

                        if (ramTotalMb > 0)
                        {
                            RamUsageText = $"{ramUsedMb:F0} MB / {ramTotalMb:F0} MB";
                            RamUsageWidth = Math.Clamp((ramUsedMb / ramTotalMb) * 150.0, 4, 150);
                        }

                        // Shift and update chart bars
                        double barHeight = Math.Clamp((dlSpeed / 50.0) * 100.0 + 10.0, 10.0, 105.0);
                        if (ChartBarHeights.Count >= 10)
                        {
                            ChartBarHeights.RemoveAt(0);
                        }
                        ChartBarHeights.Add(barHeight);
                    });

                    await Task.Delay(1500, ct);
                }
                catch (OperationCanceledException) { break; }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Telemetry error: {ex.Message}");
                    await Task.Delay(2000, ct);
                }
            }
        }

        private static string StripAnsi(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return AnsiRegex.Replace(input, string.Empty);
        }

        private void AddLog(string text, IBrush color)
        {
            ConsoleLogs.Add(new ConsoleLogEntry
            {
                Text = text,
                Color = color,
                IsCommand = false
            });

            if (ConsoleLogs.Count > 600)
            {
                ConsoleLogs.RemoveAt(0);
            }
        }
    }
}
