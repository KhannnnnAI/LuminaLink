using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Services;
using Avalonia.Threading;
using Avalonia.Media;
using System.Linq;

namespace ui_avalonia.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ViewModelBase _currentPage = null!;

        [ObservableProperty] private IBrush _globalStatusColor = Brush.Parse("#00FF87");
        [ObservableProperty] private string _globalStatusText = "Kết nối sẵn sàng (Connected)";
        [ObservableProperty] private string _globalActiveCardName = "N/A";

        public DashboardViewModel Dashboard { get; } = new();
        public IpChangerViewModel IpChanger { get; } = new();
        public DnsManagerViewModel DnsManager { get; } = new();
        public ProfileManagerViewModel ProfileManager { get; } = new();
        public SchedulerViewModel Scheduler { get; } = new();
        public ToolsViewModel Tools { get; } = new();
        public HistorySettingsViewModel HistorySettings { get; } = new();
        public DnsBenchmarkViewModel DnsBenchmark { get; } = new();
        public RouterManagerViewModel RouterManager { get; } = new();
        public RouterSshViewModel RouterSsh { get; } = new();
        public WifiManagerViewModel WifiManager { get; } = new();

        public Services.LocalizationService Local => Services.LocalizationService.Instance;

        public bool IsDashboardActive => CurrentPage == Dashboard;
        public bool IsIpChangerActive => CurrentPage == IpChanger;
        public bool IsDnsManagerActive => CurrentPage == DnsManager;
        public bool IsDnsBenchmarkActive => CurrentPage == DnsBenchmark;
        public bool IsProfileManagerActive => CurrentPage == ProfileManager;
        public bool IsSchedulerActive => CurrentPage == Scheduler;
        public bool IsToolsActive => CurrentPage == Tools;
        public bool IsHistorySettingsActive => CurrentPage == HistorySettings;
        public bool IsRouterManagerActive => CurrentPage == RouterManager;
        public bool IsRouterSshActive => CurrentPage == RouterSsh;
        public bool IsWifiManagerActive => CurrentPage == WifiManager;
        public bool IsGlobalFooterVisible => CurrentPage != RouterSsh && CurrentPage != Scheduler;

        partial void OnCurrentPageChanged(ViewModelBase value)
        {
            OnPropertyChanged(nameof(IsDashboardActive));
            OnPropertyChanged(nameof(IsIpChangerActive));
            OnPropertyChanged(nameof(IsDnsManagerActive));
            OnPropertyChanged(nameof(IsDnsBenchmarkActive));
            OnPropertyChanged(nameof(IsProfileManagerActive));
            OnPropertyChanged(nameof(IsSchedulerActive));
            OnPropertyChanged(nameof(IsToolsActive));
            OnPropertyChanged(nameof(IsHistorySettingsActive));
            OnPropertyChanged(nameof(IsRouterManagerActive));
            OnPropertyChanged(nameof(IsRouterSshActive));
            OnPropertyChanged(nameof(IsWifiManagerActive));
            OnPropertyChanged(nameof(IsGlobalFooterVisible));
        }

        // Cached brushes
        private static readonly IBrush BrushConnected = Brush.Parse("#00FF87");
        private static readonly IBrush BrushLocal = Brush.Parse("#FFCC00");
        private static readonly IBrush BrushDisconnected = Brush.Parse("#FF3B30");

        public MainWindowViewModel()
        {
            _currentPage = Dashboard;

            // Đăng ký nhận sự kiện từ dịch vụ giám sát mạng nền
            var monitor = ActiveNetworkMonitor.Instance;
            monitor.StatusChanged += OnNetworkStatusChanged;

            // Áp dụng trạng thái ban đầu đã được quét sẵn (đồng bộ, không race condition)
            OnNetworkStatusChanged(monitor.LastStatus);

            // Kích hoạt kiểm tra nền lần đầu (đảm bảo event fire cho consumer)
            monitor.ForceRefreshAndNotify();
        }

        private void OnNetworkStatusChanged(NetworkStatusInfo info)
        {
            // Marshal về UI thread để cập nhật giao diện
            Dispatcher.UIThread.Post(() =>
            {
                GlobalActiveCardName = info.CardName;
                switch (info.Status)
                {
                    case NetworkConnectionStatus.Connected:
                        GlobalStatusColor = BrushConnected;
                        GlobalStatusText = "Kết nối sẵn sàng (Connected)";
                        break;
                    case NetworkConnectionStatus.Local:
                        GlobalStatusColor = BrushLocal;
                        GlobalStatusText = "Mạng nội bộ (Local)";
                        break;
                    default:
                        GlobalStatusColor = BrushDisconnected;
                        GlobalStatusText = "Mất kết nối (Disconnected)";
                        break;
                }
            });
        }

        [RelayCommand]
        private void Navigate(string viewName)
        {
            if (viewName == "Exit")
            {
                SchedulerService.Instance.Stop();
                Environment.Exit(0);
                return;
            }

            CurrentPage = viewName switch
            {
                "Dashboard" => Dashboard,
                "IpChanger" => IpChanger,
                "DnsManager" => DnsManager,
                "ProfileManager" => ProfileManager,
                "Scheduler" => Scheduler,
                "Tools" => Tools,
                "HistorySettings" => HistorySettings,
                "DnsBenchmark" => DnsBenchmark,
                "RouterManager" => RouterManager,
                "RouterSsh" => RouterSsh,
                "WifiManager" => WifiManager,
                _ => Dashboard
            };

            // Tự động làm mới dữ liệu khi di chuyển tab
            if (CurrentPage == Dashboard) Dashboard.RefreshCards();
            else if (CurrentPage == IpChanger) IpChanger.RefreshCards();
            else if (CurrentPage == DnsManager) DnsManager.RefreshCards();
            else if (CurrentPage == ProfileManager)
            {
                ProfileManager.RefreshCards();
                ProfileManager.RefreshProfiles();
            }
            else if (CurrentPage == HistorySettings) HistorySettings.RefreshLogs();
            else if (CurrentPage == DnsBenchmark) DnsBenchmark.RefreshInterfaces();
            else if (CurrentPage == RouterManager) RouterManager.TestRouterConnectionAsync();
            else if (CurrentPage == WifiManager) WifiManager.RefreshCards();
            else if (CurrentPage == Tools)
            {
                if (Tools.AvailableServers.Count == 0)
                {
                    _ = Tools.LoadServersAsync();
                }
                if (Tools.PublicIp == "N/A" || string.IsNullOrEmpty(Tools.PublicIp))
                {
                    _ = Tools.QueryGeoIpAsync();
                }
            }
        }
    }
}
