using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ui_avalonia.Models
{
    public partial class IPProfile : ObservableObject
    {
        // ========== Core IPv4 Properties ==========
        [JsonPropertyName("profile_name")]
        public string ProfileName { get; set; } = string.Empty;

        [JsonPropertyName("interface")]
        public string Interface { get; set; } = string.Empty;

        [JsonPropertyName("ip")]
        public string Ip { get; set; } = string.Empty;

        [JsonPropertyName("subnet")]
        public string Subnet { get; set; } = string.Empty;

        [JsonPropertyName("gateway")]
        public string Gateway { get; set; } = string.Empty;

        [JsonPropertyName("dns1")]
        public string Dns1 { get; set; } = string.Empty;

        [JsonPropertyName("dns2")]
        public string Dns2 { get; set; } = string.Empty;

        [JsonPropertyName("note")]
        public string Note { get; set; } = string.Empty;

        // ========== IPv6 Properties ==========
        [JsonPropertyName("ipv6_address")]
        public string Ipv6Address { get; set; } = string.Empty;

        [JsonPropertyName("ipv6_prefix")]
        public string Ipv6Prefix { get; set; } = "64";

        [JsonPropertyName("ipv6_gateway")]
        public string Ipv6Gateway { get; set; } = string.Empty;

        [JsonPropertyName("ipv6_dns1")]
        public string Ipv6Dns1 { get; set; } = string.Empty;

        [JsonPropertyName("ipv6_dns2")]
        public string Ipv6Dns2 { get; set; } = string.Empty;

        // ========== Secure DNS (DoH / DoT) ==========
        [JsonPropertyName("secure_dns_enabled")]
        public bool IsSecureDnsEnabled { get; set; }

        [JsonPropertyName("secure_dns_mode")]
        public string SecureDnsMode { get; set; } = "DoH"; // "DoH" or "DoT"

        [JsonPropertyName("secure_dns_url")]
        public string SecureDnsUrl { get; set; } = string.Empty;

        // ========== Auto Tasks ==========
        [JsonPropertyName("auto_flush_dns")]
        public bool AutoFlushDns { get; set; }

        [JsonPropertyName("auto_renew_dhcp")]
        public bool AutoRenewDhcp { get; set; }

        // ========== Smart Triggers ==========
        [JsonPropertyName("auto_switch_enabled")]
        public bool IsAutoSwitchEnabled { get; set; }

        [JsonPropertyName("trigger_wifi_ssid")]
        public string TriggerWifiSsid { get; set; } = string.Empty;

        [JsonPropertyName("trigger_gateway_mac")]
        public string TriggerGatewayMac { get; set; } = string.Empty;

        // ========== Color Tagging & Icon ==========
        [JsonPropertyName("icon_symbol")]
        public string IconSymbol { get; set; } = "Globe"; // FluentIcons symbol name

        [JsonPropertyName("icon_color")]
        public string IconColor { get; set; } = "#00d2ff"; // Hex color

        [JsonPropertyName("tag_color")]
        public string TagColor { get; set; } = "#00d2ff"; // Profile card accent color

        // ========== Hotkey ==========
        [JsonPropertyName("shortcut_key")]
        public string ShortcutKey { get; set; } = string.Empty; // e.g. "Ctrl+Alt+1"

        // ========== Display Aliases (Not Serialized) ==========
        [JsonIgnore]
        public string Name => ProfileName;

        [JsonIgnore]
        public string Description => Note;

        [JsonIgnore]
        public string IpAddress => Ip;

        [JsonIgnore]
        public string InterfaceIcon => Interface.Contains("Wi-Fi", System.StringComparison.OrdinalIgnoreCase) || Interface.Contains("Wireless", System.StringComparison.OrdinalIgnoreCase) ? "Wifi" : "Connector";

        [JsonIgnore]
        public string DnsServers =>
            string.IsNullOrEmpty(Dns1) ? "N/A" :
            string.IsNullOrEmpty(Dns2) ? Dns1 : $"{Dns1} / {Dns2}";

        [JsonIgnore]
        public string Ipv6DnsServers =>
            string.IsNullOrEmpty(Ipv6Dns1) ? "N/A" :
            string.IsNullOrEmpty(Ipv6Dns2) ? Ipv6Dns1 : $"{Ipv6Dns1} / {Ipv6Dns2}";

        [JsonIgnore]
        public string NetworkType => Interface;

        [JsonIgnore]
        public string NetworkIconSymbol =>
            Interface.Contains("Wi-Fi", System.StringComparison.OrdinalIgnoreCase) ? "Wifi1" : "Connector";

        // ========== Runtime UI State (Not Serialized) ==========
        [ObservableProperty]
        [property: JsonIgnore]
        private bool _isActive;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _currentPing = "--";

        [ObservableProperty]
        [property: JsonIgnore]
        private string _pingColor = "#64748b";
    }
}
