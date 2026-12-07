using ReactiveUI;
using System.Collections.ObjectModel;

namespace myclient.ViewModels;

public class ProductDataAnalysisViewModel : ReactiveObject
{
    // 核心指标
    public double Oee => 82.4;
    public double QualityRate => 98.2;
    public double EquipmentUtilizationRate => 86.7;
    public decimal EnergyConsumption => 18640m;

    // 生产计划与效率
    public int PlannedOutput => 12800;
    public int ActualOutput => 10680;
    public double CapacityAchievementRate => 83.4;
    public double ProductionEfficiency => 87.5;
    public double UnitTimeOutput => 445.0;
    public double ProductionCycle => 8.1;
    public double StandardCycle => 7.5;
    public double CapacityLoadRate => 89.6;
    public int AccumulatedProduction => 246850;

    // 停机指标
    public double TotalDowntimeMinutes => 286;
    public double PlannedDowntimeMinutes => 112;
    public double UnplannedDowntimeMinutes => 174;
    public double MtbfHours => 126.8;
    public double MttrMinutes => 28.5;
    public decimal DowntimeLoss => 68400m;

    // 成本指标
    public decimal TotalProductionCost => 1864500m;
    public decimal UnitProductCost => 174.58m;
    public decimal MaterialCost => 1038500m;
    public decimal LaborCost => 428000m;
    public decimal EquipmentOperationCost => 186000m;
    public decimal EnergyCost => 212000m;
    public decimal PlannedCost => 1750000m;
    public decimal ActualCost => 1864500m;

    // 能源消耗
    public decimal ElectricityConsumption => 14280m;
    public decimal WaterConsumption => 2860m;
    public decimal GasConsumption => 1500m;
    public decimal UnitProductEnergy => 1.746m;

    // 日产量趋势
    public ObservableCollection<DailyProductionItem> DailyProductionTrend { get; } =
    [
        new("11-23", 1120, 980),
        new("11-24", 1120, 1060),
        new("11-25", 1120, 1020),
        new("11-26", 1280, 1180),
        new("11-27", 1280, 1160),
        new("11-28", 1280, 1210),
        new("11-29", 1280, 1068)
    ];

    public ObservableCollection<PeriodProductionItem> PeriodProduction { get; } =
    [
        new("本周", 82680, 78420),
        new("本月", 246850, 258000),
        new("累计", 1246800, 1300000)
    ];

    public ObservableCollection<ProductDistributionItem> ProductDistribution { get; } =
    [
        new("A 系列主板", 4280),
        new("B 系列控制器", 2860),
        new("C 系列检测仪", 1420),
        new("D 系列传感器", 1240),
        new("E 系列驱动模块", 880)
    ];

    public ObservableCollection<LineProductionItem> LineComparison { get; } =
    [
        new("一号生产线", 4280, 90.4),
        new("二号生产线", 3860, 82.1),
        new("三号生产线", 2540, 76.8)
    ];

    public ObservableCollection<ShiftProductionItem> ShiftComparison { get; } =
    [
        new("早班", 4280, 40.1),
        new("中班", 3960, 37.1),
        new("晚班", 2440, 22.8)
    ];

    public ObservableCollection<OrderProgressItem> OrderProgress { get; } =
    [
        new("SO-202611-001", "A 系列主板", 5000, 4280, 85.6, "进行中"),
        new("SO-202611-002", "B 系列控制器", 3000, 2860, 95.3, "接近完成"),
        new("SO-202611-003", "C 系列检测仪", 2000, 1420, 71.0, "进行中"),
        new("SO-202611-004", "D 系列传感器", 1500, 1120, 74.7, "进行中"),
        new("SO-202611-005", "E 系列驱动模块", 880, 880, 100.0, "已完成")
    ];

    public ObservableCollection<DowntimeReasonItem> DowntimeReasons { get; } =
    [
        new("设备故障", 92, "#D76B5D"),
        new("模具调整", 54, "#E6A23C"),
        new("缺料等待", 46, "#5B8FD9"),
        new("设备保养", 38, "#54A58F"),
        new("质量检查", 24, "#8C6BC1")
    ];

    public ObservableCollection<EquipmentFailureItem> EquipmentFailures { get; } =
    [
        new("1", "EQ-2024-003", "工业焊接机器人", 8, 92, 12.5, "伺服系统过热"),
        new("2", "EQ-2024-001", "数控加工中心", 6, 68, 11.3, "主轴振动"),
        new("3", "EQ-2024-002", "自动化冲压机", 4, 52, 13.0, "传感器异常"),
        new("4", "EQ-2024-006", "注塑成型机", 3, 43, 14.3, "油温偏高"),
        new("5", "EQ-2024-005", "自动检测设备", 2, 31, 15.5, "通信中断")
    ];

    public ObservableCollection<CostStructureItem> CostStructure { get; } =
    [
        new("原材料成本", 1038500m, "#54A58F"),
        new("人工成本", 428000m, "#5B8FD9"),
        new("设备运行成本", 186000m, "#8C6BC1"),
        new("能源成本", 212000m, "#E6A23C")
    ];

    public ObservableCollection<EnergyTrendItem> EnergyTrend { get; } =
    [
        new("周一", 2410),
        new("周二", 2680),
        new("周三", 2520),
        new("周四", 2860),
        new("周五", 3120),
        new("周六", 2240),
        new("周日", 1680)
    ];

    public ObservableCollection<CostComparisonItem> CostComparison { get; } =
    [
        new("原材料", 980000m, 1038500m),
        new("人工", 410000m, 428000m),
        new("设备运行", 175000m, 186000m),
        new("能源", 185000m, 212000m)
    ];
}

public record DailyProductionItem(string Day, int Planned, int Actual)
{
    public double PlannedHeight => Math.Clamp(Planned / 9.0, 0, 160);
    public double ActualHeight => Math.Clamp(Actual / 9.0, 0, 160);
}

public record PeriodProductionItem(string Period, int ActualOutput, int PlannedOutput)
{
    public double AchievementRate =>
        PlannedOutput == 0 ? 0 : ActualOutput * 100.0 / PlannedOutput;
}

public record ProductDistributionItem(string ProductName, int Quantity)
{
    public double BarWidth => Math.Clamp(Quantity / 18.0, 0, 260);
}

public record LineProductionItem(
    string LineName,
    int Output,
    double Efficiency);

public record ShiftProductionItem(
    string ShiftName,
    int Output,
    double Percentage);

public record OrderProgressItem(
    string OrderNo,
    string ProductName,
    int PlannedQuantity,
    int CompletedQuantity,
    double CompletionRate,
    string Status);

public record DowntimeReasonItem(
    string Reason,
    double Minutes,
    string Color)
{
    public double BarWidth => Math.Clamp(Minutes * 2.5, 0, 250);
}

public record EquipmentFailureItem(
    string Rank,
    string EquipmentId,
    string EquipmentName,
    int FailureCount,
    double DowntimeMinutes,
    double MttrMinutes,
    string MainFailure);

public record CostStructureItem(
    string CostName,
    decimal Amount,
    string Color)
{
    public double BarWidth =>
        Math.Clamp((double)(Amount / 4500m), 0, 260);
}

public record EnergyTrendItem(string Day, double Consumption)
{
    public double ChartHeight =>
        Math.Clamp(Consumption / 22.0, 0, 160);
}

public record CostComparisonItem(
    string Category,
    decimal PlannedCost,
    decimal ActualCost)
{
    public decimal Difference => ActualCost - PlannedCost;

    public double PlannedHeight =>
        Math.Clamp((double)(PlannedCost / 6500m), 0, 150);

    public double ActualHeight =>
        Math.Clamp((double)(ActualCost / 6500m), 0, 150);
}