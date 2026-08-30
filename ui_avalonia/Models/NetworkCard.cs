using FluentIcons.Common;

namespace ui_avalonia.Models
{
    public class NetworkCard
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string IpAddress { get; set; } = "N/A"; // Primary IPv4
        public System.Collections.Generic.List<string> IpAddresses { get; set; } = new(); // Multi-IP
        public string SubnetMask { get; set; } = "N/A";
        public string Gateway { get; set; } = "N/A";
        public bool IsDhcp { get; set; }
        
        public string Dns1 { get; set; } = "N/A";
        public string Dns2 { get; set; } = "N/A";
        
        public string Ipv6Address { get; set; } = "N/A";
        public string Ipv6PrefixLength { get; set; } = "64";
        public string Ipv6Gateway { get; set; } = "N/A";
        public bool IsIpv6Dhcp { get; set; }
        
        public string MacAddress { get; set; } = "N/A";
        public string SpoofedMac { get; set; } = string.Empty;
        public string DisplayName => $"{Name} ({IpAddress})";

        // Thuộc tính bổ sung cho Trạng thái và Icon hiển thị
        public string StatusColor { get; set; } = "#FF3B30"; // Mặc định đỏ (Disconnected)
        public string StatusText { get; set; } = "Disconnected";
        public bool IsOnline => StatusText == "Online";
        public bool IsLocalOnly => StatusText == "Local Only";
        public bool IsDisconnected => StatusText == "Disconnected";
        public Symbol CardIcon { get; set; } = Symbol.Connector; // LAN/Ethernet
        public bool IsVirtual { get; set; }
    }
}
