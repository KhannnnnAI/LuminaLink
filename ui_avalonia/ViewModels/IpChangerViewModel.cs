using System;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Models;
using ui_avalonia.Services;
using Avalonia;
using Avalonia.Styling;

namespace ui_avalonia.ViewModels
{
    public partial class SecondaryIpItem : ObservableObject
    {
        [ObservableProperty]
        private string _ip = string.Empty;

        [ObservableProperty]
        private string _subnet = "255.255.255.0";
    }

    public class DnsPresetItem
    {
        public string Name { get; set; } = string.Empty;
        public string Dns1 { get; set; } = string.Empty;
        public string Dns2 { get; set; } = string.Empty;
    }

    public partial class IpChangerViewModel : ViewModelBase
    {
        private readonly NetworkService _networkService = new();
        private readonly LoggerService _loggerService = new();

        [ObservableProperty]
        private bool _isLightMode;

        partial void OnIsLightModeChanged(bool value)
        {
            if (Application.Current != null)
            {
                Application.Current.RequestedThemeVariant = value ? ThemeVariant.Light : ThemeVariant.Dark;
            }
        }

        [ObservableProperty]
        private ObservableCollection<NetworkCard> _networkCards = new();

        [ObservableProperty]
        private NetworkCard? _selectedCard;

        // IPv4 Properties
        [ObservableProperty]
        private string _ipAddress = "192.168.1.100";

        [ObservableProperty]
        private string _subnetMask = "255.255.255.0";

        [ObservableProperty]
        private string _gateway = "192.168.1.1";

        [ObservableProperty]
        private bool _isDhcpMode;

        // Multi-IP Properties
        [ObservableProperty]
        private ObservableCollection<SecondaryIpItem> _secondaryIps = new();

        [ObservableProperty]
        private string _newSecondaryIp = string.Empty;

        // DNS Properties
        [ObservableProperty]
        private string _dns1 = string.Empty;

        [ObservableProperty]
        private string _dns2 = string.Empty;

        [ObservableProperty]
        private string _dns1Latency = "--";

        [ObservableProperty]
        private string _dns2Latency = "--";

        [ObservableProperty]
        private bool _isDnsAutoMode;

        [ObservableProperty]
        private bool _isDohEnabled;

        [ObservableProperty]
        private ObservableCollection<DnsPresetItem> _dnsPresets = new();

        [ObservableProperty]
        private DnsPresetItem? _selectedDnsPreset;

        // IPv6 Properties
        [ObservableProperty]
        private string _ipv6Address = string.Empty;

        [ObservableProperty]
        private string _ipv6PrefixLength = "64";

        [ObservableProperty]
        private string _ipv6Gateway = string.Empty;

        [ObservableProperty]
        private bool _isIpv6DhcpMode;

        // MAC Properties
        [ObservableProperty]
        private string _currentMac = string.Empty;

        [ObservableProperty]
        private string _newMacInput = string.Empty;

        // Status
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
        private bool _isBusy;

        public LocalizationService Local => LocalizationService.Instance;

        public IpChangerViewModel()
        {
            InitializeDnsPresets();
            RefreshCards();
        }

        private void InitializeDnsPresets()
        {
            DnsPresets.Add(new DnsPresetItem { Name = "Google", Dns1 = "8.8.8.8", Dns2 = "8.8.4.4" });
            DnsPresets.Add(new DnsPresetItem { Name = "Cloudflare", Dns1 = "1.1.1.1", Dns2 = "1.0.0.1" });
            DnsPresets.Add(new DnsPresetItem { Name = "Cloudflare Malware", Dns1 = "1.1.1.2", Dns2 = "1.0.0.2" });
            DnsPresets.Add(new DnsPresetItem { Name = "Cloudflare Family", Dns1 = "1.1.1.3", Dns2 = "1.0.0.3" });
            DnsPresets.Add(new DnsPresetItem { Name = "AdGuard", Dns1 = "94.140.14.14", Dns2 = "94.140.15.15" });
            DnsPresets.Add(new DnsPresetItem { Name = "OpenDNS", Dns1 = "208.67.222.222", Dns2 = "208.67.220.220" });
            DnsPresets.Add(new DnsPresetItem { Name = "Quad9", Dns1 = "9.9.9.9", Dns2 = "149.112.112.112" });
            DnsPresets.Add(new DnsPresetItem { Name = "Custom (Tùy chỉnh)", Dns1 = "", Dns2 = "" });
        }

        partial void OnSelectedDnsPresetChanged(DnsPresetItem? value)
        {
            if (value != null && value.Name != "Custom (Tùy chỉnh)")
            {
                Dns1 = value.Dns1;
                Dns2 = value.Dns2;
            }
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
                var savedName = SettingsService.Instance.LastSelectedCardName;
                var foundCard = NetworkCards.FirstOrDefault(c => c.Name == savedName);
                SelectedCard = foundCard ?? NetworkCards[0];
            }
        }

        partial void OnSelectedCardChanged(NetworkCard? value)
        {
            if (value != null)
            {
                SettingsService.Instance.LastSelectedCardName = value.Name;
                
                // IPv4
                IpAddress = value.IpAddress != "N/A" ? value.IpAddress : "192.168.1.100";
                SubnetMask = value.SubnetMask != "N/A" ? value.SubnetMask : "255.255.255.0";
                Gateway = value.Gateway != "N/A" ? value.Gateway : "192.168.1.1";
                IsDhcpMode = value.IsDhcp;

                // Multi-IP
                SecondaryIps.Clear();
                if (value.IpAddresses != null && value.IpAddresses.Count > 1)
                {
                    for (int i = 1; i < value.IpAddresses.Count; i++)
                    {
                        SecondaryIps.Add(new SecondaryIpItem { Ip = value.IpAddresses[i], Subnet = value.SubnetMask });
                    }
                }

                // DNS
                Dns1 = value.Dns1 != "N/A" ? value.Dns1 : "";
                Dns2 = value.Dns2 != "N/A" ? value.Dns2 : "";
                IsDnsAutoMode = value.IsDhcp && string.IsNullOrEmpty(Dns1);
                MatchDnsPreset();

                // IPv6
                Ipv6Address = value.Ipv6Address != "N/A" ? value.Ipv6Address : "";
                Ipv6PrefixLength = value.Ipv6PrefixLength;
                Ipv6Gateway = value.Ipv6Gateway != "N/A" ? value.Ipv6Gateway : "";
                IsIpv6DhcpMode = value.IsIpv6Dhcp;

                // MAC
                CurrentMac = value.MacAddress;
                NewMacInput = "";
            }
        }

        private void MatchDnsPreset()
        {
            var match = DnsPresets.FirstOrDefault(p => p.Dns1 == Dns1 && p.Dns2 == Dns2 && p.Name != "Custom (Tùy chỉnh)");
            SelectedDnsPreset = match ?? DnsPresets.Last();
        }

        [RelayCommand]
        public void AddSecondaryIp()
        {
            if (ValidateIp(NewSecondaryIp))
            {
                SecondaryIps.Add(new SecondaryIpItem { Ip = NewSecondaryIp, Subnet = "255.255.255.0" });
                NewSecondaryIp = "";
            }
            else
            {
                SetStatus("IP phụ không hợp lệ!", true);
            }
        }

        [RelayCommand]
        public void RemoveSecondaryIp(SecondaryIpItem item)
        {
            if (item != null)
            {
                SecondaryIps.Remove(item);
            }
        }

        [RelayCommand]
        public void GenerateRandomMac()
        {
            var random = new Random();
            byte[] macBytes = new byte[6];
            random.NextBytes(macBytes);
            macBytes[0] = (byte)((macBytes[0] & 0xFC) | 0x02); // Locally administered, unicast
            NewMacInput = string.Join("-", macBytes.Select(b => b.ToString("X2")));
        }

        [RelayCommand]
        public async Task ApplyMacAsync()
        {
            if (SelectedCard == null) return;
            if (string.IsNullOrWhiteSpace(NewMacInput))
            {
                SetStatus("Vui lòng nhập địa chỉ MAC mới!", true);
                return;
            }

            IsBusy = true;
            SetStatus("Đang đổi địa chỉ MAC. Card mạng sẽ khởi động lại...", false);
            StatusIcon = "⏳";

            var result = await Task.Run(() => _networkService.ChangeMacAddress(SelectedCard.Name, NewMacInput));

            if (result.success)
                SetStatus($"Đổi MAC thành công. MAC mới: {NewMacInput}", false);
            else
                SetStatus($"Lỗi đổi MAC: {result.error}", true);

            IsBusy = false;
            RefreshCards();
        }

        [RelayCommand]
        public async Task RestoreMacAsync()
        {
            if (SelectedCard == null) return;

            IsBusy = true;
            SetStatus("Đang khôi phục MAC gốc. Card mạng sẽ khởi động lại...", false);
            StatusIcon = "⏳";

            var result = await Task.Run(() => _networkService.RestoreOriginalMac(SelectedCard.Name));

            if (result.success)
                SetStatus("Khôi phục MAC gốc thành công.", false);
            else
                SetStatus($"Lỗi khôi phục MAC: {result.error}", true);

            IsBusy = false;
            RefreshCards();
        }

        [RelayCommand]
        public void FlushDns()
        {
            var r = _networkService.FlushDns();
            if (r.success)
                SetStatus("Xóa bộ nhớ đệm DNS thành công!", false);
            else
                SetStatus($"Lỗi xóa DNS: {r.error}", true);
        }

        [RelayCommand]
        public async Task CheckDnsLatencyAsync()
        {
            IsBusy = true;
            Dns1Latency = "Đang đo...";
            Dns2Latency = "Đang đo...";

            string d1 = string.IsNullOrWhiteSpace(Dns1) ? "N/A" : Dns1;
            string d2 = string.IsNullOrWhiteSpace(Dns2) ? "N/A" : Dns2;

            Dns1Latency = await _networkService.PingDnsAsync(d1);
            Dns2Latency = await _networkService.PingDnsAsync(d2);

            IsBusy = false;
        }

        private bool ValidateIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip)) return false;
            var match = Regex.Match(ip, @"^(?:[0-9]{1,3}\.){3}[0-9]{1,3}$");
            if (!match.Success) return false;
            var parts = ip.Split('.');
            foreach (var part in parts)
            {
                if (!int.TryParse(part, out int val) || val < 0 || val > 255)
                    return false;
            }
            return true;
        }

        private void SetStatus(string msg, bool isError)
        {
            StatusMessage = msg;
            if (isError)
            {
                StatusBackground = "#2d1a1a";
                StatusBorder = "#5a2727";
                StatusIcon = "❌";
                StatusIconColor = "Red";
            }
            else
            {
                StatusBackground = "#1a2e1a";
                StatusBorder = "#2d5a27";
                StatusIcon = "✅";
                StatusIconColor = "Green";
            }
        }

        [RelayCommand]
        public async Task ApplyIpAsync()
        {
            if (SelectedCard == null)
            {
                SetStatus("Vui lòng chọn card mạng trước!", true);
                return;
            }

            IsBusy = true;
            SetStatus("Đang cấu hình mạng...", false);
            StatusIcon = "⏳";
            StatusIconColor = "Yellow";

            string cardName = SelectedCard.Name;
            var result = (success: false, error: string.Empty);

            await Task.Run(() =>
            {
                // 1. IPv4
                if (IsDhcpMode)
                {
                    result = _networkService.SetDhcp(cardName);
                }
                else
                {
                    if (ValidateIp(IpAddress))
                    {
                        result = _networkService.ChangeIp(cardName, IpAddress, SubnetMask, Gateway);
                        if (result.success)
                        {
                            foreach (var sec in SecondaryIps)
                            {
                                if (ValidateIp(sec.Ip))
                                {
                                    _networkService.AddSecondaryIp(cardName, sec.Ip, sec.Subnet);
                                }
                            }
                        }
                    }
                    else
                    {
                        result = (false, "Địa chỉ IPv4 không hợp lệ");
                    }
                }

                // 2. DNS
                if (IsDnsAutoMode)
                {
                    _networkService.SetDnsAuto(cardName);
                }
                else if (ValidateIp(Dns1))
                {
                    _networkService.ChangeDns(cardName, Dns1, Dns2);
                }

                // 3. IPv6
                if (IsIpv6DhcpMode)
                {
                    _networkService.SetIpv6Dhcp(cardName);
                }
                else if (!string.IsNullOrWhiteSpace(Ipv6Address))
                {
                    _networkService.ChangeIpv6(cardName, Ipv6Address, Ipv6PrefixLength, Ipv6Gateway);
                }
            });

            if (result.success || IsDhcpMode)
            {
                SetStatus("Cấu hình mạng thành công!", false);
            }
            else
            {
                SetStatus($"Lỗi cấu hình mạng: {result.error}", true);
            }

            RefreshCards();
            IsBusy = false;
        }
    }
}
