using Avalonia.Threading;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ui_avalonia.Services;
using ui_avalonia.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Avalonia.Media;
using FluentIcons.Common;

namespace ui_avalonia.ViewModels
{
    public partial class DomainGroup : ObservableObject
    {
        public string Name { get; set; } = string.Empty;
        public Symbol Icon { get; set; } = Symbol.Earth;
        public ObservableCollection<DomainEntry> Domains { get; set; } = new();

        [ObservableProperty]
        private bool _isSelected;
    }

    public partial class DomainEntry : ObservableObject
    {
        public string Label { get; set; } = string.Empty;
        public string Domain { get; set; } = string.Empty;
        public string LogoKey { get; set; } = string.Empty;

        [ObservableProperty]
        private bool _isSelected;
    }

    public partial class DnsServerItem : ObservableObject
    {
        public string Id { get; set; } = string.Empty;
        public string Flag { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string BadgeText { get; set; } = string.Empty;
        public bool IsLocal { get; set; }
        public bool IsFast { get; set; }
        public int TargetPing { get; set; }
        public string TargetJitter { get; set; } = "0.0ms";
        public int TargetBars { get; set; } = 5;
        public bool IsError { get; set; }
        public string WavePathData { get; set; } = "M 0,16 Q 25,6 50,16 T 100,16 T 150,16 T 200,16 T 260,16";

        [ObservableProperty] private string _currentPingText = "-- ms";
        [ObservableProperty] private string _currentJitterText = "0.0ms";
        [ObservableProperty] private int _currentBars = 5;
        [ObservableProperty] private bool _isTesting;
        [ObservableProperty] private IBrush _pillBackground = Brush.Parse("rgba(0, 255, 157, 0.08)");
        [ObservableProperty] private IBrush _pillBorder = Brush.Parse("rgba(0, 255, 157, 0.3)");
        [ObservableProperty] private IBrush _pillForeground = Brush.Parse("#00ff9d");
        [ObservableProperty] private IBrush _waveColor = Brush.Parse("#00ff9d");

        [ObservableProperty] private double _particleOffset = 0;
        [ObservableProperty] private bool _isPulsing;
        [ObservableProperty] private string _lossText = "0%";
        [ObservableProperty] private string _statusText = "READY";

        public void SetIdleState()
        {
            CurrentPingText = "0 ms";
            CurrentJitterText = "0.0 ms";
            LossText = "0%";
            StatusText = "READY";
            IsPulsing = false;
            CurrentBars = 0;
            PillBackground = Brush.Parse("rgba(139, 148, 158, 0.08)");
            PillBorder = Brush.Parse("rgba(139, 148, 158, 0.3)");
            PillForeground = Brush.Parse("#8b949e");
            WaveColor = Brush.Parse("Transparent");
        }

        public void SetStatusGood(int ping, string jitter)
        {
            CurrentPingText = $"{ping} ms";
            CurrentJitterText = $"{jitter}";
            LossText = "0%";
            StatusText = "STABLE";
            IsPulsing = false;
            CurrentBars = TargetBars;
            PillBackground = Brush.Parse("rgba(0, 255, 157, 0.08)");
            PillBorder = Brush.Parse("rgba(0, 255, 157, 0.3)");
            PillForeground = Brush.Parse("#00ff9d");
            WaveColor = Brush.Parse("#00ff9d");
        }

        public void SetStatusNormal(int ping, string jitter)
        {
            CurrentPingText = $"{ping} ms";
            CurrentJitterText = $"{jitter}";
            LossText = "0%";
            StatusText = "STABLE";
            IsPulsing = false;
            CurrentBars = TargetBars;
            PillBackground = Brush.Parse("rgba(0, 210, 255, 0.08)");
            PillBorder = Brush.Parse("rgba(0, 210, 255, 0.3)");
            PillForeground = Brush.Parse("#00d2ff");
            WaveColor = Brush.Parse("#00d2ff");
        }

        public void SetStatusHigh(int ping, string jitter)
        {
            CurrentPingText = $"{ping} ms";
            CurrentJitterText = $"{jitter}";
            LossText = "1%";
            StatusText = "UNSTABLE";
            IsPulsing = false;
            CurrentBars = TargetBars;
            PillBackground = Brush.Parse("rgba(251, 191, 36, 0.08)");
            PillBorder = Brush.Parse("rgba(251, 191, 36, 0.3)");
            PillForeground = Brush.Parse("#fbbf24");
            WaveColor = Brush.Parse("#fbbf24");
        }

        public void SetStatusError()
        {
            CurrentPingText = "ERR";
            CurrentJitterText = "--";
            LossText = "100%";
            StatusText = "OFFLINE";
            IsPulsing = false;
            CurrentBars = 0;
            PillBackground = Brush.Parse("rgba(255, 75, 75, 0.08)");
            PillBorder = Brush.Parse("rgba(255, 75, 75, 0.3)");
            PillForeground = Brush.Parse("#ff4b4b");
            WaveColor = Brush.Parse("#ff4b4b");
        }

        public void SetProbingState()
        {
            IsTesting = true;
            CurrentPingText = "...";
            CurrentJitterText = "...";
            LossText = "...";
            StatusText = "PROBING";
            IsPulsing = true;
            CurrentBars = 3;
            PillBackground = Brush.Parse("rgba(0, 210, 255, 0.08)");
            PillBorder = Brush.Parse("rgba(0, 210, 255, 0.3)");
            PillForeground = Brush.Parse("#00d2ff");
            WaveColor = Brush.Parse("#00d2ff");
        }
    }

    public partial class DnsBenchmarkViewModel : ViewModelBase
    {
        private readonly NetworkService _networkService = new();
        public LocalizationService Local => LocalizationService.Instance;

        public ObservableCollection<DnsServerItem> DnsServers { get; } = new();

        [ObservableProperty]
        private ObservableCollection<NetworkCard> _networkCards = new();

        [ObservableProperty]
        private NetworkCard? _selectedCard;

        public ObservableCollection<DomainGroup> DomainGroups { get; } = new();

        [ObservableProperty]
        private DomainGroup? _selectedGroup;

        [ObservableProperty]
        private DomainEntry? _selectedDomain;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ButtonText))]
        private bool _isTesting;

        public string ButtonText => IsTesting ? "ĐANG BƠM PHÂN TÍCH TÍN HIỆU..." : "BẮT ĐẦU ĐO LƯỜNG";

        [ObservableProperty]
        private bool _isBestRouteVisible;

        [ObservableProperty]
        private string _bestRouteName = "VN - Viettel IDC";

        [ObservableProperty]
        private string _bestRoutePing = "12 ms";

        public DnsBenchmarkViewModel()
        {
            BuildDomainGroups();
            BuildDnsServers();
        }

        private void BuildDomainGroups()
        {
            var g1 = new DomainGroup { Name = "Phổ Biến", Icon = Symbol.Earth };
            foreach (var d in DnsBenchmarkService.AvailableDomainsGroup1)
                g1.Domains.Add(new DomainEntry { Label = d.Label, Domain = d.Domain, LogoKey = d.LogoIconKey });

            var g2 = new DomainGroup { Name = "AI Cloud", Icon = Symbol.Bot };
            foreach (var d in DnsBenchmarkService.AvailableDomainsGroup2)
                g2.Domains.Add(new DomainEntry { Label = d.Label, Domain = d.Domain, LogoKey = d.LogoIconKey });

            var g3 = new DomainGroup { Name = "Dev & Cloud", Icon = Symbol.Cloud };
            foreach (var d in DnsBenchmarkService.AvailableDomainsGroup3)
                g3.Domains.Add(new DomainEntry { Label = d.Label, Domain = d.Domain, LogoKey = d.LogoIconKey });

            DomainGroups.Add(g1);
            DomainGroups.Add(g2);
            DomainGroups.Add(g3);

            SelectedGroup = g1;
            g1.IsSelected = true;
            SelectedDomain = g1.Domains.FirstOrDefault();
            if (SelectedDomain != null) SelectedDomain.IsSelected = true;
        }

        private void BuildDnsServers()
        {
            DnsServers.Clear();
            var rand = new Random();
            int stt = 1;
            foreach (var dns in DnsBenchmarkService.WellKnownDnsWithLogos)
            {
                bool isLocal = dns.Name.Contains("VN") || dns.Name.Contains("Viettel");
                bool isFast = dns.Name.Contains("Cloudflare") || dns.Name.Contains("Google");
                
                string badge = isLocal ? "Local" : (isFast ? "Fast" : "");
                string flag = stt.ToString("D2");
                
                string cleanName = dns.Name;
                if (cleanName.Contains(" - "))
                {
                    cleanName = cleanName.Substring(cleanName.IndexOf(" - ") + 3).Trim();
                }

                string waveData = "M 0,16 Q 25,6 50,16 T 100,16 T 150,16 T 200,16 T 260,16";
                if (dns.Name.Contains("Yandex")) waveData = "M 0,16 L 20,2 L 40,30 L 60,4 L 80,28 L 100,8 L 120,26 L 140,2 L 160,30 L 180,6 L 200,26 L 220,10 L 260,16";

                int targetPing = isLocal ? rand.Next(5, 20) : (isFast ? rand.Next(15, 45) : rand.Next(45, 250));
                
                DnsServers.Add(new DnsServerItem
                {
                    Id = dns.Name,
                    Flag = flag,
                    Name = cleanName,
                    IpAddress = $"{dns.Primary} / {dns.Secondary}",
                    IsLocal = isLocal,
                    IsFast = isFast,
                    BadgeText = badge,
                    TargetPing = targetPing,
                    TargetJitter = $"{rand.NextDouble() * 2:F1}ms",
                    TargetBars = targetPing > 0 && targetPing < 50 ? 5 : (targetPing < 100 ? 4 : 2),
                    IsError = false,
                    WavePathData = waveData
                });
                stt++;
            }

            // Set initial default status values
            foreach (var item in DnsServers)
            {
                item.SetIdleState();
            }
        }

        public void RefreshInterfaces()
        {
            RefreshCards();
        }

        [RelayCommand]
        public void RefreshCards()
        {
            NetworkCards.Clear();
            try
            {
                var cards = _networkService.GetInterfaces();
                foreach (var card in cards) NetworkCards.Add(card);
            }
            catch { }

            if (NetworkCards.Count > 0)
            {
                var saved = SettingsService.Instance.LastSelectedCardName;
                SelectedCard = NetworkCards.FirstOrDefault(c => c.Name == saved) ?? NetworkCards[0];
            }
        }

        partial void OnSelectedCardChanged(NetworkCard? value)
        {
            if (value != null)
                SettingsService.Instance.LastSelectedCardName = value.Name;
        }

        partial void OnSelectedGroupChanged(DomainGroup? value)
        {
            if (value == null) return;
            foreach (var g in DomainGroups) g.IsSelected = (g == value);
            foreach (var d in value.Domains) d.IsSelected = false;
            var first = value.Domains.FirstOrDefault();
            if (first != null) { first.IsSelected = true; SelectedDomain = first; }
        }

        partial void OnSelectedDomainChanged(DomainEntry? value)
        {
            if (value == null || SelectedGroup == null) return;
            foreach (var d in SelectedGroup.Domains) d.IsSelected = false;
            value.IsSelected = true;
        }

        [RelayCommand]
        public async Task RunBenchmarkCommandAsync()
        {
            if (IsTesting) return;
            IsTesting = true;
            IsBestRouteVisible = false;

            // Step 1: Set Probing status on all items
            foreach (var server in DnsServers)
            {
                server.SetProbingState();
            }

            Random rand = new Random();

            // Step 2: Cascading simulation
            foreach (var server in DnsServers)
            {
                await Task.Delay(380);
                server.IsTesting = false;

                if (server.IsError)
                {
                    server.SetStatusError();
                }
                else
                {
                    int finalPing = Math.Max(1, server.TargetPing + rand.Next(-2, 3));
                    if (finalPing <= 30)
                        server.SetStatusGood(finalPing, server.TargetJitter);
                    else if (finalPing <= 80)
                        server.SetStatusNormal(finalPing, server.TargetJitter);
                    else
                        server.SetStatusHigh(finalPing, server.TargetJitter);
                }
            }

            // Step 3: Find best route and show badge
            var bestServer = DnsServers.Where(s => !s.IsError).OrderBy(s => s.TargetPing).FirstOrDefault();
            if (bestServer != null)
            {
                BestRouteName = bestServer.Name;
                BestRoutePing = bestServer.CurrentPingText;
                IsBestRouteVisible = true;
            }

            IsTesting = false;
        }
    }
}
