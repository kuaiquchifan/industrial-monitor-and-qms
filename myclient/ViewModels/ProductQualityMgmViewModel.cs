using ReactiveUI;
using System.Collections.ObjectModel;

namespace myclient.ViewModels;

public class ProductQualityMgmViewModel : ReactiveObject
{
    // 总体质量指标
    public int InspectedQuantity => 12800;
    public int PassedQuantity => 12564;
    public int FailedQuantity => 236;
    public double PassRate => 98.16;
    public double DefectRate => 1.84;
    public double FirstPassYield => 96.80;
    public double ReworkRate => 1.15;
    public double ScrapRate => 0.69;

    // 检测进度
    public int PendingInspection => 186;
    public int InspectingQuantity => 54;
    public int CompletedInspection => 12800;
    public int InspectionPassedQuantity => 12564;
    public int InspectionFailedQuantity => 236;

    public ObservableCollection<QualityTrendItem> QualityTrend { get; } =
    [
        new("11-23", 97.42),
        new("11-24", 97.86),
        new("11-25", 96.95),
        new("11-26", 98.12),
        new("11-27", 97.68),
        new("11-28", 98.34),
        new("11-29", 98.16)
    ];

    public ObservableCollection<DefectStatisticItem> DefectStatistics { get; } =
    [
        new("外观缺陷", 72, "#D76B5D"),
        new("尺寸超差", 58, "#E6A23C"),
        new("功能异常", 46, "#5B8FD9"),
        new("标识缺失", 34, "#8C6BC1"),
        new("包装不良", 26, "#54A58F")
    ];

    public ObservableCollection<InspectionRecordItem> InspectionRecords { get; } =
    [
        new(
            "QC-20261129-001",
            "A 系列主板",
            "WO-10231",
            "A批次-291101",
            "尺寸、外观、功能",
            "GB/T 19001；产品检验规范 V2.1",
            "三坐标测量仪 / CMM-01",
            "张敏",
            new DateTime(2026, 11, 29, 8, 35, 0),
            "合格"),

        new(
            "QC-20261129-002",
            "B 系列控制器",
            "WO-10232",
            "B批次-291102",
            "功能、耐压、绝缘",
            "IEC 61010；出厂检验规范",
            "自动功能测试台 / FCT-02",
            "李强",
            new DateTime(2026, 11, 29, 9, 10, 0),
            "合格"),

        new(
            "QC-20261129-003",
            "C 系列检测仪",
            "WO-10233",
            "C批次-291103",
            "精度、显示、通信",
            "产品技术规格书 V3.0",
            "精密校准台 / CAL-01",
            "王芳",
            new DateTime(2026, 11, 29, 9, 42, 0),
            "不合格"),

        new(
            "QC-20261129-004",
            "D 系列传感器",
            "WO-10234",
            "D批次-291104",
            "灵敏度、响应时间",
            "传感器检验标准 V1.8",
            "传感器测试台 / SEN-03",
            "赵鹏",
            new DateTime(2026, 11, 29, 10, 15, 0),
            "检测中"),

        new(
            "QC-20261129-005",
            "E 系列驱动模块",
            "WO-10235",
            "E批次-291105",
            "外观、振动、输出",
            "出厂质量控制规范 V2.0",
            "振动测试仪 / VIB-02",
            "周琳",
            new DateTime(2026, 11, 29, 10, 30, 0),
            "待检")
    ];

    public ObservableCollection<QualityRecordItem> QualityRecords { get; } =
    [
        new(
            "QR-20261129-001",
            "A 系列主板",
            "A批次-291101",
            400,
            396,
            4,
            99.0,
            "已放行",
            "张敏"),

        new(
            "QR-20261129-002",
            "B 系列控制器",
            "B批次-291102",
            300,
            294,
            6,
            98.0,
            "已放行",
            "李强"),

        new(
            "QR-20261129-003",
            "C 系列检测仪",
            "C批次-291103",
            200,
            191,
            9,
            95.5,
            "待复检",
            "王芳"),

        new(
            "QR-20261129-004",
            "D 系列传感器",
            "D批次-291104",
            500,
            491,
            9,
            98.2,
            "质量审核中",
            "赵鹏")
    ];
}

public record QualityTrendItem(string Date, double PassRate)
{
    public double ChartHeight => Math.Clamp((PassRate - 90) * 16, 0, 150);
}

public record DefectStatisticItem(
    string DefectType,
    int Quantity,
    string Color)
{
    public double ChartWidth => Math.Clamp(Quantity * 3.3, 0, 280);
}

public record InspectionRecordItem(
    string InspectionId,
    string ProductName,
    string WorkOrderNo,
    string BatchNo,
    string InspectionItems,
    string InspectionStandard,
    string InspectionEquipment,
    string Inspector,
    DateTime InspectionTime,
    string Result);

public record QualityRecordItem(
    string RecordId,
    string ProductName,
    string BatchNo,
    int SampleQuantity,
    int PassedQuantity,
    int FailedQuantity,
    double PassRate,
    string Disposition,
    string Inspector);