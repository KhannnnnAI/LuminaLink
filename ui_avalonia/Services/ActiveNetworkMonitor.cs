using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace ui_avalonia.Services
{
    /// <summary>
    /// Trạng thái kết nối mạng tổng thể.
    /// </summary>
    public enum NetworkConnectionStatus
    {
        Connected,
        Local,
        Disconnected
    }

    /// <summary>
    /// Dữ liệu trạng thái mạng đã được xử lý sẵn, sẵn sàng hiển thị trên UI.
    /// </summary>
    public class NetworkStatusInfo
    {
        public NetworkConnectionStatus Status { get; init; } = NetworkConnectionStatus.Disconnected;
        public string CardName { get; init; } = "N/A";
    }

    /// <summary>
    /// Dịch vụ Singleton giám sát card mạng đang hoạt động.
    /// Chạy hoàn toàn trên luồng nền, phát sự kiện khi trạng thái thay đổi.
    /// </summary>
    public sealed class ActiveNetworkMonitor : IDisposable
    {
        private static readonly Lazy<ActiveNetworkMonitor> _instance = new(() => new ActiveNetworkMonitor());
        public static ActiveNetworkMonitor Instance => _instance.Value;

        /// <summary>
        /// Sự kiện được phát ra khi trạng thái mạng thay đổi.
        /// Chú ý: Sự kiện này được gọi từ luồng nền, consumer cần tự marshal về UI thread.
        /// </summary>
        public event Action<NetworkStatusInfo>? StatusChanged;

        private CancellationTokenSource? _debounceCts;
        private readonly object _debounceLock = new();
        private NetworkStatusInfo _lastStatus = new();
        private bool _disposed;
        private Timer? _fallbackTimer;

        // Debounce delay – thời gian chờ gộp sự kiện (ms)
        private const int DebounceDelayMs = 300;

        /// <summary>
        /// Trạng thái mạng gần nhất đã được kiểm tra.
        /// Consumer có thể đọc ngay sau khi đăng ký event để lấy trạng thái ban đầu.
        /// </summary>
        public NetworkStatusInfo LastStatus => _lastStatus;

        private ActiveNetworkMonitor()
        {
            // Quét trạng thái ban đầu đồng bộ (nhanh, chạy 1 lần)
            _lastStatus = CheckNetworkStatus();

            // Đăng ký sự kiện từ hệ điều hành
            NetworkChange.NetworkAddressChanged += OnNetworkEvent;
            NetworkChange.NetworkAvailabilityChanged += OnAvailabilityEvent;

            // Fallback timer: kiểm tra định kỳ mỗi 3 giây để bắt các thay đổi mà event OS bỏ lỡ
            _fallbackTimer = new Timer(_ => ExecuteCheck(), null, TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(3));
        }

        private void OnNetworkEvent(object? sender, EventArgs e) => ScheduleDebouncedCheck();
        private void OnAvailabilityEvent(object? sender, NetworkAvailabilityEventArgs e) => ScheduleDebouncedCheck();

        /// <summary>
        /// Lên lịch kiểm tra có debounce: nếu nhiều sự kiện đến liên tiếp trong 300ms,
        /// chỉ lần cuối cùng mới thực sự thực thi kiểm tra.
        /// </summary>
        private void ScheduleDebouncedCheck()
        {
            if (_disposed) return;

            lock (_debounceLock)
            {
                // Hủy lần chờ trước đó (nếu có)
                _debounceCts?.Cancel();
                _debounceCts?.Dispose();
                _debounceCts = new CancellationTokenSource();
                var token = _debounceCts.Token;

                Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(DebounceDelayMs, token);
                        if (!token.IsCancellationRequested)
                        {
                            ExecuteCheck();
                        }
                    }
                    catch (TaskCanceledException)
                    {
                        // Debounce bị hủy bởi sự kiện mới – bình thường
                    }
                }, token);
            }
        }

        /// <summary>
        /// Thực hiện kiểm tra trạng thái mạng (chạy trên luồng nền).
        /// Chỉ phát sự kiện nếu trạng thái thực sự thay đổi.
        /// </summary>
        private void ExecuteCheck()
        {
            try
            {
                var newStatus = CheckNetworkStatus();

                // Chỉ phát sự kiện nếu trạng thái thay đổi
                if (newStatus.Status != _lastStatus.Status || newStatus.CardName != _lastStatus.CardName)
                {
                    _lastStatus = newStatus;
                    StatusChanged?.Invoke(newStatus);
                }
            }
            catch
            {
                // Nuốt lỗi – giữ nguyên trạng thái cũ
            }
        }

        /// <summary>
        /// Kiểm tra lại ngay lập tức và LUÔN phát sự kiện (bỏ qua so sánh thay đổi).
        /// Dùng cho lần khởi tạo đầu tiên hoặc khi consumer cần force-sync.
        /// </summary>
        public void ForceRefreshAndNotify()
        {
            Task.Run(() =>
            {
                try
                {
                    _lastStatus = CheckNetworkStatus();
                    StatusChanged?.Invoke(_lastStatus);
                }
                catch { }
            });
        }

        /// <summary>
        /// Kiểm tra nhẹ (lightweight) – chỉ đọc OperationalStatus, Gateway, Description.
        /// </summary>
        private static NetworkStatusInfo CheckNetworkStatus()
        {
            // Ưu tiên 1: Card thật có Gateway (Connected)
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (!IsRelevantInterface(ni)) continue;
                if (ni.OperationalStatus != OperationalStatus.Up) continue;

                var ipProps = ni.GetIPProperties();
                var ipv4 = ipProps.UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork);

                if (ipv4 == null || ipv4.Address.ToString().StartsWith("169.254")) continue;

                var gw = ipProps.GatewayAddresses
                    .FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork);

                bool isVirtual = IsVirtualAdapter(ni.Description);
                bool hasGateway = gw != null && gw.Address.ToString() != "0.0.0.0";

                if (!isVirtual && hasGateway)
                {
                    return new NetworkStatusInfo
                    {
                        Status = NetworkConnectionStatus.Connected,
                        CardName = string.IsNullOrEmpty(ni.Description) ? ni.Name : ni.Description
                    };
                }
            }

            // Ưu tiên 2: Card có IP nhưng không có Gateway (Local)
            foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel) continue;
                if (ni.OperationalStatus != OperationalStatus.Up) continue;

                var ipv4 = ni.GetIPProperties().UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork);

                if (ipv4 != null && !ipv4.Address.ToString().StartsWith("169.254"))
                {
                    return new NetworkStatusInfo
                    {
                        Status = NetworkConnectionStatus.Local,
                        CardName = string.IsNullOrEmpty(ni.Description) ? ni.Name : ni.Description
                    };
                }
            }

            // Không tìm thấy card nào có ý nghĩa
            return new NetworkStatusInfo
            {
                Status = NetworkConnectionStatus.Disconnected,
                CardName = "Không tìm thấy Card mạng"
            };
        }

        private static bool IsRelevantInterface(NetworkInterface ni)
        {
            return ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                   ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211;
        }

        private static bool IsVirtualAdapter(string description)
        {
            var d = description.ToLowerInvariant();
            return d.Contains("virtual") || d.Contains("vmware") || d.Contains("virtualbox") ||
                   d.Contains("hyper-v") || d.Contains("vpn") || d.Contains("npcap") ||
                   d.Contains("tailscale") || d.Contains("zerotier");
        }

        /// <summary>
        /// Yêu cầu kiểm tra lại ngay lập tức (bỏ qua debounce).
        /// Có thể gọi từ bất kỳ đâu khi cần force-refresh.
        /// </summary>
        public void ForceRefresh()
        {
            Task.Run(() => ExecuteCheck());
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _fallbackTimer?.Dispose();
            _fallbackTimer = null;

            NetworkChange.NetworkAddressChanged -= OnNetworkEvent;
            NetworkChange.NetworkAvailabilityChanged -= OnAvailabilityEvent;

            lock (_debounceLock)
            {
                _debounceCts?.Cancel();
                _debounceCts?.Dispose();
                _debounceCts = null;
            }
        }
    }
}
