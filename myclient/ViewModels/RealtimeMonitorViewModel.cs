using System.Collections.ObjectModel;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using ReactiveUI;
using System.Windows.Threading;

namespace myclient.ViewModels;

public class RealtimeMonitorViewModel : ReactiveObject, IDisposable
{
    private readonly Random _random = new();
    private readonly DispatcherTimer _timer = new();
    private bool _disposed;

    private DateTime _lastUpdatedTime = DateTime.Now;
    private int _onlineEquipment;
    private int _alarmEquipment;
    private double _averageLoad;
    private double _averageTemperature;

    public int OnlineEquipment
    {
        get => _onlineEquipment;
        private set => this.RaiseAndSetIfChanged(ref _onlineEquipment, value);
    }

    public int TotalEquipment => 6;

    public int AlarmEquipment
    {
        get => _alarmEquipment;
        private set => this.RaiseAndSetIfChanged(ref _alarmEquipment, value);
    }

    public double AverageLoad
    {
        get => _averageLoad;
        private set => this.RaiseAndSetIfChanged(ref _averageLoad, value);
    }

    public double AverageTemperature
    {
        get => _averageTemperature;
        private set => this.RaiseAndSetIfChanged(ref _averageTemperature, value);
    }

    public DateTime LastUpdatedTime
    {
        get => _lastUpdatedTime;
        private set =>
            this.RaiseAndSetIfChanged(ref _lastUpdatedTime, value);
    }

    public ObservableCollection<EquipmentRealtimeData> EquipmentData { get; } = [];

    public ObservableCollection<RealtimeAlarm> AlarmRecords { get; } = [];

    public RealtimeMonitorViewModel()
    {
        InitializeData();

        _timer.Interval = TimeSpan.FromSeconds(2);
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    private void InitializeData()
    {
        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-001",
                "数控加工中心",
                "一号车间",
                62.4,
                0.62,
                2860,
                18.6,
                380,
                12.2,
                74.5,
                18.4,
                "运行中"));

        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-002",
                "自动化冲压机",
                "一号车间",
                57.8,
                0.58,
                1450,
                14.2,
                379,
                9.3,
                68.2,
                12.8,
                "运行中"));

        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-003",
                "工业焊接机器人",
                "二号车间",
                81.6,
                0.74,
                3200,
                22.8,
                385,
                15.4,
                92.1,
                8.6,
                "异常"));

        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-004",
                "螺杆式压缩机",
                "动力车间",
                69.1,
                0.69,
                2950,
                25.6,
                382,
                18.1,
                83.4,
                31.2,
                "运行中"));

        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-005",
                "自动检测设备",
                "质量检测区",
                42.7,
                0.31,
                0,
                0,
                0,
                0,
                0,
                0,
                "停机"));

        EquipmentData.Add(
            new EquipmentRealtimeData(
                "EQ-2024-006",
                "注塑成型机",
                "三号车间",
                67.2,
                0.65,
                1780,
                20.4,
                381,
                13.8,
                79.6,
                24.5,
                "运行中"));

        AlarmRecords.Add(
            new RealtimeAlarm(
                "ALM-2026112901",
                "EQ-2024-003",
                "工业焊接机器人",
                DateTime.Now.AddMinutes(-2),
                "高温预警",
                "设备温度达到 81.6°C，超过警戒值 80°C",
                "一级",
                "未处理"));

        UpdateSummary();
    }
    private void OnTimerTick(object? sender, EventArgs e)
    {
        RefreshData();
    }

    private void RefreshData()
    {
        var currentData = EquipmentData.ToList();

        for (var i = 0; i < currentData.Count; i++)
        {
            var item = currentData[i];

            if (item.Status == "停机")
            {
                continue;
            }

            var temperature = Math.Max(
                30,
                item.Temperature + NextChange(1.8));

            var pressure = Math.Max(
                0.1,
                item.Pressure + NextChange(0.03));

            var speed = Math.Max(
                0,
                item.MotorSpeed + NextChange(45));

            var current = Math.Max(
                0,
                item.Current + NextChange(0.8));

            var voltage = Math.Max(
                0,
                item.Voltage + NextChange(2));

            var power = Math.Max(
                0,
                item.Power + NextChange(0.5));

            var load = Math.Clamp(
                item.Load + NextChange(2.5),
                0,
                100);

            var flow = Math.Max(
                0,
                item.Flow + NextChange(0.9));

            var isWarning =
                temperature >= 80 ||
                load >= 90 ||
                voltage < 350 ||
                voltage > 405;

            EquipmentData[i] = item with
            {
                Temperature = Math.Round(temperature, 1),
                Pressure = Math.Round(pressure, 2),
                MotorSpeed = Math.Round(speed),
                Current = Math.Round(current, 1),
                Voltage = Math.Round(voltage),
                Power = Math.Round(power, 1),
                Load = Math.Round(load, 1),
                Flow = Math.Round(flow, 1),
                Status = isWarning ? "异常" : "运行中"
            };
        }

        LastUpdatedTime = DateTime.Now;
        UpdateSummary();
        AddRandomAlarm();
    }

    private double NextChange(double maximumChange)
    {
        return (_random.NextDouble() * 2 - 1) * maximumChange;
    }

    private void UpdateSummary()
    {
        OnlineEquipment = EquipmentData.Count(x => x.Status != "停机");
        AlarmEquipment = EquipmentData.Count(x => x.Status == "异常");

        var activeEquipment = EquipmentData
            .Where(x => x.Status != "停机")
            .ToList();

        AverageLoad = activeEquipment.Count == 0
            ? 0
            : activeEquipment.Average(x => x.Load);

        AverageTemperature = activeEquipment.Count == 0
            ? 0
            : activeEquipment.Average(x => x.Temperature);
    }

    private void AddRandomAlarm()
    {
        var warningEquipment = EquipmentData
            .FirstOrDefault(x => x.Status == "异常");

        if (warningEquipment is null || AlarmRecords.Count >= 20)
        {
            return;
        }

        var recentAlarmExists = AlarmRecords.Any(x =>
            x.EquipmentId == warningEquipment.EquipmentId &&
            x.AlarmTime > DateTime.Now.AddMinutes(-1));

        if (recentAlarmExists)
        {
            return;
        }

        var description = warningEquipment.Temperature >= 80
            ? $"设备温度达到 {warningEquipment.Temperature:F1}°C，超过警戒值 80°C"
            : $"设备负载达到 {warningEquipment.Load:F1}%，请检查设备运行状态";

        AlarmRecords.Insert(
            0,
            new RealtimeAlarm(
                $"ALM-{DateTime.Now:yyyyMMddHHmmss}",
                warningEquipment.EquipmentId,
                warningEquipment.EquipmentName,
                DateTime.Now,
                warningEquipment.Temperature >= 80 ? "高温预警" : "负载异常",
                description,
                warningEquipment.Load >= 95 ? "一级" : "二级",
                "未处理"));
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        _timer.Stop();
        _timer.Tick -= OnTimerTick;
    }
}

public record EquipmentRealtimeData(
    string EquipmentId,
    string EquipmentName,
    string Workshop,
    double Temperature,
    double Pressure,
    double MotorSpeed,
    double Current,
    double Voltage,
    double Power,
    double Load,
    double Flow,
    string Status)
{
    public double TemperatureBarHeight => Math.Clamp(Temperature * 1.6, 0, 150);

    public double LoadBarHeight => Math.Clamp(Load * 1.5, 0, 150);
}

public record RealtimeAlarm(
    string AlarmId,
    string EquipmentId,
    string EquipmentName,
    DateTime AlarmTime,
    string AlarmType,
    string AlarmDescription,
    string AlarmLevel,
    string ProcessStatus);