using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FluentIcons.Common;

namespace ui_avalonia.Services
{
    public partial class DnsBenchmarkResult : CommunityToolkit.Mvvm.ComponentModel.ObservableObject
    {
        public string Name { get; set; } = string.Empty;
        public string PrimaryIp { get; set; } = string.Empty;
        public string SecondaryIp { get; set; } = string.Empty;
        public string IpAddress => PrimaryIp;
        public string LogoPath { get; set; } = string.Empty;

        public double AverageMs { get; set; } = -1;

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        [CommunityToolkit.Mvvm.ComponentModel.NotifyPropertyChangedFor(nameof(StabilityPercentage))]
        [CommunityToolkit.Mvvm.ComponentModel.NotifyPropertyChangedFor(nameof(StabilityText))]
        private int _successCount;

        public double StabilityPercentage => (SuccessCount / 5.0) * 100;
        public string StabilityText => HasResult ? $"{SuccessCount * 20}%" : "-- %";

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        private string _pingDisplay = "-- ms";

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        private bool _isTesting;

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        private bool _hasResult;

        [CommunityToolkit.Mvvm.ComponentModel.ObservableProperty]
        private Avalonia.Media.IBrush _statusColorBrush = Avalonia.Media.Brush.Parse("#4b5563");

        public System.Collections.ObjectModel.ObservableCollection<Avalonia.Media.IBrush> PacketColors { get; set; }

        public DnsBenchmarkResult()
        {
            PacketColors = new System.Collections.ObjectModel.ObservableCollection<Avalonia.Media.IBrush>();
            for (int i = 0; i < 5; i++) PacketColors.Add(Avalonia.Media.Brush.Parse("#232833"));
        }

        public void Reset()
        {
            HasResult = false;
            IsTesting = false;
            PingDisplay = "-- ms";
            StatusColorBrush = Avalonia.Media.Brush.Parse("#4b5563");
            AverageMs = -1;
            SuccessCount = 0;
            // PacketColors phải được cập nhật trên UI Thread
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                for (int i = 0; i < 5; i++)
                    PacketColors[i] = Avalonia.Media.Brush.Parse("#232833");
            });
        }
    }

    public class DnsBenchmarkService
    {
        public static readonly List<(string Name, string Primary, string Secondary, string Logo)> WellKnownDnsWithLogos = new()
        {
            ("US - Google Public DNS", "8.8.8.8", "8.8.4.4", "avares://ui_avalonia/Assets/Logo/google.svg"),
            ("US - OpenDNS", "208.67.222.222", "208.67.220.220", "avares://ui_avalonia/Assets/Logo/digitalocean.svg"),
            ("RU - Yandex", "77.88.8.1", "77.88.8.8", "avares://ui_avalonia/Assets/Logo/wikipedia.svg"),
            ("AU - Cloudflare", "1.1.1.1", "1.0.0.1", "avares://ui_avalonia/Assets/Logo/cloudflare.svg"),
            ("RU - AdGuard Family", "176.103.130.132", "176.103.130.134", "avares://ui_avalonia/Assets/Logo/poe.svg"),
            ("US - Norton ConnectSafe Basic", "199.85.126.10", "199.85.127.10", "avares://ui_avalonia/Assets/Logo/aws.svg"),
            ("US - Neustar Business Secure", "156.154.70.4", "156.154.71.4", "avares://ui_avalonia/Assets/Logo/vercel.svg")
        };

        private const int Rounds = 5;
        private const int TimeoutMs = 2000;

        public static readonly List<(string Label, string Domain, Symbol Icon, string LogoIconKey, string LogoColor, string IconSource)> AvailableDomainsGroup1 = new()
        {
            ("Google",          "www.google.com",       Symbol.Search,      "Logo_google",               "#4285F4", "SimpleIcons"),
            ("Facebook",        "www.facebook.com",     Symbol.Book,        "Logo_facebook",             "#1877F2", "SimpleIcons"),
            ("YouTube",         "www.youtube.com",      Symbol.Play,        "Logo_youtube",              "#FF0000", "SimpleIcons"),
            ("TikTok",          "www.tiktok.com",       Symbol.MusicNote2,  "Logo_tiktok",               "#FE2C55", "SimpleIcons"),
            ("Wikipedia",       "www.wikipedia.org",    Symbol.Book,        "Logo_wikipedia",            "#B3B3B3", "SimpleIcons"),
            ("Netflix",         "www.netflix.com",      Symbol.Play,        "Logo_netflix",              "#E50914", "SimpleIcons"),
            ("Twitter / X",     "www.twitter.com",      Symbol.Chat,        "Logo_x",                    "#E0E0E0", "SimpleIcons"),
            ("Instagram",       "www.instagram.com",    Symbol.Camera,      "Logo_instagram",            "#E1306C", "SimpleIcons"),
            ("Steam",           "store.steampowered.com",Symbol.Globe,      "Logo_steam",                "#66C0F4", "SimpleIcons"),
            ("Cloudflare",      "www.cloudflare.com",   Symbol.Cloud,       "Logo_cloudflare",           "#F38020", "SimpleIcons"),
        };

        /// <summary>Nhóm 2: AI Cloud</summary>
        public static readonly List<(string Label, string Domain, Symbol Icon, string LogoIconKey, string LogoColor, string IconSource)> AvailableDomainsGroup2 = new()
        {
            ("ChatGPT",         "chatgpt.com",          Symbol.Globe,       "Logo_openai",               "#10A37F", "SimpleIcons"),
            ("Gemini",          "gemini.google.com",    Symbol.Globe,       "Logo_gemini",               "#1A73E8", "SimpleIcons"),
            ("Claude",          "claude.ai",            Symbol.Globe,       "Logo_claude",               "#D97706", "SimpleIcons"),
            ("Cursor",          "www.cursor.com",       Symbol.Globe,       "Logo_cursor",               "#00E5FF", "FontAwesome"),
            ("GitHub Copilot",  "copilot.github.com",   Symbol.Globe,       "Logo_github-copilot",       "#8B5CF6", "SimpleIcons"),
            ("Hugging Face",    "huggingface.co",       Symbol.Globe,       "Logo_hugging-face",         "#FFD21E", "SimpleIcons"),
            ("Perplexity",      "www.perplexity.ai",    Symbol.Globe,       "Logo_perplexity",           "#10B981", "SimpleIcons"),
            ("ElevenLabs",      "elevenlabs.io",        Symbol.Globe,       "Logo_elevenlabs",           "#F1E4C3", "SimpleIcons"),
            ("Poe",             "poe.com",              Symbol.Globe,       "Logo_poe",                  "#9A3412", "SimpleIcons"),
            ("Suno",            "suno.com",             Symbol.Globe,       "Logo_suno",                 "#FFFFFF", "SimpleIcons"),
        };

        /// <summary>Nhóm 3: Cloud Services</summary>
        public static readonly List<(string Label, string Domain, Symbol Icon, string LogoIconKey, string LogoColor, string IconSource)> AvailableDomainsGroup3 = new()
        {
            ("AWS",             "aws.amazon.com",       Symbol.Globe,       "Logo_aws",                  "#FF9900", "FontAwesome"),
            ("Google Cloud",    "cloud.google.com",     Symbol.Globe,       "Logo_google-cloud",         "#4285F4", "SimpleIcons"),
            ("Azure",           "azure.microsoft.com",  Symbol.Globe,       "Logo_azure-azure-a",        "#0089D6", "FontAwesome"),
            ("Cloudflare Web",  "www.cloudflare.com",   Symbol.Globe,       "Logo_cloudflare",           "#F38020", "SimpleIcons"),
            ("DigitalOcean",    "www.digitalocean.com", Symbol.Globe,       "Logo_digitalocean",         "#0080FF", "SimpleIcons"),
            ("GitHub",          "github.com",           Symbol.Globe,       "Logo_github",               "#8B949E", "SimpleIcons"),
            ("GitLab",          "gitlab.com",           Symbol.Globe,       "Logo_gitlab",               "#E24329", "SimpleIcons"),
            ("Vercel",          "vercel.com",           Symbol.Globe,       "Logo_vercel",               "#FFFFFF", "SimpleIcons"),
            ("Netlify",         "www.netlify.com",      Symbol.Globe,       "Logo_netlify",              "#00C7B7", "SimpleIcons"),
            ("Firebase",        "firebase.google.com",  Symbol.Globe,       "Logo_firebase",             "#FFCA28", "SimpleIcons"),
        };

        /// <summary>10 DNS server nổi tiếng</summary>
        public static readonly List<(string Name, string Primary, string Secondary)> WellKnownDns = new()
        {
            ("Cloudflare",      "1.1.1.1",          "1.0.0.1"),
            ("Google",          "8.8.8.8",           "8.8.4.4"),
            ("Quad9",           "9.9.9.9",           "149.112.112.112"),
            ("OpenDNS",         "208.67.222.222",    "208.67.220.220"),
            ("AdGuard",         "94.140.14.14",      "94.140.15.15"),
            ("NextDNS",         "45.90.28.0",        "45.90.30.0"),
            ("Comodo",          "8.26.56.26",        "8.20.247.20"),
            ("CleanBrowsing",   "185.228.168.9",     "185.228.169.9"),
            ("Alternate DNS",   "76.76.19.19",       "76.223.122.150"),
            ("DNS.WATCH",       "84.200.69.80",      "84.200.70.40"),
        };

        /// <summary>
        /// Đo DNS thực tế cho một server và cập nhật trực tiếp UI.
        /// </summary>
        public async Task MeasureDnsAsync(
            DnsBenchmarkResult result,
            string domain, 
            CancellationToken cancellationToken)
        {
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                result.IsTesting = true;
                result.HasResult = false;
                for (int j = 0; j < 5; j++)
                    result.PacketColors[j] = Avalonia.Media.Brush.Parse("#232833");
            });

            try
            {
                var measurements = new List<double>();
                var testingColor = Avalonia.Media.Brush.Parse("#00d2ff");

                // Warm-up: 1 lần không tính
                try { await QueryDnsViaUdpAsync(result.PrimaryIp, domain, cancellationToken); } catch (OperationCanceledException) { throw; } catch { }
                await Task.Delay(30, cancellationToken);

                for (int i = 0; i < Rounds; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    
                    int captured = i;
                    Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                        result.PacketColors[captured] = testingColor);

                    double ms = await QueryDnsViaUdpAsync(result.PrimaryIp, domain, cancellationToken);
                    
                    if (ms >= 0)
                    {
                        measurements.Add(ms);
                        result.SuccessCount++;
                    }

                    if (i < Rounds - 1)
                        await Task.Delay(40, cancellationToken);
                }

                // Chốt kết quả
                Avalonia.Media.IBrush resultColor;
                string pingText;
                
                if (measurements.Count > 0)
                {
                    result.AverageMs = Math.Round(measurements.Average(), 0);
                    
                    if (result.AverageMs <= 20)      resultColor = Avalonia.Media.Brush.Parse("#00ff9d");
                    else if (result.AverageMs <= 50) resultColor = Avalonia.Media.Brush.Parse("#00d2ff");
                    else if (result.AverageMs <= 80) resultColor = Avalonia.Media.Brush.Parse("#fbbf24");
                    else                             resultColor = Avalonia.Media.Brush.Parse("#ff4b4b");

                    pingText = $"{result.AverageMs} ms";
                }
                else
                {
                    resultColor = Avalonia.Media.Brush.Parse("#ff4b4b");
                    pingText = "LỖI / TIMEOUT";
                }

                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    for (int i = 0; i < Rounds; i++)
                        result.PacketColors[i] = resultColor;

                    result.StatusColorBrush = resultColor;
                    result.PingDisplay = pingText;
                    result.HasResult = true;
                    result.IsTesting = false;
                });
            }
            catch (OperationCanceledException)
            {
                Avalonia.Threading.Dispatcher.UIThread.Post(() =>
                {
                    result.IsTesting = false;
                });
                throw;
            }
        }

        private static async Task<double> QueryDnsViaUdpAsync(string dnsServerIp, string domain, CancellationToken cancellationToken)
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeoutMs);

            try
            {
                byte[] query = BuildDnsQuery(domain);
                using var udp = new UdpClient();
                udp.Connect(IPAddress.Parse(dnsServerIp), 53);

                var sw = Stopwatch.StartNew();
                await udp.SendAsync(query, query.Length).WaitAsync(cts.Token);
                var result = await udp.ReceiveAsync(cts.Token);
                sw.Stop();

                return result.Buffer.Length >= 12 ? sw.Elapsed.TotalMilliseconds : -1;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch
            {
                return -1;
            }
        }

        private static byte[] BuildDnsQuery(string domain)
        {
            var packet = new List<byte>();
            var id = BitConverter.GetBytes((ushort)new Random().Next(1, 65535));
            packet.Add(id[1]); packet.Add(id[0]);
            packet.Add(0x01); packet.Add(0x00); // Flags
            packet.Add(0x00); packet.Add(0x01); // QDCOUNT
            packet.Add(0x00); packet.Add(0x00); // ANCOUNT
            packet.Add(0x00); packet.Add(0x00); // NSCOUNT
            packet.Add(0x00); packet.Add(0x00); // ARCOUNT
            foreach (var part in domain.Split('.'))
            {
                packet.Add((byte)part.Length);
                foreach (char c in part) packet.Add((byte)c);
            }
            packet.Add(0x00);           // QNAME terminator
            packet.Add(0x00); packet.Add(0x01); // QTYPE = A
            packet.Add(0x00); packet.Add(0x01); // QCLASS = IN
            return packet.ToArray();
        }
    }
}
