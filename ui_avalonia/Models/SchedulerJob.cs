using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ui_avalonia.Models
{
    public enum SchedulerTriggerType
    {
        Daily,
        Interval,
        OnDisconnect,
        OnNetworkChange,
        OnWifiChange
    }

    public partial class SchedulerJob : ObservableObject
    {
        [ObservableProperty]
        private string _id = Guid.NewGuid().ToString();

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private SchedulerTriggerType _triggerType = SchedulerTriggerType.Daily;

        [ObservableProperty]
        private TimeSpan _timeOfDay = new(8, 0, 0);

        [ObservableProperty]
        private bool[] _daysOfWeek = new bool[7] { true, true, true, true, true, true, true };

        [ObservableProperty]
        private int _intervalMinutes = 60;

        [ObservableProperty]
        private List<string> _profileList = new();

        [ObservableProperty]
        private string _profileName = string.Empty;

        [ObservableProperty]
        private string _interfaceName = string.Empty;

        [ObservableProperty]
        private string _actionType = "ApplyProfile";

        [ObservableProperty]
        private string _watchSsid = string.Empty;

        [ObservableProperty]
        private string _watchGatewayMac = string.Empty;

        [ObservableProperty]
        private int _disconnectThreshold = 3;

        [ObservableProperty]
        [property: JsonIgnore]
        private DateTime _lastRun;

        [ObservableProperty]
        [property: JsonIgnore]
        private DateTime? _nextRun;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _statusText = "Đang chờ...";

        [ObservableProperty]
        [property: JsonIgnore]
        private string _statusColor = "#64748b";

        [ObservableProperty]
        [property: JsonIgnore]
        private bool _isEnabled = true;

        [ObservableProperty]
        [property: JsonIgnore]
        private int _rotationIndex;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _triggerTypeText = string.Empty;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _scheduleText = string.Empty;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _actionText = string.Empty;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _nextRunText = string.Empty;

        [ObservableProperty]
        [property: JsonIgnore]
        private string _lastRunText = string.Empty;

        [JsonIgnore]
        public bool IsDaily => TriggerType == SchedulerTriggerType.Daily;

        [JsonIgnore]
        public bool IsInterval => TriggerType == SchedulerTriggerType.Interval;

        [JsonIgnore]
        public bool IsSmartTrigger => TriggerType is SchedulerTriggerType.OnDisconnect or SchedulerTriggerType.OnNetworkChange or SchedulerTriggerType.OnWifiChange;

        public string GetDayAbbreviations()
        {
            string[] days = { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            var selected = DaysOfWeek
                .Select((v, i) => v ? days[i] : null)
                .Where(x => x != null);
            return string.Join(", ", selected);
        }

        public string GetDayAbbreviationsEn()
        {
            string[] days = { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            var selected = DaysOfWeek
                .Select((v, i) => v ? days[i] : null)
                .Where(x => x != null);
            return string.Join(", ", selected);
        }
    }

    public partial class SchedulerLogEntry : ObservableObject
    {
        [ObservableProperty]
        private DateTime _timestamp = DateTime.Now;

        [ObservableProperty]
        private string _timeStr = string.Empty;

        [ObservableProperty]
        private string _message = string.Empty;

        [ObservableProperty]
        private string _color = "#64748b";

        [ObservableProperty]
        private string _icon = "ℹ️";
    }

    public partial class RunHistoryItem : ObservableObject
    {
        [ObservableProperty]
        private DateTime _timestamp = DateTime.Now;

        [ObservableProperty]
        private string _timeStr = string.Empty;

        [ObservableProperty]
        private string _profileName = string.Empty;

        [ObservableProperty]
        private string _statusColor = "#64748b";

        [ObservableProperty]
        private string _statusIcon = "⏳";
    }
}