using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Linq;
using FluentIcons.Common;

namespace ui_avalonia.Services
{
    public class NetworkService
    {
        public List<Models.NetworkCard> GetInterfaces()
        {
            var list = new List<Models.NetworkCard>();
            try
            {
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    // Bỏ qua loopback và các card ảo tunnel
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                        ni.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                        continue;

                    // Chỉ lấy các card mạng có thể hoạt động (Ethernet hoặc Wireless)
                    if (ni.NetworkInterfaceType != NetworkInterfaceType.Ethernet &&
                        ni.NetworkInterfaceType != NetworkInterfaceType.Wireless80211)
                        continue;

                    var ipProps = ni.GetIPProperties();
                    var ipv4Props = ipProps.GetIPv4Properties();
                    var ipv6Props = ipProps.GetIPv6Properties();

                    string ip = "N/A";
                    string subnet = "N/A";
                    string gateway = "N/A";
                    bool isDhcp = ipv4Props?.IsDhcpEnabled ?? false;
                    List<string> ipAddresses = new();

                    var ipv4Unicasts = ipProps.UnicastAddresses
                        .Where(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).ToList();
                    
                    if (ipv4Unicasts.Count > 0)
                    {
                        ip = ipv4Unicasts[0].Address.ToString();
                        subnet = ipv4Unicasts[0].IPv4Mask?.ToString() ?? "N/A";
                        foreach (var u in ipv4Unicasts)
                        {
                            ipAddresses.Add(u.Address.ToString());
                        }
                    }

                    var gw = ipProps.GatewayAddresses
                        .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                    if (gw != null)
                    {
                        gateway = gw.Address.ToString();
                    }

                    // Extract DNS
                    var dnsServers = ipProps.DnsAddresses.Where(d => d.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork).ToList();
                    string dns1 = dnsServers.Count > 0 ? dnsServers[0].ToString() : "N/A";
                    string dns2 = dnsServers.Count > 1 ? dnsServers[1].ToString() : "N/A";

                    // Extract IPv6
                    string ipv6Address = "N/A";
                    string ipv6Prefix = "64";
                    var ipv6Unicast = ipProps.UnicastAddresses
                        .FirstOrDefault(a => a.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6 && !a.Address.IsIPv6LinkLocal);
                    if (ipv6Unicast != null)
                    {
                        ipv6Address = ipv6Unicast.Address.ToString();
                        ipv6Prefix = ipv6Unicast.PrefixLength.ToString();
                    }

                    string ipv6Gateway = "N/A";
                    var gw6 = ipProps.GatewayAddresses
                        .FirstOrDefault(g => g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6);
                    if (gw6 != null)
                    {
                        ipv6Gateway = gw6.Address.ToString();
                    }

                    bool isIpv6Dhcp = false;

                    // Extract MAC Address
                    string macRaw = ni.GetPhysicalAddress().ToString();
                    string macAddress = string.IsNullOrEmpty(macRaw) ? "N/A" : string.Join("-", Enumerable.Range(0, macRaw.Length / 2).Select(i => macRaw.Substring(i * 2, 2)));


                    // Nhận diện card mạng ảo (virtual) dựa trên tên và mô tả
                    string desc = ni.Description.ToLowerInvariant();
                    string nameLower = ni.Name.ToLowerInvariant();
                    bool isVirtual = desc.Contains("virtual") || desc.Contains("vmware") || desc.Contains("virtualbox") || 
                                     desc.Contains("hyper-v") || desc.Contains("wsl") || desc.Contains("vpn") || 
                                     desc.Contains("tap") || desc.Contains("devicehost") || desc.Contains("npcap") ||
                                     desc.Contains("tailscale") || desc.Contains("zerotier") ||
                                     nameLower.Contains("vethernet") || nameLower.Contains("wsl") || nameLower.Contains("vmnet");

                    // Xác định loại card và gán icon tương ứng
                    Symbol cardIcon = Symbol.Connector; // Ethernet/LAN port mặc định
                    if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                    {
                        cardIcon = Symbol.WiFi;
                    }
                    else if (isVirtual)
                    {
                        cardIcon = Symbol.VirtualNetwork; // Card ảo (icon mạng ảo)
                    }
                    else
                    {
                        cardIcon = Symbol.Connector; // LAN vật lý
                    }

                    // Xác định trạng thái có mạng
                    bool isUp = ni.OperationalStatus == OperationalStatus.Up;
                    bool hasIp = ip != "N/A" && !ip.StartsWith("169.254"); // APIPA
                    bool hasGateway = gateway != "N/A";

                    string statusColor;
                    string statusText;

                    if (!isUp || !hasIp)
                    {
                        statusColor = "#FF3B30"; // Đỏ (Disconnected)
                        statusText = "Disconnected";
                    }
                    else if (isVirtual || !hasGateway)
                    {
                        statusColor = "#FFCC00"; // Vàng (Local Only)
                        statusText = "Local Only";
                    }
                    else
                    {
                        statusColor = "#00FF87"; // Xanh lá (Online)
                        statusText = "Online";
                    }

                    list.Add(new Models.NetworkCard
                    {
                        Name = ni.Name,
                        Description = ni.Description,
                        IpAddress = ip,
                        IpAddresses = ipAddresses,
                        SubnetMask = subnet,
                        Gateway = gateway,
                        IsDhcp = isDhcp,
                        Dns1 = dns1,
                        Dns2 = dns2,
                        Ipv6Address = ipv6Address,
                        Ipv6PrefixLength = ipv6Prefix,
                        Ipv6Gateway = ipv6Gateway,
                        IsIpv6Dhcp = isIpv6Dhcp,
                        MacAddress = macAddress,
                        StatusColor = statusColor,
                        StatusText = statusText,
                        CardIcon = cardIcon,
                        IsVirtual = isVirtual
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error getting interfaces: {ex.Message}");
            }
            return list;
        }

        public (bool success, string error) ChangeIp(string interfaceName, string ip, string subnet, string gateway)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string cmd = $"/c netsh interface ipv4 set address name=\"{interfaceName}\" static {ip} {subnet} {gateway}";
                return RunCommand("cmd.exe", cmd);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                int prefix = SubnetToPrefix(subnet);
                string cmd = $"-c \"sudo ip addr flush dev {interfaceName} && sudo ip addr add {ip}/{prefix} dev {interfaceName} && sudo ip link set {interfaceName} up && sudo ip route add default via {gateway} dev {interfaceName}\"";
                return RunCommand("bash", cmd);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                string cmd = $"-c \"sudo networksetup -setmanual \\\"{interfaceName}\\\" {ip} {subnet} {gateway}\"";
                return RunCommand("bash", cmd);
            }
            return (false, "Hệ điều hành không được hỗ trợ");
        }

        public (bool success, string error) SetDhcp(string interfaceName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var r1 = RunCommand("cmd.exe", $"/c netsh interface ipv4 set address name=\"{interfaceName}\" dhcp");
                if (r1.success)
                {
                    RunCommand("cmd.exe", $"/c netsh interface ipv4 set dns name=\"{interfaceName}\" dhcp");
                }
                return r1;
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                string cmd = $"-c \"sudo ip addr flush dev {interfaceName} && sudo dhclient {interfaceName}\"";
                return RunCommand("bash", cmd);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                string cmd = $"-c \"sudo networksetup -setdhcp \\\"{interfaceName}\\\"\"";
                return RunCommand("bash", cmd);
            }
            return (false, "Hệ điều hành không được hỗ trợ");
        }

        public (bool success, string error) ChangeDns(string interfaceName, string dns1, string dns2)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var r1 = RunCommand("cmd.exe", $"/c netsh interface ipv4 set dns name=\"{interfaceName}\" static {dns1} primary validate=no");
                if (r1.success && !string.IsNullOrWhiteSpace(dns2))
                {
                    RunCommand("cmd.exe", $"/c netsh interface ipv4 add dns name=\"{interfaceName}\" addr={dns2} index=2 validate=no");
                }
                return r1;
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) SetDnsAuto(string interfaceName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RunCommand("cmd.exe", $"/c netsh interface ipv4 set dns name=\"{interfaceName}\" dhcp");
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) FlushDns()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RunCommand("cmd.exe", "/c ipconfig /flushdns");
            }
            return (false, "OS không hỗ trợ.");
        }

        public async System.Threading.Tasks.Task<string> PingDnsAsync(string ipAddress)
        {
            if (string.IsNullOrWhiteSpace(ipAddress) || ipAddress == "N/A") return "--";
            try
            {
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ipAddress, 1500);
                if (reply.Status == IPStatus.Success)
                {
                    return $"{reply.RoundtripTime} ms";
                }
                return "Timeout";
            }
            catch
            {
                return "Lỗi";
            }
        }

        public (bool success, string error) AddSecondaryIp(string interfaceName, string ip, string subnet)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RunCommand("cmd.exe", $"/c netsh interface ipv4 add address name=\"{interfaceName}\" address={ip} mask={subnet}");
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) RemoveSecondaryIp(string interfaceName, string ip)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RunCommand("cmd.exe", $"/c netsh interface ipv4 delete address name=\"{interfaceName}\" address={ip}");
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) ChangeIpv6(string interfaceName, string ip, string prefix, string gateway)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var r1 = RunCommand("cmd.exe", $"/c netsh interface ipv6 set address interface=\"{interfaceName}\" address={ip}");
                if (r1.success && !string.IsNullOrWhiteSpace(gateway) && gateway != "N/A")
                {
                    RunCommand("cmd.exe", $"/c netsh interface ipv6 add route ::/0 interface=\"{interfaceName}\" nexthop={gateway}");
                }
                return r1;
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) SetIpv6Dhcp(string interfaceName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return RunCommand("cmd.exe", $"/c netsh interface ipv6 set address interface=\"{interfaceName}\" dhcp");
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) ChangeMacAddress(string interfaceName, string newMac)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string mac = newMac.Replace(":", "").Replace("-", "").ToUpper();
                string psCmd = $"Set-NetAdapterAdvancedProperty -Name '{interfaceName}' -DisplayName 'Network Address' -DisplayValue '{mac}' ; Restart-NetAdapter -Name '{interfaceName}'";
                return RunCommand("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCmd}\"");
            }
            return (false, "OS không hỗ trợ.");
        }

        public (bool success, string error) RestoreOriginalMac(string interfaceName)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string psCmd = $"Reset-NetAdapterAdvancedProperty -Name '{interfaceName}' -DisplayName 'Network Address' ; Restart-NetAdapter -Name '{interfaceName}'";
                return RunCommand("powershell.exe", $"-NoProfile -ExecutionPolicy Bypass -Command \"{psCmd}\"");
            }
            return (false, "OS không hỗ trợ.");
        }

        private int SubnetToPrefix(string subnet)
        {
            if (int.TryParse(subnet.Replace("/", ""), out int p)) return p;
            try
            {
                var parts = subnet.Split('.').Select(byte.Parse).ToArray();
                int prefix = 0;
                foreach (var part in parts)
                {
                    byte b = part;
                    while (b > 0)
                    {
                        if ((b & 1) == 1) prefix++;
                        b >>= 1;
                    }
                }
                return prefix;
            }
            catch
            {
                return 24;
            }
        }

        private (bool success, string error) RunCommand(string filename, string arguments)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = filename,
                    Arguments = arguments,
                    RedirectStandardError = true,
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return (false, "Không thể khởi chạy tiến trình.");

                process.WaitForExit();
                string err = process.StandardError.ReadToEnd().Trim();
                if (process.ExitCode == 0)
                {
                    return (true, "");
                }
                else
                {
                    return (false, string.IsNullOrEmpty(err) ? $"Mã lỗi trả về: {process.ExitCode}" : err);
                }
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
