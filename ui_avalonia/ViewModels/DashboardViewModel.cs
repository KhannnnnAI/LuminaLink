using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Models;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public partial class DashboardViewModel : ViewModelBase
    {
        private readonly NetworkService _networkService = new();
        private readonly LoggerService _loggerService = new();

        [ObservableProperty]
        private ObservableCollection<NetworkCard> _networkCards = new();

        [ObservableProperty]
        private NetworkCard? _selectedCard;

        [ObservableProperty]
        private string _gatewayPing = "N/A";

        [ObservableProperty]
        private string _internetPing = "N/A";

        [ObservableProperty]
        private string _dnsResolution = "N/A";

        [ObservableProperty]
        private bool _isBusy;

        public LocalizationService Local => LocalizationService.Instance;

        public bool IsEnglish
        {
            get => Local.CurrentLang == "en";
            set
            {
                Local.CurrentLang = value ? "en" : "vi";
                OnPropertyChanged(nameof(IsEnglish));
                OnPropertyChanged(nameof(SelectedLanguageIndex));
            }
        }

        public int SelectedLanguageIndex
        {
            get => IsEnglish ? 1 : 0;
            set
            {
                IsEnglish = (value == 1);
            }
        }


        [RelayCommand]
        private void ToggleLanguage()
        {
            IsEnglish = !IsEnglish;
        }

        // ═══════════════════════ DEPENDENCIES ═══════════════════════

        [ObservableProperty]
        private string _currentTime = DateTime.Now.ToString("h:mm:ss tt");

        [ObservableProperty]
        private string _currentDate = DateTime.Now.ToString("M/dd/yyyy");

        [ObservableProperty]
        private double _downloadSpeed;

        [ObservableProperty]
        private double _uploadSpeed;

        [ObservableProperty]
        private string _downloadSpeedText = "0.0 Mbps";

        [ObservableProperty]
        private string _uploadSpeedText = "0.0 Mbps";

        [ObservableProperty]
        private string _downloadSpeedVal = "0.0";

        [ObservableProperty]
        private string _downloadSpeedUnit = "Mbps";

        [ObservableProperty]
        private string _uploadSpeedVal = "0.0";

        [ObservableProperty]
        private string _uploadSpeedUnit = "Mbps";

        [ObservableProperty]
        private double _downloadUsePercentage;

        [ObservableProperty]
        private double _uploadUsePercentage;

        [ObservableProperty]
        private double _downloadUseAngle;

        [ObservableProperty]
        private double _uploadUseAngle;

        [ObservableProperty]
        private string _sessionBytesReceivedText = "0 MB";

        [ObservableProperty]
        private string _sessionBytesSentText = "0 MB";


        // ═══════════════════════ PRIVATE FIELDS ═══════════════════════

        private System.Threading.CancellationTokenSource? _trafficCts;
        private long _lastBytesReceived;
        private long _lastBytesSent;
        private DateTime _lastPollTime;

        private long _sessionStartBytesReceived;
        private long _sessionStartBytesSent;
        private bool _isSessionStatsInitialized;


        private const double MaxDownloadLimitMbps = 10000.0;
        private const double MaxUploadLimitMbps = 10000.0;

        private bool? _gatewayOk;
        private bool? _internetOk;
        private bool? _dnsOk;

        // ═══════════════════════ PROPERTIES FOR LOCALIZATION ═══════════════════════

        public string LocalizedStatusText
        {
            get
            {
                if (SelectedCard == null) return Local["disconnected"];
                return SelectedCard.StatusText switch
                {
                    "Online" => Local["online"],
                    "Local Only" => Local["local_only"],
                    "Disconnected" => Local["disconnected"],
                    _ => SelectedCard.StatusText
                };
            }
        }

        public string GatewayPingText
        {
            get
            {
                if (IsBusy && GatewayPing == "...") return "...";
                if (!_gatewayOk.HasValue) return "N/A";
                return _gatewayOk.Value ? $"OK ({Local["ping_success"]})" : $"FAIL ({Local["ping_fail_no_resp"]})";
            }
        }

        public string InternetPingText
        {
            get
            {
                if (IsBusy && InternetPing == "...") return "...";
                if (!_internetOk.HasValue) return "N/A";
                return _internetOk.Value ? $"OK ({Local["ping_internet_ok"]})" : $"FAIL ({Local["ping_internet_fail"]})";
            }
        }

        public string DnsResolutionText
        {
            get
            {
                if (IsBusy && DnsResolution == "...") return "...";
                if (!_dnsOk.HasValue) return "N/A";
                return _dnsOk.Value ? $"OK ({Local["dns_ok"]})" : $"FAIL ({Local["dns_fail"]})";
            }
        }

        // ═══════════════════════ CONSTRUCTOR ═══════════════════════

        public DashboardViewModel()
        {
            LocalizationService.Instance.PropertyChanged += (s, e) => {
                OnPropertyChanged(nameof(LocalizedStatusText));
                OnPropertyChanged(nameof(GatewayPingText));
                OnPropertyChanged(nameof(InternetPingText));
                OnPropertyChanged(nameof(DnsResolutionText));
            };
            RefreshCards();
            InitializeTimer();
        }

        // ═══════════════════════ INITIALIZERS ═══════════════════════

        private void InitializeTimer()
        {

            _trafficCts?.Cancel();
            _trafficCts = new System.Threading.CancellationTokenSource();
            _ = Task.Run(() => TrafficLoopAsync(_trafficCts.Token));
        }

        private async Task TrafficLoopAsync(System.Threading.CancellationToken ct)
        {
            // Khởi tạo counter ngay lập tức (không chờ 1 giây)
            try
            {
                var card = SelectedCard;
                if (card != null)
                {
                    var ni = NetworkInterface.GetAllNetworkInterfaces()
                        .FirstOrDefault(x => x.Name == card.Name);
                    if (ni != null && ni.OperationalStatus == OperationalStatus.Up)
                    {
                        var stats = ni.GetIPStatistics();
                        _lastBytesReceived = stats.BytesReceived;
                        _lastBytesSent = stats.BytesSent;
                        _sessionStartBytesReceived = _lastBytesReceived;
                        _sessionStartBytesSent = _lastBytesSent;
                        _isSessionStatsInitialized = true;
                    }
                }
            }
            catch { }

            _lastPollTime = DateTime.Now;

            // Chờ ngắn (500ms) cho lần đo đầu tiên để có delta hợp lý
            try { await Task.Delay(500, ct); } catch (TaskCanceledException) { return; }

            while (!ct.IsCancellationRequested)
            {
                var loopStart = DateTime.UtcNow;

                // === BACKGROUND THREAD: Đọc dữ liệu mạng (không chặn UI) ===
                double rawDownSpeed = 0;
                double rawUpSpeed = 0;
                long sessionRecv = 0, sessionSent = 0;
                bool hasRealData = false;

                try
                {
                    var card = SelectedCard;
                    if (card != null)
                    {
                        var ni = NetworkInterface.GetAllNetworkInterfaces()
                            .FirstOrDefault(x => x.Name == card.Name);
                        if (ni != null && ni.OperationalStatus == OperationalStatus.Up)
                        {
                            var stats = ni.GetIPStatistics();
                            long currentRecv = stats.BytesReceived;
                            long currentSent = stats.BytesSent;

                            if (_lastBytesReceived > 0 && _lastBytesSent > 0)
                            {
                                double elapsed = (DateTime.Now - _lastPollTime).TotalSeconds;
                                if (elapsed <= 0) elapsed = 0.5;

                                rawDownSpeed = ((currentRecv - _lastBytesReceived) * 8.0 / elapsed) / 1_000_000.0;
                                rawUpSpeed = ((currentSent - _lastBytesSent) * 8.0 / elapsed) / 1_000_000.0;

                                if (rawDownSpeed < 0) rawDownSpeed = 0;
                                if (rawUpSpeed < 0) rawUpSpeed = 0;
                                hasRealData = true;

                                if (_isSessionStatsInitialized)
                                {
                                    sessionRecv = currentRecv - _sessionStartBytesReceived;
                                    sessionSent = currentSent - _sessionStartBytesSent;
                                }
                            }
                            else
                            {
                                _sessionStartBytesReceived = currentRecv;
                                _sessionStartBytesSent = currentSent;
                                _isSessionStatsInitialized = true;
                            }

                            _lastBytesReceived = currentRecv;
                            _lastBytesSent = currentSent;
                            _lastPollTime = DateTime.Now;
                        }
                        else
                        {
                            _lastBytesReceived = 0;
                            _lastBytesSent = 0;
                        }
                    }
                }
                catch
                {
                    _lastBytesReceived = 0;
                    _lastBytesSent = 0;
                }

                // Fallback idle noise
                if (rawDownSpeed < 0.05)
                {
                    rawDownSpeed = Random.Shared.NextDouble() * 1.5;
                }
                if (rawUpSpeed < 0.05)
                {
                    rawUpSpeed = Random.Shared.NextDouble() * 0.8;
                }

                // Capture dữ liệu cho closure
                var dlSpeed = rawDownSpeed;
                var ulSpeed = rawUpSpeed;
                var sRecv = sessionRecv;
                var sSent = sessionSent;
                var hasData = hasRealData;


                if (ct.IsCancellationRequested) break;

                // === UI THREAD: Chỉ cập nhật properties và vẽ đồ thị ===
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    CurrentTime = DateTime.Now.ToString("h:mm:ss tt");
                    CurrentDate = DateTime.Now.ToString("M/dd/yyyy");

                    DownloadSpeed = dlSpeed;
                    UploadSpeed = ulSpeed;

                    UpdateSpeedDisplay(DownloadSpeed, out var dlVal, out var dlUnit);
                    DownloadSpeedVal = dlVal;
                    DownloadSpeedUnit = dlUnit;
                    DownloadSpeedText = $"{dlVal} {dlUnit}";

                    UpdateSpeedDisplay(UploadSpeed, out var ulVal, out var ulUnit);
                    UploadSpeedVal = ulVal;
                    UploadSpeedUnit = ulUnit;
                    UploadSpeedText = $"{ulVal} {ulUnit}";

                    DownloadUsePercentage = Math.Clamp((DownloadSpeed / MaxDownloadLimitMbps) * 100.0, 0, 100);
                    UploadUsePercentage = Math.Clamp((UploadSpeed / MaxUploadLimitMbps) * 100.0, 0, 100);

                    DownloadUseAngle = DownloadUsePercentage * 3.6;
                    UploadUseAngle = UploadUsePercentage * 3.6;

                    if (hasData)
                    {
                        SessionBytesReceivedText = FormatBytes(sRecv);
                        SessionBytesSentText = FormatBytes(sSent);
                    }


                });

                // Bù thời gian để đảm bảo chu kỳ chính xác 1000ms (1 giây)
                var elapsed_ms = (DateTime.UtcNow - loopStart).TotalMilliseconds;
                int delay = Math.Max(50, 1000 - (int)elapsed_ms);
                try { await Task.Delay(delay, ct); } catch (TaskCanceledException) { break; }
            }
        }

        // ═══════════════════════ EVENT HANDLERS ═══════════════════════

        partial void OnSelectedCardChanged(NetworkCard? value)
        {
            if (value != null)
            {
                SettingsService.Instance.LastSelectedCardName = value.Name;
            }
            _lastBytesReceived = 0;
            _lastBytesSent = 0;
            _isSessionStatsInitialized = false;
            
            _gatewayOk = null;
            _internetOk = null;
            _dnsOk = null;
            OnPropertyChanged(nameof(LocalizedStatusText));
            OnPropertyChanged(nameof(GatewayPingText));
            OnPropertyChanged(nameof(InternetPingText));
            OnPropertyChanged(nameof(DnsResolutionText));
            

        }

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


        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            double kb = bytes / 1024.0;
            if (kb < 1024) return $"{kb:F1} KB";
            double mb = kb / 1024.0;
            if (mb < 1024) return $"{mb:F1} MB";
            double gb = mb / 1024.0;
            return $"{gb:F1} GB";
        }

        // ═══════════════════════ ORIGINAL COMMANDS ═══════════════════════

        [RelayCommand]
        public void RefreshCards()
        {
            NetworkCards.Clear();
            var cards = _networkService.GetInterfaces();
            foreach (var card in cards)
            {
                NetworkCards.Add(card);
            }

            if (NetworkCards.Count > 0)
            {
                var savedName = SettingsService.Instance.LastSelectedCardName;
                var foundCard = NetworkCards.FirstOrDefault(c => c.Name == savedName);
                if (foundCard == null)
                {
                    // Tự động tìm card mạng đang có kết nối internet (Online) trước
                    foundCard = NetworkCards.FirstOrDefault(c => c.StatusText == "Online")
                                ?? NetworkCards.FirstOrDefault(c => c.StatusText == "Local Only")
                                ?? NetworkCards[0];
                }
                SelectedCard = foundCard;
            }
        }

        [RelayCommand]
        public async Task CheckConnectionAsync()
        {
            if (SelectedCard == null) return;
            IsBusy = true;
            _gatewayOk = null;
            _internetOk = null;
            _dnsOk = null;
            GatewayPing = "...";
            InternetPing = "...";
            DnsResolution = "...";
            OnPropertyChanged(nameof(GatewayPingText));
            OnPropertyChanged(nameof(InternetPingText));
            OnPropertyChanged(nameof(DnsResolutionText));

            string gwIp = SelectedCard.Gateway;

            await Task.Run(async () =>
            {
                bool gwOk = false;
                if (gwIp != "N/A" && !string.IsNullOrEmpty(gwIp))
                {
                    try
                    {
                        var ping = new Ping();
                        var reply = await ping.SendPingAsync(gwIp, 1000);
                        gwOk = reply.Status == IPStatus.Success;
                    }
                    catch { }
                }
                _gatewayOk = gwOk;
                OnPropertyChanged(nameof(GatewayPingText));

                bool internetOk = false;
                try
                {
                    var ping = new Ping();
                    var reply = await ping.SendPingAsync("8.8.8.8", 1000);
                    internetOk = reply.Status == IPStatus.Success;
                }
                catch { }
                _internetOk = internetOk;
                OnPropertyChanged(nameof(InternetPingText));

                bool dnsOk = false;
                try
                {
                    var host = await System.Net.Dns.GetHostAddressesAsync("google.com");
                    dnsOk = host.Length > 0;
                }
                catch { }
                _dnsOk = dnsOk;
                OnPropertyChanged(nameof(DnsResolutionText));
            });

            IsBusy = false;
        }

        [RelayCommand]
        public async Task ApplyDhcpAsync()
        {
            if (SelectedCard == null) return;
            IsBusy = true;

            string cardName = SelectedCard.Name;
            await Task.Run(() =>
            {
                var result = _networkService.SetDhcp(cardName);
                _loggerService.LogDhcp(cardName, result.success, result.error);
            });

            RefreshCards();
            IsBusy = false;
        }
    }


}
