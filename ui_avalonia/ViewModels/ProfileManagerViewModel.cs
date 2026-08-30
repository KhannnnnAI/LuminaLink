using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ui_avalonia.Models;
using ui_avalonia.Services;
using QRCoder;

namespace ui_avalonia.ViewModels
{
    public class IconItem
    {
        public string Symbol { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    public partial class ProfileManagerViewModel : ViewModelBase
    {
        private readonly NetworkService _networkService = new();
        private readonly ProfileService _profileService = ProfileService.Instance;
        private readonly DnsService _dnsService = new();
        private readonly LoggerService _loggerService = new();
        private readonly NetworkMonitorService _monitorService = new();

        // ========== Collections ==========
        [ObservableProperty]
        private ObservableCollection<IPProfile> _profiles = new();

        [ObservableProperty]
        private ObservableCollection<IPProfile> _filteredProfiles = new();

        [ObservableProperty]
        private IPProfile? _selectedProfile;

        [ObservableProperty]
        private ObservableCollection<NetworkCard> _networkCards = new();

        [ObservableProperty]
        private NetworkCard? _selectedCard;

        // ========== Search ==========
        [ObservableProperty]
        private string _searchText = string.Empty;

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }

        // ========== Protocol Selector ==========
        [ObservableProperty]
        private bool _isIpv6Selected;

        public bool IsIpv4Selected => !IsIpv6Selected;

        partial void OnIsIpv6SelectedChanged(bool value)
        {
            OnPropertyChanged(nameof(IsIpv4Selected));
        }

        [RelayCommand]
        public void SetIpv4() => IsIpv6Selected = false;

        [RelayCommand]
        public void SetIpv6() => IsIpv6Selected = true;

        // ========== Form IPv4 ==========
        [ObservableProperty]
        private string _newProfileName = string.Empty;

        [ObservableProperty]
        private string _newIp = string.Empty;

        [ObservableProperty]
        private string _newSubnet = "255.255.255.0";

        [ObservableProperty]
        private string _newGateway = string.Empty;

        [ObservableProperty]
        private string _newDns1 = "8.8.8.8";

        [ObservableProperty]
        private string _newDns2 = "8.8.4.4";

        // ========== Form IPv6 ==========
        [ObservableProperty]
        private string _newIpv6Address = string.Empty;

        [ObservableProperty]
        private string _newIpv6Prefix = "64";

        [ObservableProperty]
        private string _newIpv6Gateway = string.Empty;

        [ObservableProperty]
        private string _newIpv6Dns1 = string.Empty;

        [ObservableProperty]
        private string _newIpv6Dns2 = string.Empty;

        // ========== Secure DNS ==========
        [ObservableProperty]
        private bool _isSecureDnsEnabled;

        [ObservableProperty]
        private string _secureDnsMode = "DoH";

        [ObservableProperty]
        private string _secureDnsUrl = string.Empty;

        // ========== Auto Tasks ==========
        [ObservableProperty]
        private bool _autoFlushDns;

        [ObservableProperty]
        private bool _autoRenewDhcp;

        // ========== Smart Triggers ==========
        [ObservableProperty]
        private bool _isAutoSwitchEnabled;

        [ObservableProperty]
        private string _triggerWifiSsid = string.Empty;

        [ObservableProperty]
        private string _triggerGatewayMac = string.Empty;

        // ========== Color Tagging & Icon ==========
        [ObservableProperty]
        private IconItem? _selectedIconItem;

        public string SelectedIconSymbol => SelectedIconItem?.Symbol ?? "Globe";

        [ObservableProperty]
        private string _selectedIconColor = "#00d2ff";

        [ObservableProperty]
        private string _selectedTagColor = "#00d2ff";

        // ========== Hotkey ==========
        [ObservableProperty]
        private string _shortcutKey = string.Empty;

        // ========== Note ==========
        [ObservableProperty]
        private string _newNote = string.Empty;

        // ========== Export Password ==========
        [ObservableProperty]
        private string _exportPassword = string.Empty;

        // ========== Snapshot ==========
        [ObservableProperty]
        private IPProfile? _lastSnapshot;

        [ObservableProperty]
        private bool _hasSnapshot;

        // ========== QR Code ==========
        [ObservableProperty]
        private Avalonia.Media.Imaging.Bitmap? _qrCodeImage;

        [ObservableProperty]
        private bool _isQrVisible;

        // ========== Status ==========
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

        // ========== Icon & Color Options ==========
        public ObservableCollection<IconItem> IconOptions { get; } = new()
        {
            new IconItem { Symbol = "Globe", Name = "Global" },
            new IconItem { Symbol = "Home", Name = "Home" },
            new IconItem { Symbol = "Building", Name = "Building" },
            new IconItem { Symbol = "Games", Name = "Games" },
            new IconItem { Symbol = "Shield", Name = "Shield" },
            new IconItem { Symbol = "Cloud", Name = "Cloud" },
            new IconItem { Symbol = "Server", Name = "Server" },
            new IconItem { Symbol = "Laptop", Name = "Laptop" }
        };

        public ObservableCollection<string> ColorOptions { get; } = new()
        {
            "#00d2ff", "#00FF87", "#FF3B30", "#FFCC00", "#8B5CF6", "#F97316", "#EC4899", "#64748B"
        };

        public LocalizationService Local => LocalizationService.Instance;

        private CancellationTokenSource? _pingCts;

        // ========== Constructor ==========
        public ProfileManagerViewModel()
        {
            SelectedIconItem = IconOptions[0];
            RefreshProfiles();
            RefreshCards();
            StartSmartTriggers();
            StartPingHealthCheck();
        }

        // ========== Refresh ==========

        [RelayCommand]
        public void RefreshProfiles()
        {
            Profiles.Clear();
            var list = _profileService.LoadProfiles();
            foreach (var p in list)
            {
                Profiles.Add(p);
            }
            ApplyFilter();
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

        // ========== Search Filter ==========

        private void ApplyFilter()
        {
            FilteredProfiles.Clear();
            var query = SearchText?.Trim().ToLowerInvariant() ?? string.Empty;

            foreach (var p in Profiles)
            {
                if (string.IsNullOrEmpty(query) ||
                    p.ProfileName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Ip.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Interface.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Ipv6Address.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    p.Note.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    FilteredProfiles.Add(p);
                }
            }
        }

        // ========== Card Selection ==========

        partial void OnSelectedCardChanged(NetworkCard? value)
        {
            if (value != null)
            {
                SettingsService.Instance.LastSelectedCardName = value.Name;
                NewIp = value.IpAddress != "N/A" ? value.IpAddress : "192.168.1.100";
                NewSubnet = value.SubnetMask != "N/A" ? value.SubnetMask : "255.255.255.0";
                NewGateway = value.Gateway != "N/A" ? value.Gateway : "192.168.1.1";

                // IPv6
                NewIpv6Address = value.Ipv6Address != "N/A" ? value.Ipv6Address : string.Empty;
                NewIpv6Prefix = value.Ipv6PrefixLength;
                NewIpv6Gateway = value.Ipv6Gateway != "N/A" ? value.Ipv6Gateway : string.Empty;
            }
        }

        // ========== Status ==========

        private int _statusToken;

        private async void SetStatus(string msg, bool isError)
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

            var currentToken = unchecked(++_statusToken);
            if (string.IsNullOrEmpty(msg)) return;

            try
            {
                await Task.Delay(5000);
                if (_statusToken == currentToken)
                {
                    StatusMessage = string.Empty;
                }
            }
            catch { }
        }

        // ========== Apply Profile ==========

        [RelayCommand]
        public async Task ApplyProfileAsync(IPProfile? profile)
        {
            var p = profile ?? SelectedProfile;
            if (p == null)
            {
                SetStatus("Vui lòng chọn profile cần áp dụng!", true);
                return;
            }

            IsBusy = true;

            // Snapshot trước khi đổi
            LastSnapshot = NetworkMonitorService.TakeSnapshot(p.Interface);
            HasSnapshot = LastSnapshot != null;

            SetStatus($"Đang áp dụng profile '{p.ProfileName}'...", false);
            StatusIcon = "⏳";
            StatusIconColor = "Yellow";

            foreach (var profileItem in Profiles)
            {
                profileItem.IsActive = (profileItem == p);
            }

            await Task.Run(() =>
            {
                // IPv4
                if (!string.IsNullOrEmpty(p.Ip))
                {
                    var ipResult = _networkService.ChangeIp(p.Interface, p.Ip, p.Subnet, p.Gateway);
                    _loggerService.LogChange(p.Interface, "N/A", p.Ip, ipResult.success, ipResult.error, p.ProfileName);
                }

                // IPv4 DNS
                if (!string.IsNullOrEmpty(p.Dns1))
                {
                    _dnsService.ChangeDns(p.Interface, p.Dns1, p.Dns2, isIpv6: false);
                }

                // IPv6
                if (!string.IsNullOrEmpty(p.Ipv6Address))
                {
                    _networkService.ChangeIpv6(p.Interface, p.Ipv6Address, p.Ipv6Prefix, p.Ipv6Gateway);
                }

                // IPv6 DNS
                if (!string.IsNullOrEmpty(p.Ipv6Dns1))
                {
                    _dnsService.ChangeDns(p.Interface, p.Ipv6Dns1, p.Ipv6Dns2, isIpv6: true);
                }

                // Auto Flush DNS
                if (p.AutoFlushDns)
                {
                    _networkService.FlushDns();
                }

                // Auto Renew DHCP
                if (p.AutoRenewDhcp)
                {
                    RunSystemCommand("ipconfig", "/renew");
                }
            });

            SetStatus($"Đã áp dụng xong profile '{p.ProfileName}'!", false);
            IsBusy = false;
        }

        // ========== Restore Snapshot ==========

        [RelayCommand]
        public async Task RestoreSnapshotAsync()
        {
            if (LastSnapshot == null)
            {
                SetStatus("Không có bản sao lưu khẩn cấp nào!", true);
                return;
            }

            await ApplyProfileAsync(LastSnapshot);
            SetStatus("Đã khôi phục cấu hình gốc thành công!", false);
            LastSnapshot = null;
            HasSnapshot = false;
        }

        // ========== Save Profile ==========

        [RelayCommand]
        public void SaveProfile()
        {
            if (string.IsNullOrWhiteSpace(NewProfileName))
            {
                SetStatus("Vui lòng nhập tên profile!", true);
                return;
            }

            if (SelectedCard == null)
            {
                SetStatus("Vui lòng chọn card mạng cho profile!", true);
                return;
            }

            var profile = new IPProfile
            {
                ProfileName = NewProfileName.Trim(),
                Interface = SelectedCard.Name,
                // IPv4
                Ip = NewIp.Trim(),
                Subnet = NewSubnet.Trim(),
                Gateway = NewGateway.Trim(),
                Dns1 = NewDns1.Trim(),
                Dns2 = NewDns2.Trim(),
                // IPv6
                Ipv6Address = NewIpv6Address.Trim(),
                Ipv6Prefix = NewIpv6Prefix.Trim(),
                Ipv6Gateway = NewIpv6Gateway.Trim(),
                Ipv6Dns1 = NewIpv6Dns1.Trim(),
                Ipv6Dns2 = NewIpv6Dns2.Trim(),
                // Secure DNS
                IsSecureDnsEnabled = IsSecureDnsEnabled,
                SecureDnsMode = SecureDnsMode,
                SecureDnsUrl = SecureDnsUrl.Trim(),
                // Auto Tasks
                AutoFlushDns = AutoFlushDns,
                AutoRenewDhcp = AutoRenewDhcp,
                // Smart Triggers
                IsAutoSwitchEnabled = IsAutoSwitchEnabled,
                TriggerWifiSsid = TriggerWifiSsid.Trim(),
                TriggerGatewayMac = TriggerGatewayMac.Trim(),
                // Color Tagging & Icon
                IconSymbol = SelectedIconSymbol,
                IconColor = SelectedIconColor,
                TagColor = SelectedTagColor,
                // Hotkey
                ShortcutKey = ShortcutKey.Trim(),
                // Note
                Note = NewNote.Trim()
            };

            if (_profileService.AddProfile(profile))
            {
                SetStatus($"Đã lưu profile '{profile.ProfileName}' thành công!", false);
                NewProfileName = string.Empty;
                NewNote = string.Empty;
                RefreshProfiles();
            }
            else
            {
                SetStatus("Lưu profile thất bại!", true);
            }
        }

        // ========== Delete Profile ==========

        [RelayCommand]
        public void DeleteProfile(IPProfile? profile)
        {
            var p = profile ?? SelectedProfile;
            if (p == null) return;

            if (_profileService.DeleteProfile(p.ProfileName))
            {
                SetStatus($"Đã xóa profile '{p.ProfileName}'!", false);
                RefreshProfiles();
            }
            else
            {
                SetStatus("Xóa profile thất bại!", true);
            }
        }

        // ========== Export/Import JSON ==========

        [RelayCommand]
        public async Task ExportProfilesAsync()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profiles_export.json");
                var list = _profileService.LoadProfiles();
                if (_profileService.ExportProfiles(path, list))
                {
                    SetStatus($"Đã xuất danh sách profile ra file: {path}", false);
                }
                else
                {
                    SetStatus("Xuất file thất bại!", true);
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi: {ex.Message}", true);
            }
            await Task.CompletedTask;
        }

        [RelayCommand]
        public async Task ImportProfilesAsync()
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profiles_export.json");
                if (!File.Exists(path))
                {
                    SetStatus($"Không tìm thấy file profiles_export.json ở {path}!", true);
                    return;
                }

                var (added, skipped) = _profileService.ImportProfiles(path);
                SetStatus($"Đã nhập {added} profiles ({skipped} bỏ qua do trùng tên).", false);
                RefreshProfiles();
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi: {ex.Message}", true);
            }
            await Task.CompletedTask;
        }

        // ========== Export/Import Encrypted (.auralink) ==========

        [RelayCommand]
        public async Task ExportEncryptedAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ExportPassword))
                {
                    SetStatus("Vui lòng nhập mật khẩu để mã hóa file!", true);
                    return;
                }

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profiles_export.auralink");
                var list = _profileService.LoadProfiles();
                if (_profileService.ExportEncrypted(path, list, ExportPassword))
                {
                    SetStatus($"Đã xuất file mã hóa (.auralink): {path}", false);
                    ExportPassword = string.Empty;
                }
                else
                {
                    SetStatus("Xuất file mã hóa thất bại!", true);
                }
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi: {ex.Message}", true);
            }
            await Task.CompletedTask;
        }

        [RelayCommand]
        public async Task ImportEncryptedAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ExportPassword))
                {
                    SetStatus("Vui lòng nhập mật khẩu để giải mã file!", true);
                    return;
                }

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "profiles_export.auralink");
                if (!File.Exists(path))
                {
                    SetStatus($"Không tìm thấy file profiles_export.auralink!", true);
                    return;
                }

                var (added, skipped) = _profileService.ImportEncrypted(path, ExportPassword);
                if (added == -1)
                {
                    SetStatus("Mật khẩu không đúng hoặc file bị hỏng!", true);
                }
                else
                {
                    SetStatus($"Đã nhập {added} profiles ({skipped} bỏ qua do trùng tên).", false);
                    RefreshProfiles();
                }
                ExportPassword = string.Empty;
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi: {ex.Message}", true);
            }
            await Task.CompletedTask;
        }

        // ========== QR Code ==========

        [RelayCommand]
        public void GenerateQrCode(IPProfile? profile)
        {
            var p = profile ?? SelectedProfile;
            if (p == null) return;

            try
            {
                var qrData = System.Text.Json.JsonSerializer.Serialize(new
                {
                    p.ProfileName,
                    p.Interface,
                    p.Ip,
                    p.Subnet,
                    p.Gateway,
                    p.Dns1,
                    p.Dns2,
                    p.Ipv6Address,
                    p.Ipv6Dns1
                });

                using var qrGenerator = new QRCodeGenerator();
                var qrCodeData = qrGenerator.CreateQrCode(qrData, QRCodeGenerator.ECCLevel.M);
                using var qrCode = new PngByteQRCode(qrCodeData);
                byte[] qrBytes = qrCode.GetGraphic(10);
                using var ms = new MemoryStream(qrBytes);
                QrCodeImage = new Avalonia.Media.Imaging.Bitmap(ms);
                IsQrVisible = true;
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi tạo mã QR: {ex.Message}", true);
            }
        }

        [RelayCommand]
        public void CloseQrCode()
        {
            IsQrVisible = false;
            QrCodeImage = null;
        }

        // ========== Smart Triggers ==========

        [RelayCommand]
        public void FillCurrentSsid()
        {
            TriggerWifiSsid = NetworkMonitorService.GetCurrentSsid();
            if (string.IsNullOrEmpty(TriggerWifiSsid))
            {
                SetStatus("Không phát hiện được SSID Wi-Fi hiện tại!", true);
            }
        }

        [RelayCommand]
        public void FillCurrentGatewayMac()
        {
            TriggerGatewayMac = NetworkMonitorService.GetGatewayMac();
            if (string.IsNullOrEmpty(TriggerGatewayMac))
            {
                SetStatus("Không phát hiện được MAC Gateway hiện tại!", true);
            }
        }

        private void StartSmartTriggers()
        {
            _monitorService.NetworkChanged += async (ssid, gatewayMac) =>
            {
                foreach (var p in Profiles)
                {
                    if (!p.IsAutoSwitchEnabled) continue;

                    bool match = false;

                    if (!string.IsNullOrEmpty(p.TriggerWifiSsid) &&
                        p.TriggerWifiSsid.Equals(ssid, StringComparison.OrdinalIgnoreCase))
                    {
                        match = true;
                    }

                    if (!string.IsNullOrEmpty(p.TriggerGatewayMac) &&
                        p.TriggerGatewayMac.Equals(gatewayMac, StringComparison.OrdinalIgnoreCase))
                    {
                        match = true;
                    }

                    if (match)
                    {
                        await ApplyProfileAsync(p);
                        SetStatus($"[Smart Trigger] Đã tự động áp dụng profile '{p.ProfileName}'!", false);
                        break;
                    }
                }
            };

            _monitorService.Start();
        }

        // ========== Ping Health Check ==========

        private void StartPingHealthCheck()
        {
            _pingCts?.Cancel();
            _pingCts = new CancellationTokenSource();
            var token = _pingCts.Token;

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    foreach (var p in Profiles.ToList())
                    {
                        if (token.IsCancellationRequested) break;

                        string target = !string.IsNullOrEmpty(p.Gateway) ? p.Gateway :
                                        !string.IsNullOrEmpty(p.Dns1) ? p.Dns1 : string.Empty;

                        if (string.IsNullOrEmpty(target) || target == "N/A")
                        {
                            p.CurrentPing = "--";
                            p.PingColor = "#64748b";
                            continue;
                        }

                        try
                        {
                            using var ping = new Ping();
                            var reply = await ping.SendPingAsync(target, 2000);
                            if (reply.Status == IPStatus.Success)
                            {
                                p.CurrentPing = $"{reply.RoundtripTime}ms";
                                p.PingColor = reply.RoundtripTime < 50 ? "#00FF87" :
                                              reply.RoundtripTime < 150 ? "#FFCC00" : "#FF3B30";
                            }
                            else
                            {
                                p.CurrentPing = "Timeout";
                                p.PingColor = "#FF3B30";
                            }
                        }
                        catch
                        {
                            p.CurrentPing = "Lỗi";
                            p.PingColor = "#FF3B30";
                        }
                    }

                    try { await Task.Delay(10_000, token); } catch { break; }
                }
            }, token);
        }

        // ========== Helpers ==========

        private static void RunSystemCommand(string fileName, string arguments)
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                System.Diagnostics.Process.Start(psi)?.WaitForExit();
            }
            catch { }
        }
    }
}
