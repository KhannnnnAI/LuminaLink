# 📋 Kế hoạch thiết kế giao diện: Tự động lên lịch (Auto Scheduler)

## 🎯 Mục tiêu

Nâng cấp giao diện **SchedulerView** hiện tại (đơn giản, chỉ có Toggle + 2 card cấu hình) thành một **trang lên lịch chuyên nghiệp, trực quan** với:

1. **Theo dõi trực tuyến** (Real-time monitoring) — biểu đồ timeline, countdown đến lần chạy tiếp theo.
2. **Điều kiện kích hoạt thông minh** (Smart Triggers) — kích hoạt khi mất mạng, IP thay đổi, kết nối WiFi mới...
3. **Quản lý Jobs trực quan** — drag-drop, sửa/xóa, lịch sử chạy.
4. **UI nhất quán theme** — theo phong cách "glassmorphism neon" của dự án.

---

## 🏗️ Phân tích hiện trạng

### File hiện tại
- **SchedulerView.axaml** (121 dòng) — giao diện cũ:
  - Header + ToggleSwitch
  - 2 card: "Hẹn giờ hàng ngày" & "Xoay vòng Profile"
  - DataGrid danh sách jobs
  - Status panel

- **SchedulerViewModel.cs** (181 dòng) — logic hiện tại:
  - `ToggleScheduler()` — bật/tắt service
  - `ScheduleDaily()` — hẹn giờ một profile theo giờ
  - `ScheduleRotation()` — xoay vòng profile theo thời gian
  - `ClearJobs()` — xóa tất cả jobs
  - Properties: `Profiles`, `SelectedProfile`, `TimeOfDayStr`, `RotationMinutes`, `Jobs`

- **SchedulerService.cs** (162 dòng) — backend:
  - Timer tick mỗi 10 giây
  - Hỗ trợ 2 loại job: `daily` (theo giờ) & `interval` (xoay vòng)
  - Chưa có: conditions, event hooks, job persistence

### IPProfile.cs (mô hình dữ liệu)
- Hỗ trợ `shortcut_key`, `icon_symbol`, `tag_color` — đã sẵn sàng cho scheduling nâng cao.

---

## 🧩 Component mới cần thiết kế

### 1. SchedulerJob (mở rộng)
```csharp
public class SchedulerJob : ObservableObject
{
    // Identity
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;         // Tên tù chỉnh

    // Trigger type
    public SchedulerTriggerType TriggerType { get; set; }     // Daily, Interval, OnDisconnect, OnNetworkChange, OnWifiChange

    // Timing (Daily & Interval)
    public TimeSpan TimeOfDay { get; set; }
    public int IntervalMinutes { get; set; }
    public bool[] DaysOfWeek { get; set; } = new bool[7];     // Chủ nhật..Thứ 7

    // Smart Triggers (OnDisconnect, OnNetworkChange, OnWifiChange)
    public string? WatchNetworkInterface { get; set; }        // Theo dõi card nào
    public string? WatchGateway { get; set; }
    public string? WatchWifiSsid { get; set; }

    // Action (Profile/IP)
    public string ProfileName { get; set; } = string.Empty;   
    public string ActionType { get; set; } = string.Empty;    // "ApplyProfile", "SetDhcp"
    public string Ip { get; set; } = string.Empty;
    public string Subnet { get; set; } = string.Empty;
    public string Gateway { get; set; } = string.Empty;

    // Status
    public DateTime LastRun { get; set; }
    public DateTime? NextRun { get; set; }
    public string StatusText { get; set; } = "Đang chờ...";   // "Đã chạy 5 phút trước", "Lỗi kết nối"
    public bool IsEnabled { get; set; } = true;
}
```

### 2. SchedulerTriggerType (enum mới)
```csharp
public enum SchedulerTriggerType
{
    Daily,           // Hẹn giờ mỗi ngày
    Interval,        // Xoay vòng theo thời gian
    OnDisconnect,    // Khi mất kết nối internet
    OnNetworkChange, // Khi IP thay đổi
    OnWifiChange     // Khi đổi WiFi
}
```

---

## 🎨 Thiết kế giao diện (AXAML)

### Layout tổng thể (theo phong cách dự án)

```xml
<Grid RowDefinitions="Auto, *, Auto">
    <!-- HEADER -->
    <Grid Grid.Row="0" ColumnDefinitions="*, Auto" Margin="24,24,24,12">
        <!-- Title -->
        <StackPanel Orientation="Horizontal" Spacing="10">
            <ic:SymbolIcon Symbol="Clock" FontSize="24" Foreground="{DynamicResource TextPrimary}"/>
            <TextBlock Text="{Binding Local[menu_scheduler]}" .../>
        </StackPanel>
        <!-- Toggle + Status -->
        <StackPanel Grid.Column="1" Orientation="Horizontal" Spacing="12">
            <Border Background="{Binding StatusIndicatorColor}" Width="10" Height="10" CornerRadius="5"/>
            <TextBlock Text="{Binding Local[sched_running_status]}" />
            <ToggleSwitch IsChecked="{Binding IsSchedulerRunning}" Command="{Binding ToggleSchedulerCommand}"/>
        </StackPanel>
    </Grid>

    <!-- MAIN CONTENT -->
    <ScrollViewer Grid.Row="1">
        <StackPanel Spacing="20" Margin="24,0,24,24">

            <!-- TAB CONTROL -->
            <TabControl SelectedIndex="0">
                <!-- TAB 1: Lịch & Triggers -->
                <TabItem Header="Lịch (& Triggers)">
                    <!-- Card: Hẹn giờ hàng ngày -->
                    <!-- Card: Xoay vòng Profile -->
                    <!-- Card: Smart Triggers (mới) -->
                </TabItem>

                <!-- TAB 2: Quản lý Jobs -->
                <TabItem Header="Jobs đang chạy">
                    <!-- DataGrid nâng cấp -->
                </TabItem>

                <!-- TAB 3: Theo dõi thời gian thực -->
                <TabItem Header="Theo dõi (Realtime)">
                    <!-- Countdown timer -->
                    <!-- Timeline mini-chart -->
                    <!-- Lịch sử log -->
                </TabItem>
            </TabControl>

        </StackPanel>
    </ScrollViewer>

    <!-- FOOTER -->
    <StatusBar Grid.Row="2" ...>
        <!-- Next run info, total jobs -->
    </StatusBar>
</Grid>
```

### Card: Smart Triggers (mới)

```xml
<!-- Trigger on Internet Disconnect -->
<Border CornerRadius="12" Background="{DynamicResource CardBackground}" ...>
    <StackPanel Padding="24" Spacing="16">
        <TextBlock Text="Kích hoạt khi mất mạng" FontWeight="SemiBold"/>
        <TextBlock Text="Tự động chuyển sang profile dự phòng khi mất kết nối internet." FontSize="13" Foreground="{DynamicResource TextSecondary}"/>
        
        <ComboBox ItemsSource="{Binding Profiles}" SelectedItem="{Binding SelectedFailoverProfile}" />
        
        <StackPanel Orientation="Horizontal" Spacing="12">
            <CheckBox IsChecked="{Binding AutoTriggerDisconnectEnabled}" Content="Bật tính năng"/>
            <NumericUpDown Value="{Binding DisconnectRetryInterval}" Minimum="5" Maximum="300" FormatString="0 phút"/>
        </StackPanel>
        
        <Button Command="{Binding SaveTriggerDisconnectCommand}" Content="Lưu cấu hình trigger"/>
    </StackPanel>
</Border>
```

### DataGrid nâng cấp (Jobs list)

| Cột | Mô tả |
|-----|------|
| Tên công việc | Label |
| Trigger | Daily / Interval / OnDisconnect... |
| Thời gian | HH:MM (cho daily) hoặc mỗi X phút |
| Hành động | Profile name / DHCP |
| Trạng thái | "Đang chờ" / "Đã chạy 5' trước" / "Lỗi" |
| Kích hoạt | ToggleSwitch |
| Thao tác | Delete button |

### Tab: Theo dõi Realtime

```xml
<Border ...>
    <StackPanel Spacing="16">
        <!-- Countdown -->
        <StackPanel Orientation="Horizontal" Spacing="12">
            <ic:SymbolIcon Symbol="Clock" FontSize="20"/>
            <TextBlock Text="{Binding NextRunCountdownFormatted}" FontSize="16" FontWeight="Bold"/>
        </StackPanel>

        <!-- Mini timeline -->
        <ItemsControl ItemsSource="{Binding RunHistoryItems}">
            <ItemsControl.ItemsPanel>
                <ItemsPanel Vertical="Horizontal"/>
            </ItemsControl.ItemsPanel>
            <DataTemplate>
                <Border Background="{Binding StatusColor}" Width="60" Height="80">
                    <TextBlock Text="{Binding TimeStr}" FontSize="10"/>
                    <TextBlock Text="{Binding ProfileName}" FontSize="8"/>
                </Border>
            </DataTemplate>
        </ItemsControl>

        <!-- Run log -->
        <ItemsControl ItemsSource="{Binding LiveLogEntries}" ...>
            <!-- Mỗi entry: [10:15:23] Đã áp dụng profile "Văn phòng" thành công -->
        </ItemsControl>
    </StackPanel>
</Border>
```

---

## 🔌 ViewModel & Service mở rộng

### SchedulerViewModel.cs (mở rộng)

```csharp
// Properties mới
public ObservableCollection<SchedulerJob> Jobs { get; }
public ObservableCollection<IPProfile> Profiles { get; }
public SchedulerJob? SelectedJob { get; set; }

public string NextRunCountdownFormatted { get; }
public ObservableCollection<LogEntry> RunHistoryItems { get; }

// Commands mới
[RelayCommand] public void AddJob(SchedulerTriggerType type) { ... }
[RelayCommand] public void EditJob(SchedulerJob job) { ... }
[RelayCommand] public void DeleteJob(SchedulerJob job) { ... }
[RelayCommand] public void ToggleJob(SchedulerJob job) { ... }
[RelayCommand] public void SaveTriggerDisconnect() { ... }

// Live updates
private void StartPolling()
{
    // Polling mỗi 1 giây để cập nhật countdown
    _dispatcherTimer = new DispatcherTimer(TimeSpan.FromSeconds(1), ...);
}
```

### SchedulerService.cs (mở rộng)

```csharp
public class SchedulerService
{
    // Persistence
    public void SaveJobsToFile(string path) { ... }
    public void LoadJobsFromFile(string path) { ... }

    // Event hooks (cho smart triggers)
    public event Action? OnNetworkDisconnected;
    public event Action? OnIpChanged;
    public event Action? OnWifiSsidChanged;

    // Monitoring
    private NetworkMonitorAgent _monitor = new(); // Theo dõi card mạng định kỳ

    // Enhanced job execution
    private void OnTimerTick(object? state)
    {
        foreach (var job in _jobs.Where(j => j.IsEnabled))
        {
            // Daily check
            // Interval check
            // Smart trigger check (OnDisconnect, OnNetworkChange...)
        }
    }
}
```

---

## 🌐 Các trigger (Smart Triggers)

| Trigger | Điều kiện | Hành động |
|---------|-----------|-----------|
| `OnDisconnect` | Khi `PingDnsAsync("8.8.8.8")` thất bại liên tiếp X lần | Áp dụng profile dự phòng |
| `OnNetworkChange` | Khi IP gateway thay đổi (theo `NetworkCard.MacAddress` hoặc IP) | Chuyển profile theo location |
| `OnWifiChange` | Khi SSID WiFi thay đổi (`netsh wlan show interfaces`) | Tự động đổi profile văn phòng/nhà |

> Các trigger này được **poll qua NetworkService** mỗi ~30-60s, và tích hợp event vào `SchedulerService`.

---

## 📐 Responsive & Theme

- **Desktop (1366x768)**: Sidebar 260px giống hệ thống. Main content scroll.
- **Tablet (768px)**: Cards co lại 1 cột.
- **Theme**: Dùng `{DynamicResource}` cho tất cả màu — hỗ trợ Dark/Light/System như cấu hình hiện tại.

---

## 📅 Kế hoạch triển khai (Giai đoạn)

### Giai đoạn 1: Core (MVP - 2-3 ngày)
1. Mở rộng `SchedulerJob` model với `TriggerType`, `DaysOfWeek`, `IsEnabled`, `NextRun`.
2. Cập nhật `SchedulerService` hỗ trợ persistence + trigger types.
3. Nâng cấp `SchedulerViewModel` với polling countdown.

### Giai đoạn 2: UI (4-5 ngày)
1. Hoàn thiện `SchedulerView.axaml` với TabControl, Smart Triggers cards.
2. DataGrid nâng cấp: thêm cột trạng thái, toggle, thời gian next run.
3. Tab Realtime: countdown + mini timeline + live log.

### Giai đoạn 3: Smart Triggers (3-4 ngày)
1. Implement `OnDisconnect`, `OnNetworkChange`, `OnWifiChange` triggers trong service.
2. UI trigger cards + validation.
3. Testing.

### Giai đoạn 4: Polish (2 ngày)
1. Animation transitions (BrushTransition) cho status colors.
2. Sound/notification khi job chạy.
3. Localization keys mới cho tiếng Anh/Việt.

---

## 📦 Localization keys đề xuất thêm

| Key | EN | VI |
|-----|-----|------|
| `sched_auto_triggers` | Smart Triggers | Kích hoạt Thông minh |
| `sched_trigger_disconnect` | On Internet Disconnected | Khi Mất Kết Nối |
| `sched_trigger_ip_change` | On IP Change | Khi IP Thay Đổi |
| `sched_trigger_wifi_change` | On WiFi SSID Change | Khi Đổi WiFi |
| `sched_job_status_running` | Running now | Đang chạy |
| `sched_job_status_idle` | Scheduled | Đã lên lịch |
| `sched_job_status_error` | Failed | Lỗi |
| `sched_next_run` | Next run in: | Lần sau chạy trong: |
| `sched_realtime_tab` | Live Monitoring | Theo Dõi Thời Gian Thực |
| `sched_jobs_tab` | Job Manager | Quản Lý Jobs |
| `sched_schedule_tab` | Schedule & Triggers | Lịch & Triggers |

---

## 📝 Tóm tắt thay đổi

| Thành phần | Hành động |
|-----------|-----------|
| `SchedulerJob` (model) | Mở rộng: `TriggerType`, `DaysOfWeek`, `IsEnabled`, `NextRun`, `Name` |
| `SchedulerService.cs` | THÊM: Persistence, Smart Triggers, Event hooks, Network monitoring |
| `SchedulerViewModel.cs` | THÊM: `SelectedJob`, `NextRunCountdownFormatted`, Live polling, New Commands |
| `SchedulerView.axaml` | NÂNG CẤP: TabControl (3 tab), Smart Trigger cards, DataGrid nâng cấp, Realtime tab |
| `LocalizationService.cs` | THÊM: 10+ keys tiếng Anh/Việt |
