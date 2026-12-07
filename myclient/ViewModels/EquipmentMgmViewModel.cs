using System.Collections.ObjectModel;
using ReactiveUI;

namespace myclient.ViewModels;

public class EquipmentMgmViewModel : ReactiveObject
{
    public int TotalEquipment => 48;
    public int RunningEquipment => 39;
    public int StoppedEquipment => 5;
    public int MaintenanceEquipment => 4;
    public double AvailabilityRate => 81.3;
    public double TotalRunningHours => 126480;
    public int MonthlyFaultCount => 12;

    public ObservableCollection<EquipmentStatusChartItem> EquipmentStatusChart { get; } =
    [
        new("正常运行", 39, "#2E9A73", 195),
        new("停机", 5, "#D76B5D", 25),
        new("维修中", 4, "#E6A23C", 20)
    ];

    public ObservableCollection<EquipmentRuntimeChartItem> RuntimeChart { get; } =
    [
        new("周一", 132, 99),
        new("周二", 148, 111),
        new("周三", 141, 106),
        new("周四", 156, 117),
        new("周五", 164, 123),
        new("周六", 121, 91),
        new("周日", 108, 81)
    ];

    public ObservableCollection<EquipmentItem> EquipmentList { get; } =
    [
        new(
            "EQ-2024-001",
            "数控加工中心",
            "VMC-850",
            "海天",
            "一号车间",
            "一号生产线",
            "上海海天机械有限公司",
            new DateTime(2023, 3, 15),
            new DateTime(2023, 4, 20),
            10,
            "正常运行",
            18640),

        new(
            "EQ-2024-002",
            "自动化冲压机",
            "JH21-80",
            "金丰",
            "一号车间",
            "二号生产线",
            "金丰机床有限公司",
            new DateTime(2022, 6, 10),
            new DateTime(2022, 7, 1),
            12,
            "正常运行",
            22480),

        new(
            "EQ-2024-003",
            "工业焊接机器人",
            "KR 10 R1420",
            "KUKA",
            "二号车间",
            "三号生产线",
            "库卡自动化系统有限公司",
            new DateTime(2023, 10, 8),
            new DateTime(2023, 11, 2),
            10,
            "维修中",
            14820),

        new(
            "EQ-2024-004",
            "螺杆式压缩机",
            "GA75",
            "阿特拉斯",
            "动力车间",
            "公共动力线",
            "阿特拉斯动力技术公司",
            new DateTime(2021, 1, 20),
            new DateTime(2021, 2, 10),
            15,
            "正常运行",
            31450),

        new(
            "EQ-2024-005",
            "自动检测设备",
            "XT-VISION-900",
            "基恩士",
            "质量检测区",
            "检测线 A",
            "基恩士自动化有限公司",
            new DateTime(2024, 2, 18),
            new DateTime(2024, 3, 1),
            8,
            "停机",
            9860),

        new(
            "EQ-2024-006",
            "注塑成型机",
            "MA1600III",
            "海天国际",
            "三号车间",
            "四号生产线",
            "海天国际控股有限公司",
            new DateTime(2022, 9, 25),
            new DateTime(2022, 10, 18),
            12,
            "正常运行",
            19230)
    ];

    public ObservableCollection<EquipmentFaultRecord> FaultRecords { get; } =
    [
        new(
            "FT-20261128-001",
            "EQ-2024-003",
            "工业焊接机器人",
            new DateTime(2026, 11, 28, 9, 24, 0),
            "伺服电机过热",
            "停机",
            "李工",
            "更换电机散热风扇并检查润滑状态"),

        new(
            "FT-20261126-002",
            "EQ-2024-005",
            "自动检测设备",
            new DateTime(2026, 11, 26, 14, 10, 0),
            "视觉相机通信异常",
            "处理中",
            "王工",
            "重新配置网卡，待更换通信模块"),

        new(
            "FT-20261122-003",
            "EQ-2024-001",
            "数控加工中心",
            new DateTime(2026, 11, 22, 16, 35, 0),
            "主轴振动超限",
            "已修复",
            "张工",
            "检查主轴轴承并重新校准"),

        new(
            "FT-20261118-004",
            "EQ-2024-002",
            "自动化冲压机",
            new DateTime(2026, 11, 18, 11, 50, 0),
            "安全光栅误报警",
            "已修复",
            "赵工",
            "清洁光栅镜片并重新固定安装支架")
    ];
}

public record EquipmentStatusChartItem(
    string Status,
    int Count,
    string Color,
    double ChartWidth);

public record EquipmentRuntimeChartItem(
    string Day,
    double Hours,
    double ChartHeight);

public record EquipmentItem(
    string EquipmentId,
    string EquipmentName,
    string Model,
    string Brand,
    string Workshop,
    string ProductionLine,
    string Supplier,
    DateTime PurchaseDate,
    DateTime CommissioningDate,
    int ServiceLife,
    string Status,
    double RunningHours);

public record EquipmentFaultRecord(
    string FaultId,
    string EquipmentId,
    string EquipmentName,
    DateTime FaultTime,
    string FaultDescription,
    string RepairStatus,
    string Handler,
    string RepairDescription);