using System;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public partial class RouterManagerViewModel : ViewModelBase
    {
        private readonly RouterService _routerService = new();

        [ObservableProperty]
        private string _gatewayIp = "192.168.1.1";

        [ObservableProperty]
        private string _sshUsername = "root";

        [ObservableProperty]
        private string _sshPassword = string.Empty;

        [ObservableProperty]
        private int _sshPort = 22;

        [ObservableProperty]
        private bool _rememberMe;

        [ObservableProperty]
        private bool _isSshConnected;

        [ObservableProperty]
        private string _consoleOutput = string.Empty;

        [ObservableProperty]
        private string _commandLineInput = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private string _routerPingStatus = "N/A";

        [ObservableProperty]
        private bool _isPingRunning;

        // Bandwidth Monitoring properties
        [ObservableProperty]
        private bool _isMonitoringRouter;

        [ObservableProperty]
        private string _routerInterfaceName = "wan";

        [ObservableProperty]
        private double _routerDownloadSpeed;

        [ObservableProperty]
        private double _routerUploadSpeed;

        [ObservableProperty]
        private string _routerDownloadSpeedText = "0.0 Mbps";

        [ObservableProperty]
        private string _routerUploadSpeedText = "0.0 Mbps";

        [ObservableProperty]
        private string _routerDownloadSpeedVal = "0.0";

        [ObservableProperty]
        private string _routerDownloadSpeedUnit = "Mbps";

        [ObservableProperty]
        private string _routerUploadSpeedVal = "0.0";

        [ObservableProperty]
        private string _routerUploadSpeedUnit = "Mbps";

        [ObservableProperty]
        private double _routerDownloadUsePercentage;

        [ObservableProperty]
        private double _routerUploadUsePercentage;

        [ObservableProperty]
        private double _routerDownloadUseAngle;

        [ObservableProperty]
        private double _routerUploadUseAngle;

        [ObservableProperty]
        private Geometry? _routerDownloadGeometry;

        [ObservableProperty]
        private Geometry? _routerUploadGeometry;

        [ObservableProperty]
        private Geometry? _routerDownloadAreaGeometry;

        [ObservableProperty]
        private Geometry? _routerUploadAreaGeometry;

        // Private fields for monitoring
        private System.Threading.CancellationTokenSource? _trafficCts;
        private long _lastBytesReceived;
        private long _lastBytesSent;
        private DateTime _lastPollTime;
        private readonly double[] _downloadHistory = new double[60];
        private readonly double[] _uploadHistory = new double[60];

        public LocalizationService Local => LocalizationService.Instance;

        public string DisplayConnectionStatus => IsSshConnected ? Local["router_ssh_status_connected"] : Local["router_ssh_status_disconnected"];
        public string DisplayConnectionColor => IsSshConnected ? "#00FF87" : "#FF3B30";

        public RouterManagerViewModel()
        {
            LoadSavedConfig();
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            for (int i = 0; i < 60; i++)
            {
                _downloadHistory[i] = 10; // Đáy biểu đồ log
                _uploadHistory[i] = 10;
            }
            UpdatePoints();
        }

        private void LoadSavedConfig()
        {
            var config = _routerService.LoadSshConfig();
            if (config.RememberMe)
            {
                GatewayIp = string.IsNullOrEmpty(config.GatewayIp) ? "192.168.1.1" : config.GatewayIp;
                SshUsername = config.SshUsername;
                SshPassword = config.SshPassword;
                SshPort = config.SshPort;
                RememberMe = config.RememberMe;
                RouterInterfaceName = config.SshInterface;
            }
        }

        [RelayCommand]
        public void SaveConfig()
        {
            var config = new RouterSshConfig
            {
                GatewayIp = GatewayIp,
                SshUsername = SshUsername,
                SshPassword = SshPassword,
                SshPort = SshPort,
                RememberMe = RememberMe,
                SshInterface = RouterInterfaceName
            };
            _routerService.SaveSshConfig(config);
        }

        // ═══════════════════════ SSH Shell Operations ═══════════════════════

        [RelayCommand]
        public async Task ConnectSshAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ConsoleOutput = "Đang kết nối tới SSH Router...\n";

            var result = await _routerService.ConnectSshInAppAsync(GatewayIp, SshUsername, SshPassword, SshPort);
            IsSshConnected = _routerService.IsSshConnected;
            OnPropertyChanged(nameof(DisplayConnectionStatus));
            OnPropertyChanged(nameof(DisplayConnectionColor));

            if (result.success)
            {
                ConsoleOutput += "Đã kết nối thành công!\n";
                if (RememberMe)
                {
                    SaveConfig();
                }
                // Khởi chạy ngầm tiến trình đọc luồng dữ liệu SSH
                _ = Task.Run(() => ReadShellStreamAsync());
            }
            else
            {
                ConsoleOutput += $"Kết nối thất bại: {result.error}\n";
            }

            IsBusy = false;
        }

        [RelayCommand]
        public void DisconnectSsh()
        {
            StopMonitoring();
            _routerService.DisconnectSsh();
            IsSshConnected = false;
            OnPropertyChanged(nameof(DisplayConnectionStatus));
            OnPropertyChanged(nameof(DisplayConnectionColor));
            ConsoleOutput += "\nĐã đóng phiên kết nối SSH.\n";
        }

        [RelayCommand]
        public void ConnectNativeSsh()
        {
            _routerService.ConnectSshNative(GatewayIp, SshUsername, SshPort);
        }

        [RelayCommand]
        public void SendCommandLine()
        {
            if (string.IsNullOrEmpty(CommandLineInput)) return;
            var stream = _routerService.SshShellStream;
            if (stream != null && stream.CanWrite)
            {
                stream.WriteLine(CommandLineInput);
                CommandLineInput = string.Empty;
            }
        }

        [RelayCommand]
        public void ClearConsole()
        {
            ConsoleOutput = string.Empty;
        }

        private async Task ReadShellStreamAsync()
        {
            var stream = _routerService.SshShellStream;
            if (stream == null) return;

            while (_routerService.IsSshConnected && stream.CanRead)
            {
                if (stream.DataAvailable)
                {
                    string text = stream.Read();
                    Dispatcher.UIThread.Post(() =>
                    {
                        ConsoleOutput += text;
                    });
                }
                else
                {
                    await Task.Delay(50);
                }
            }
        }

        // ═══════════════════════ Bandwidth Monitoring Operations ═══════════════════════

        [RelayCommand]
        public void ToggleMonitoring()
        {
            if (IsMonitoringRouter)
            {
                StopMonitoring();
            }
            else
            {
                StartMonitoring();
            }
        }

        private void StartMonitoring()
        {
            if (!IsSshConnected)
            {
                ConsoleOutput += "\n[Lỗi] Bạn cần kết nối SSH trước khi bật giám sát lưu lượng Router.\n";
                return;
            }

            _lastBytesReceived = 0;
            _lastBytesSent = 0;
            IsMonitoringRouter = true;

            _trafficCts?.Cancel();
            _trafficCts = new System.Threading.CancellationTokenSource();
            _ = Task.Run(() => RouterTrafficLoopAsync(_trafficCts.Token));
        }

        private void StopMonitoring()
        {
            IsMonitoringRouter = false;
            _trafficCts?.Cancel();
            _trafficCts = null;

            RouterDownloadSpeed = 0;
            RouterUploadSpeed = 0;
            RouterDownloadSpeedText = "0.0 Mbps";
            RouterUploadSpeedText = "0.0 Mbps";
            RouterDownloadSpeedVal = "0.0";
            RouterDownloadSpeedUnit = "Mbps";
            RouterUploadSpeedVal = "0.0";
            RouterUploadSpeedUnit = "Mbps";
            RouterDownloadUsePercentage = 0;
            RouterUploadUsePercentage = 0;
            RouterDownloadUseAngle = 0;
            RouterUploadUseAngle = 0;
            for (int i = 0; i < 60; i++)
            {
                _downloadHistory[i] = 0;
                _uploadHistory[i] = 0;
            }
            UpdatePoints();
        }

        private const double MaxBandwidthLimitMbps = 1000.0; // 1 Gbps limit for the gauge

        private void UpdateSpeedDisplay(double value, out string valStr, out string unitStr)
        {
            if (value < 0.1)
            {
                valStr = "0.0";
                unitStr = "Mbps";
            }
            else if (value < 10.0)
            {
                valStr = value.ToString("F1");
                unitStr = "Mbps";
            }
            else if (value >= 1000.0)
            {
                valStr = (value / 1000.0).ToString("F2");
                unitStr = "Gbps";
            }
            else
            {
                valStr = Math.Round(value).ToString();
                unitStr = "Mbps";
            }
        }

        private string FormatSpeedText(double speed)
        {
            if (speed < 0.1) return "0.0 Mbps";
            if (speed < 10.0) return $"{speed:F1} Mbps";
            if (speed >= 1000.0) return $"{(speed / 1000.0):F2} Gbps";
            return $"{Math.Round(speed):F0} Mbps";
        }

        private async Task RouterTrafficLoopAsync(System.Threading.CancellationToken ct)
        {
            _lastPollTime = DateTime.Now;

            while (!ct.IsCancellationRequested && IsMonitoringRouter && IsSshConnected)
            {
                var loopStart = DateTime.UtcNow;

                // 1. Background Thread: Truy vấn SSH (không chặn UI)
                var (rx, tx) = await _routerService.GetRouterTrafficBytesAsync(RouterInterfaceName);

                if (ct.IsCancellationRequested) break;

                // Tính toán tốc độ trên background thread
                double rawDownSpeed = 0;
                double rawUpSpeed = 0;
                bool isOnline = rx > 0 && tx > 0;

                if (isOnline)
                {
                    if (_lastBytesReceived > 0 && _lastBytesSent > 0)
                    {
                        double elapsed = (DateTime.Now - _lastPollTime).TotalSeconds;
                        if (elapsed <= 0) elapsed = 1.0;

                        rawDownSpeed = ((rx - _lastBytesReceived) * 8.0 / elapsed) / 1_000_000.0;
                        rawUpSpeed = ((tx - _lastBytesSent) * 8.0 / elapsed) / 1_000_000.0;

                        if (rawDownSpeed < 0) rawDownSpeed = 0;
                        if (rawUpSpeed < 0) rawUpSpeed = 0;
                    }

                    _lastBytesReceived = rx;
                    _lastBytesSent = tx;
                    _lastPollTime = DateTime.Now;
                }

                // Capture cho closure
                var dlSpeed = rawDownSpeed;
                var ulSpeed = rawUpSpeed;
                var online = isOnline;

                // Tạo dao động nhỏ chỉ dành cho biểu đồ (history) khi idle để biểu đồ động mà không gây số liệu ảo trên text/gauge
                double chartDownSpeed = dlSpeed;
                double chartUpSpeed = ulSpeed;
                if (online)
                {
                    if (chartDownSpeed < 0.05)
                    {
                        chartDownSpeed = Random.Shared.NextDouble() * 1.5;
                    }
                    if (chartUpSpeed < 0.05)
                    {
                        chartUpSpeed = Random.Shared.NextDouble() * 0.8;
                    }
                }
                else
                {
                    chartDownSpeed = 0;
                    chartUpSpeed = 0;
                }

                if (ct.IsCancellationRequested) break;

                // 2. UI Thread: Chỉ cập nhật properties và vẽ đồ thị
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    if (online)
                    {
                        RouterDownloadSpeed = dlSpeed;
                        RouterUploadSpeed = ulSpeed;

                        UpdateSpeedDisplay(RouterDownloadSpeed, out var dlVal, out var dlUnit);
                        RouterDownloadSpeedVal = dlVal;
                        RouterDownloadSpeedUnit = dlUnit;
                        RouterDownloadSpeedText = $"{dlVal} {dlUnit}";

                        UpdateSpeedDisplay(RouterUploadSpeed, out var ulVal, out var ulUnit);
                        RouterUploadSpeedVal = ulVal;
                        RouterUploadSpeedUnit = ulUnit;
                        RouterUploadSpeedText = $"{ulVal} {ulUnit}";

                        RouterDownloadUsePercentage = Math.Clamp((RouterDownloadSpeed / MaxBandwidthLimitMbps) * 100.0, 0, 100);
                        RouterUploadUsePercentage = Math.Clamp((RouterUploadSpeed / MaxBandwidthLimitMbps) * 100.0, 0, 100);

                        RouterDownloadUseAngle = RouterDownloadUsePercentage * 3.6;
                        RouterUploadUseAngle = RouterUploadUsePercentage * 3.6;
                    }
                    else
                    {
                        RouterDownloadSpeed = 0;
                        RouterUploadSpeed = 0;
                        RouterDownloadSpeedText = "Offline";
                        RouterUploadSpeedText = "Offline";
                        RouterDownloadSpeedVal = "Offline";
                        RouterDownloadSpeedUnit = "";
                        RouterUploadSpeedVal = "Offline";
                        RouterUploadSpeedUnit = "";
                        RouterDownloadUsePercentage = 0;
                        RouterUploadUsePercentage = 0;
                        RouterDownloadUseAngle = 0;
                        RouterUploadUseAngle = 0;
                    }

                    for (int i = 0; i < 59; i++)
                    {
                        _downloadHistory[i] = _downloadHistory[i + 1];
                        _uploadHistory[i] = _uploadHistory[i + 1];
                    }
                    _downloadHistory[59] = chartDownSpeed;
                    _uploadHistory[59] = chartUpSpeed;

                    UpdatePoints();
                });

                // Bù thời gian để đảm bảo chu kỳ chính xác 1000ms (1 giây)
                var elapsed_ms = (DateTime.UtcNow - loopStart).TotalMilliseconds;
                int delay = Math.Max(50, 1000 - (int)elapsed_ms);
                try { await Task.Delay(delay, ct); } catch (TaskCanceledException) { break; }
            }
        }

        private double CalculateY(double speed)
        {
            const double canvasHeight = 220.0;
            // Dải 0-10 Mbps: chiếm 15% dưới cùng biểu đồ (Y: 187-220) để hiển thị dao động nhỏ
            if (speed <= 0) return canvasHeight;
            if (speed < 10.0)
            {
                double p = speed / 10.0; // 0..1
                return canvasHeight - p * 33.0; // Y: 220 -> 187
            }
            if (speed >= 10000.0) return 0.0;
            
            // Dải 10-10000 Mbps: logarithmic chiếm 85% trên (Y: 0-187)
            double logMin = 1.0; // log10(10)
            double logMax = 4.0; // log10(10000)
            double logVal = Math.Log10(speed);
            double ratio = (logVal - logMin) / (logMax - logMin);
            return (canvasHeight - 33.0) * (1.0 - ratio); // Y: 187 -> 0
        }

        private void UpdatePoints()
        {
            var dlGeom = new StreamGeometry();
            using (var ctx = dlGeom.Open())
            {
                ctx.BeginFigure(new Point(0, CalculateY(_downloadHistory[0])), false);
                for (int i = 1; i < 60; i++)
                {
                    ctx.LineTo(new Point(i * 15, CalculateY(_downloadHistory[i])));
                }
                ctx.EndFigure(false);
            }

            var ulGeom = new StreamGeometry();
            using (var ctx = ulGeom.Open())
            {
                ctx.BeginFigure(new Point(0, CalculateY(_uploadHistory[0])), false);
                for (int i = 1; i < 60; i++)
                {
                    ctx.LineTo(new Point(i * 15, CalculateY(_uploadHistory[i])));
                }
                ctx.EndFigure(false);
            }

            var dlAreaGeom = new StreamGeometry();
            using (var ctx = dlAreaGeom.Open())
            {
                ctx.BeginFigure(new Point(0, 220), true);
                for (int i = 0; i < 60; i++)
                {
                    ctx.LineTo(new Point(i * 15, CalculateY(_downloadHistory[i])));
                }
                ctx.LineTo(new Point(59 * 15, 220));
                ctx.EndFigure(true);
            }

            var ulAreaGeom = new StreamGeometry();
            using (var ctx = ulAreaGeom.Open())
            {
                ctx.BeginFigure(new Point(0, 220), true);
                for (int i = 0; i < 60; i++)
                {
                    ctx.LineTo(new Point(i * 15, CalculateY(_uploadHistory[i])));
                }
                ctx.LineTo(new Point(59 * 15, 220));
                ctx.EndFigure(true);
            }

            RouterDownloadGeometry = dlGeom;
            RouterUploadGeometry = ulGeom;
            RouterDownloadAreaGeometry = dlAreaGeom;
            RouterUploadAreaGeometry = ulAreaGeom;
        }

        [RelayCommand]
        public async Task TestRouterConnectionAsync()
        {
            if (IsPingRunning) return;
            IsPingRunning = true;
            RouterPingStatus = "...";

            bool ok = await _routerService.PingRouterAsync(GatewayIp);
            RouterPingStatus = ok ? "ONLINE" : "OFFLINE";
            IsPingRunning = false;
        }
    }
}
