using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace ui_avalonia.Services
{
    /// <summary>
    /// Dịch vụ giám sát mạng nền: theo dõi thay đổi kết nối và kích hoạt Smart Triggers.
    /// </summary>
    public class NetworkMonitorService : IDisposable
    {
        public event Action<string, string>? NetworkChanged; // (ssid, gatewayMac)
        private CancellationTokenSource? _cts;
        private bool _isRunning;

        public void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            _cts = new CancellationTokenSource();

            NetworkChange.NetworkAddressChanged += OnNetworkAddressChanged;
        }

        public void Stop()
        {
            _isRunning = false;
            NetworkChange.NetworkAddressChanged -= OnNetworkAddressChanged;
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        private async void OnNetworkAddressChanged(object? sender, EventArgs e)
        {
            if (!_isRunning) return;

            // Đợi 2 giây để kết nối ổn định
            try
            {
                await Task.Delay(2000, _cts?.Token ?? CancellationToken.None);
            }
            catch (TaskCanceledException)
            {
                return;
            }

            string ssid = GetCurrentSsid();
            string gatewayMac = GetGatewayMac();

            NetworkChanged?.Invoke(ssid, gatewayMac);
        }

        /// <summary>
        /// Lấy tên Wi-Fi (SSID) đang kết nối trên Windows bằng lệnh netsh.
        /// </summary>
        public static string GetCurrentSsid()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return string.Empty;

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c netsh wlan show interfaces",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return string.Empty;

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // Tìm dòng "SSID" (không phải BSSID)
                foreach (var line in output.Split('\n'))
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith("SSID", StringComparison.OrdinalIgnoreCase) &&
                        !trimmed.StartsWith("BSSID", StringComparison.OrdinalIgnoreCase))
                    {
                        var parts = trimmed.Split(':', 2);
                        if (parts.Length == 2)
                        {
                            return parts[1].Trim();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting SSID: {ex.Message}");
            }

            return string.Empty;
        }

        /// <summary>
        /// Lấy địa chỉ MAC của Default Gateway qua bảng ARP trên Windows.
        /// </summary>
        public static string GetGatewayMac()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return string.Empty;

            try
            {
                // Lấy Gateway IP trước
                string gatewayIp = string.Empty;
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus != OperationalStatus.Up) continue;
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback) continue;

                    var gw = ni.GetIPProperties().GatewayAddresses
                        .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                    if (gw != null && gw.Address.ToString() != "0.0.0.0")
                    {
                        gatewayIp = gw.Address.ToString();
                        break;
                    }
                }

                if (string.IsNullOrEmpty(gatewayIp)) return string.Empty;

                // Tìm MAC từ bảng ARP
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c arp -a",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return string.Empty;

                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                foreach (var line in output.Split('\n'))
                {
                    string trimmed = line.Trim();
                    if (trimmed.StartsWith(gatewayIp))
                    {
                        var parts = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 2)
                        {
                            return parts[1].ToUpper(); // MAC Address
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting gateway MAC: {ex.Message}");
            }

            return string.Empty;
        }

        /// <summary>
        /// Lưu snapshot cấu hình mạng hiện tại (IPv4, IPv6, DNS) để phục hồi sau này.
        /// </summary>
        public static Models.IPProfile? TakeSnapshot(string interfaceName)
        {
            try
            {
                var ni = NetworkInterface.GetAllNetworkInterfaces()
                    .FirstOrDefault(n => n.Name.Equals(interfaceName, StringComparison.OrdinalIgnoreCase));
                if (ni == null) return null;

                var ipProps = ni.GetIPProperties();

                // IPv4
                var ipv4 = ipProps.UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                var gw4 = ipProps.GatewayAddresses
                    .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                var dnsV4 = ipProps.DnsAddresses
                    .Where(d => d.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).ToList();

                // IPv6
                var ipv6 = ipProps.UnicastAddresses
                    .FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 && !a.Address.IsIPv6LinkLocal);
                var gw6 = ipProps.GatewayAddresses
                    .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6);
                var dnsV6 = ipProps.DnsAddresses
                    .Where(d => d.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6).ToList();

                return new Models.IPProfile
                {
                    ProfileName = $"Snapshot_{interfaceName}_{DateTime.Now:yyyyMMdd_HHmmss}",
                    Interface = interfaceName,
                    Ip = ipv4?.Address.ToString() ?? string.Empty,
                    Subnet = ipv4?.IPv4Mask?.ToString() ?? "255.255.255.0",
                    Gateway = gw4?.Address.ToString() ?? string.Empty,
                    Dns1 = dnsV4.Count > 0 ? dnsV4[0].ToString() : string.Empty,
                    Dns2 = dnsV4.Count > 1 ? dnsV4[1].ToString() : string.Empty,
                    Ipv6Address = ipv6?.Address.ToString() ?? string.Empty,
                    Ipv6Prefix = ipv6?.PrefixLength.ToString() ?? "64",
                    Ipv6Gateway = gw6?.Address.ToString() ?? string.Empty,
                    Ipv6Dns1 = dnsV6.Count > 0 ? dnsV6[0].ToString() : string.Empty,
                    Ipv6Dns2 = dnsV6.Count > 1 ? dnsV6[1].ToString() : string.Empty,
                    Note = "Auto Snapshot (Backup khẩn cấp)"
                };
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error taking snapshot: {ex.Message}");
                return null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
