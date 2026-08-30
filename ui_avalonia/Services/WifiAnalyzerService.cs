using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ui_avalonia.Services
{
    public class WifiNetwork
    {
        public string Ssid { get; set; } = "Hidden Network";
        public string Bssid { get; set; } = string.Empty;
        public int SignalStrength { get; set; } // 0 - 100%
        public int Channel { get; set; }
        public string Band { get; set; } = "2.4 GHz"; // 2.4 GHz hoặc 5 GHz
        public string RadioType { get; set; } = string.Empty; // 802.11ax, 802.11ac, etc.
        public string Security { get; set; } = string.Empty;

        public string DisplaySignal => $"{SignalStrength}%";
        public string DisplayBand => Band;
    }

    public class ChannelInterferenceInfo
    {
        public int Channel { get; set; }
        public double CongestionScore { get; set; }
        public int NetworkCount { get; set; }
    }

    public class WifiAnalyzerService
    {
        public async Task<List<WifiNetwork>> ScanSurroundingWifiAsync()
        {
            var list = new List<WifiNetwork>();
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c netsh wlan show networks mode=bssid",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return list;

                string output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                list = ParseNetshWifiOutput(output);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error scanning WiFi: {ex.Message}");
            }
            return list;
        }

        public async Task<(string currentSsid, int currentChannel)> GetCurrentConnectedInterfaceInfoAsync()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c netsh wlan show interfaces",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var process = Process.Start(psi);
                if (process == null) return ("N/A", 0);

                string output = await process.StandardOutput.ReadToEndAsync();
                await process.WaitForExitAsync();

                string ssid = "N/A";
                int channel = 0;

                string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var rawLine in lines)
                {
                    string line = rawLine.Trim();
                    if (line.StartsWith("SSID") && line.Contains(":"))
                    {
                        ssid = line.Split(':', 2)[1].Trim();
                    }
                    else if (line.StartsWith("Channel") && line.Contains(":"))
                    {
                        string chStr = line.Split(':', 2)[1].Trim();
                        int.TryParse(chStr, out channel);
                    }
                }

                return (ssid, channel);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error checking wifi interfaces: {ex.Message}");
                return ("N/A", 0);
            }
        }

        private List<WifiNetwork> ParseNetshWifiOutput(string output)
        {
            var list = new List<WifiNetwork>();
            if (string.IsNullOrEmpty(output)) return list;

            string[] lines = output.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            string currentSsid = "";
            string currentSecurity = "";
            WifiNetwork? currentNetwork = null;

            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();

                // 1. Nhận dạng SSID mới
                if (line.StartsWith("SSID") && line.Contains(":"))
                {
                    var parts = line.Split(':', 2);
                    currentSsid = parts[1].Trim();
                    if (string.IsNullOrEmpty(currentSsid))
                    {
                        currentSsid = "[Hidden Network]";
                    }
                    continue;
                }

                // 2. Nhận dạng Authentication
                if (line.StartsWith("Authentication") && line.Contains(":"))
                {
                    currentSecurity = line.Split(':', 2)[1].Trim();
                    continue;
                }

                // 3. Nhận dạng BSSID (mỗi BSSID là một điểm phát cụ thể)
                if (line.StartsWith("BSSID") && line.Contains(":"))
                {
                    var parts = line.Split(':', 2);
                    string bssid = parts[1].Trim();

                    currentNetwork = new WifiNetwork
                    {
                        Ssid = currentSsid,
                        Security = currentSecurity,
                        Bssid = bssid
                    };
                    list.Add(currentNetwork);
                    continue;
                }

                // 4. Nhận dạng các thuộc tính dưới BSSID
                if (currentNetwork != null)
                {
                    if (line.StartsWith("Signal") && line.Contains(":"))
                    {
                        string sigStr = line.Split(':', 2)[1].Replace("%", "").Trim();
                        if (int.TryParse(sigStr, out int sig))
                        {
                            currentNetwork.SignalStrength = sig;
                        }
                    }
                    else if (line.StartsWith("Radio type") && line.Contains(":"))
                    {
                        currentNetwork.RadioType = line.Split(':', 2)[1].Trim();
                    }
                    else if (line.StartsWith("Channel") && line.Contains(":"))
                    {
                        string chStr = line.Split(':', 2)[1].Trim();
                        if (int.TryParse(chStr, out int channel))
                        {
                            currentNetwork.Channel = channel;
                            // Phân loại băng tần dựa trên kênh sóng
                            if (channel >= 1 && channel <= 14)
                            {
                                currentNetwork.Band = "2.4 GHz";
                            }
                            else if (channel >= 36)
                            {
                                currentNetwork.Band = "5 GHz";
                            }
                        }
                    }
                }
            }

            return list;
        }

        // ═══════════════════════ Optimization Algorithm ═══════════════════════

        public (string recommendation, Dictionary<int, int> channelCounts) AnalyzeChannels(List<WifiNetwork> networks, int currentChannel, string currentSsid)
        {
            var channelCounts = new Dictionary<int, int>();
            var interferenceMap = new Dictionary<int, double>();

            // Khởi tạo danh sách các kênh phổ biến
            // 2.4GHz: 1 - 13
            for (int i = 1; i <= 13; i++)
            {
                channelCounts[i] = 0;
                interferenceMap[i] = 0;
            }
            // 5GHz: một số kênh phổ thông
            int[] common5gChannels = { 36, 40, 44, 48, 149, 153, 157, 161, 165 };
            foreach (var ch in common5gChannels)
            {
                channelCounts[ch] = 0;
                interferenceMap[ch] = 0;
            }

            // Đếm số lượng AP trên mỗi kênh
            foreach (var net in networks)
            {
                int ch = net.Channel;
                if (channelCounts.ContainsKey(ch))
                {
                    channelCounts[ch]++;
                }
                else
                {
                    channelCounts[ch] = 1;
                    interferenceMap[ch] = 0;
                }

                // Tính toán điểm nhiễu dựa trên khoảng cách kênh (chỉ áp dụng chi tiết cho 2.4GHz do tính chất lấn kênh)
                if (ch >= 1 && ch <= 13)
                {
                    // Ở băng tần 2.4GHz, một trạm phát ở kênh `ch` sẽ gây nhiễu trong khoảng ± 4 kênh
                    // Độ nhiễu tỉ lệ thuận với cường độ tín hiệu (%)
                    double weight = net.SignalStrength / 100.0;
                    for (int targetCh = 1; targetCh <= 13; targetCh++)
                    {
                        int diff = Math.Abs(targetCh - ch);
                        if (diff == 0)
                        {
                            interferenceMap[targetCh] += weight * 1.0; // Nhiễu đồng kênh (Co-channel interference)
                        }
                        else if (diff < 5)
                        {
                            // Nhiễu kênh kề (Adjacent channel interference) giảm dần theo khoảng cách
                            interferenceMap[targetCh] += weight * (1.0 - diff * 0.20);
                        }
                    }
                }
                else if (ch >= 36)
                {
                    // Ở băng tần 5GHz, giả định nhiễu đồng kênh trực tiếp
                    double weight = net.SignalStrength / 100.0;
                    interferenceMap[ch] += weight * 1.0;
                }
            }

            if (networks.Count == 0)
            {
                return ("Không quét thấy mạng Wi-Fi nào xung quanh. Kênh hiện tại của bạn là tối ưu.", channelCounts);
            }

            // Xác định băng tần của kênh hiện tại
            bool is2g = currentChannel >= 1 && currentChannel <= 14;

            if (currentChannel <= 0)
            {
                return ("Vui lòng kết nối vào mạng Wi-Fi để nhận khuyến nghị tối ưu hóa kênh sóng.", channelCounts);
            }

            string recommendation = "";

            if (is2g)
            {
                // Đối với 2.4GHz, chỉ khuyên dùng 1, 6, 11
                int[] best2gCandidates = { 1, 6, 11 };
                int bestChannel = currentChannel;
                double bestScore = interferenceMap.ContainsKey(currentChannel) ? interferenceMap[currentChannel] : 999;

                foreach (var ch in best2gCandidates)
                {
                    double score = interferenceMap[ch];
                    if (score < bestScore - 0.2) // Chỉ khuyến nghị đổi nếu cải thiện được ít nhất 20%
                    {
                        bestScore = score;
                        bestChannel = ch;
                    }
                }

                int currentDevices = networks.Count(n => n.Channel == currentChannel);
                int overlappingDevices = networks.Count(n => n.Channel >= 1 && n.Channel <= 13 && Math.Abs(n.Channel - currentChannel) < 5);

                if (bestChannel != currentChannel)
                {
                    recommendation = $"Mạng Wi-Fi của bạn đang phát ở Kênh {currentChannel} (phát hiện {currentDevices} mạng cùng kênh, {overlappingDevices} mạng chồng lấn). Kênh này đang bị nhiễu sóng cao.\n\n👉 Khuyên dùng: Đổi kênh phát trên Router sang Kênh {bestChannel} (kênh sạch nhất hiện tại, ít bị chồng lấn sóng).";
                }
                else
                {
                    recommendation = $"Mạng Wi-Fi của bạn đang ở Kênh {currentChannel}. Đây là kênh phát sóng tối ưu nhất hiện tại trong băng tần 2.4 GHz tại khu vực của bạn.";
                }
            }
            else
            {
                // Đối với 5GHz, các kênh không chồng chéo, chỉ cần tìm kênh đồng tần ít thiết bị nhất
                int bestChannel = currentChannel;
                double bestScore = interferenceMap.ContainsKey(currentChannel) ? interferenceMap[currentChannel] : 999;

                foreach (var ch in common5gChannels)
                {
                    if (interferenceMap.ContainsKey(ch))
                    {
                        double score = interferenceMap[ch];
                        if (score < bestScore - 0.1)
                        {
                            bestScore = score;
                            bestChannel = ch;
                        }
                    }
                }

                int currentDevices = networks.Count(n => n.Channel == currentChannel);

                if (bestChannel != currentChannel)
                {
                    recommendation = $"Mạng Wi-Fi của bạn đang ở Kênh {currentChannel} (băng tần 5 GHz, phát hiện {currentDevices} thiết bị cùng kênh).\n\n👉 Khuyên dùng: Đổi kênh phát trên Router sang Kênh {bestChannel} để có kết nối thông thoáng hơn.";
                }
                else
                {
                    recommendation = $"Mạng Wi-Fi của bạn đang ở Kênh {currentChannel} (băng tần 5 GHz). Đây là kênh phát sóng tối ưu nhất trong khu vực của bạn.";
                }
            }

            return (recommendation, channelCounts);
        }
    }
}
