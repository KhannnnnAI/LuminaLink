using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input.Platform;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Models;
using ui_avalonia.Services;

namespace ui_avalonia.ViewModels
{
    public class ChannelUsageItem : ViewModelBase
    {
        public int Channel { get; set; }
        public int Count { get; set; }
        public double BarHeight => Math.Min(Count * 25.0, 150.0); // 25px mỗi AP, tối đa 150px
        public string TooltipText => $"Kênh {Channel}: {Count} mạng Wi-Fi";
    }

    public partial class WifiManagerViewModel : ViewModelBase
    {
        private readonly NetworkService _networkService = new();
        private readonly RouterService _routerService = new();
        private readonly WifiAnalyzerService _wifiAnalyzerService = new();

        [ObservableProperty]
        private ObservableCollection<NetworkCard> _networkCards = new();

        [ObservableProperty]
        private NetworkCard? _selectedCard;

        [ObservableProperty]
        private string _gatewayIp = "N/A";

        [ObservableProperty]
        private int _webProtocolIndex = 0; // 0 = http, 1 = https

        public string WebProtocol
        {
            get => WebProtocolIndex == 1 ? "https" : "http";
            set => WebProtocolIndex = value == "https" ? 1 : 0;
        }

        [ObservableProperty]
        private string _webPort = string.Empty;

        public string RouterWebUrl
        {
            get
            {
                if (GatewayIp == "N/A" || string.IsNullOrEmpty(GatewayIp)) return string.Empty;
                string portStr = string.IsNullOrEmpty(WebPort) ? "" : $":{WebPort}";
                return $"{WebProtocol}://{GatewayIp}{portStr}";
            }
        }

        [RelayCommand]
        private async Task Reload()
        {
            var ip = GatewayIp;
            if (string.IsNullOrEmpty(ip) || ip == "N/A") return;
            
            GatewayIp = "";
            await Task.Delay(10);
            GatewayIp = ip;
        }

        [ObservableProperty]
        private string _webUsername = string.Empty;

        [ObservableProperty]
        private string _webPassword = string.Empty;

        [ObservableProperty]
        private bool _rememberMe;

        [ObservableProperty]
        private bool _tryWebAutoLogin;

        [ObservableProperty]
        private string _copyStatus = string.Empty;

        [ObservableProperty]
        private string _statusMessage = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        // Wifi Analyzer
        [ObservableProperty]
        private ObservableCollection<WifiNetwork> _surroundingWifiNetworks = new();

        [ObservableProperty]
        private string _currentConnectedSsid = "N/A";

        [ObservableProperty]
        private int _currentConnectedChannel;

        [ObservableProperty]
        private string _recommendationText = string.Empty;

        [ObservableProperty]
        private string _scanStatusText = string.Empty;

        [ObservableProperty]
        private bool _isScanning;

        [ObservableProperty]
        private ObservableCollection<ChannelUsageItem> _channelUsagePoints2G = new();

        [ObservableProperty]
        private ObservableCollection<ChannelUsageItem> _channelUsagePoints5G = new();

        public LocalizationService Local => LocalizationService.Instance;

        public WifiManagerViewModel()
        {
            ScanStatusText = Local["wifi_web_scan_status_idle"];
            RefreshCards();
            LoadSavedConfig();
        }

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
                var savedCardName = SettingsService.Instance.LastSelectedCardName;
                var foundCard = NetworkCards.FirstOrDefault(c => c.Name == savedCardName);
                SelectedCard = foundCard ?? NetworkCards[0];
            }
        }

        partial void OnSelectedCardChanged(NetworkCard? value)
        {
            if (value != null)
            {
                GatewayIp = value.Gateway != "N/A" ? value.Gateway : "192.168.1.1";
                SettingsService.Instance.LastSelectedCardName = value.Name;
            }
            else
            {
                GatewayIp = "192.168.1.1";
            }
            OnPropertyChanged(nameof(RouterWebUrl));
        }

        private void LoadSavedConfig()
        {
            var config = _routerService.LoadWebConfig();
            if (config.RememberMe)
            {
                WebProtocol = config.WebProtocol;
                WebPort = config.WebPort;
                WebUsername = config.WebUsername;
                WebPassword = config.WebPassword;
                RememberMe = config.RememberMe;
            }
        }

        [RelayCommand]
        public void SaveConfig()
        {
            var config = new RouterWebConfig
            {
                GatewayIp = GatewayIp,
                WebProtocol = WebProtocol,
                WebPort = WebPort,
                WebUsername = WebUsername,
                WebPassword = WebPassword,
                RememberMe = RememberMe
            };
            _routerService.SaveWebConfig(config);
        }

        [RelayCommand]
        public void OpenWebPage()
        {
            if (RememberMe)
            {
                SaveConfig();
            }
            _routerService.OpenWebInterface(GatewayIp, WebProtocol, WebPort, WebUsername, WebPassword, TryWebAutoLogin);
        }

        // ═══════════════════════ Clipboard Copy Commands ═══════════════════════

        [RelayCommand]
        public async Task CopyUsernameAsync()
        {
            if (string.IsNullOrEmpty(WebUsername)) return;
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var clipboard = desktop.MainWindow?.Clipboard;
                if (clipboard != null)
                {
                    await clipboard.SetTextAsync(WebUsername);
                    TriggerCopyIndicator(Local["wifi_web_copy_user"]);
                }
            }
        }

        [RelayCommand]
        public async Task CopyPasswordAsync()
        {
            if (string.IsNullOrEmpty(WebPassword)) return;
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var clipboard = desktop.MainWindow?.Clipboard;
                if (clipboard != null)
                {
                    await clipboard.SetTextAsync(WebPassword);
                    TriggerCopyIndicator(Local["wifi_web_copy_pass"]);
                }
            }
        }

        private void TriggerCopyIndicator(string label)
        {
            CopyStatus = $"{label} -> {Local["wifi_web_status_copied"]}";
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            timer.Tick += (s, e) =>
            {
                CopyStatus = string.Empty;
                timer.Stop();
            };
            timer.Start();
        }

        // ═══════════════════════ Wi-Fi Analyzer Commands ═══════════════════════

        [RelayCommand]
        public async Task ScanWifiAsync()
        {
            if (IsScanning) return;

            IsScanning = true;
            ScanStatusText = Local["wifi_web_scan_status_scanning"];
            SurroundingWifiNetworks.Clear();
            RecommendationText = string.Empty;
            ChannelUsagePoints2G.Clear();
            ChannelUsagePoints5G.Clear();

            try
            {
                // 1. Quét card đang kết nối để tìm SSID & Kênh phát hiện tại
                var (ssid, channel) = await _wifiAnalyzerService.GetCurrentConnectedInterfaceInfoAsync();
                CurrentConnectedSsid = ssid;
                CurrentConnectedChannel = channel;

                // 2. Quét các mạng xung quanh
                var networks = await _wifiAnalyzerService.ScanSurroundingWifiAsync();
                foreach (var net in networks)
                {
                    SurroundingWifiNetworks.Add(net);
                }

                // 3. Phân tích tối ưu kênh
                var (rec, usageCounts) = _wifiAnalyzerService.AnalyzeChannels(networks, CurrentConnectedChannel, CurrentConnectedSsid);
                RecommendationText = rec;

                // 4. Biểu diễn đồ thị mật độ kênh
                // Băng tần 2.4GHz
                for (int i = 1; i <= 13; i++)
                {
                    int count = usageCounts.ContainsKey(i) ? usageCounts[i] : 0;
                    ChannelUsagePoints2G.Add(new ChannelUsageItem { Channel = i, Count = count });
                }

                // Băng tần 5GHz (chỉ các kênh phổ thông đã được đếm)
                int[] common5g = { 36, 40, 44, 48, 149, 153, 157, 161, 165 };
                foreach (var ch in common5g)
                {
                    int count = usageCounts.ContainsKey(ch) ? usageCounts[ch] : 0;
                    ChannelUsagePoints5G.Add(new ChannelUsageItem { Channel = ch, Count = count });
                }

                ScanStatusText = $"{Local["wifi_web_scan_status_done"]} ({SurroundingWifiNetworks.Count} networks found)";
            }
            catch (Exception ex)
            {
                ScanStatusText = $"Lỗi khi quét: {ex.Message}";
            }
            finally
            {
                IsScanning = false;
            }
        }
    }
}
