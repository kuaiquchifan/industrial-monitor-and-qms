using ReactiveUI;
using System.Collections.ObjectModel;

namespace myclient.ViewModels;

public class MaterialMgmViewModel : ReactiveObject
{
    // 库存总览
    public int TotalMaterialTypes => 368;
    public decimal TotalStockQuantity => 186420;
    public decimal InventoryValue => 4286500;
    public decimal AvailableStock => 156280;
    public decimal ReservedStock => 18240;
    public decimal PendingInspectionStock => 7860;
    public decimal BlockedStock => 4040;
    public int LowStockItems => 12;

    // 入库指标
    public decimal TodayInboundQuantity => 4280;
    public decimal MonthlyInboundQuantity => 68240;
    public int PendingInboundOrders => 8;
    public decimal PendingInboundInspection => 1260;
    public double InboundPassRate => 98.6;
    public double SupplierDeliveryRate => 96.8;
    public int InboundExceptions => 3;

    // 领料指标
    public decimal TodayIssuedQuantity => 3680;
    public decimal MonthlyIssuedQuantity => 59420;
    public int PendingIssueWorkOrders => 16;
    public int IssuedWorkOrders => 84;
    public decimal ProductionReturnQuantity => 420;
    public double IssueTimelinessRate => 97.4;
    public int ShortageWorkOrders => 4;

    public ObservableCollection<MaterialStockItem> StockItems { get; } =
    [
        new(
            "MAT-001",
            "铝合金型材",
            "AL6061-T6",
            "kg",
            "原材料",
            12800,
            10800,
            1600,
            400,
            0,
            5000,
            38.5m,
            "A-01-02",
            "宁波金属材料有限公司",
            "正常"),

        new(
            "MAT-002",
            "控制芯片",
            "STM32F407VGT6",
            "pcs",
            "电子元件",
            8600,
            6200,
            2000,
            300,
            100,
            3000,
            48.2m,
            "B-03-05",
            "深圳电子科技有限公司",
            "正常"),

        new(
            "MAT-003",
            "工业润滑油",
            "VG68",
            "L",
            "辅助材料",
            860,
            640,
            120,
            80,
            20,
            500,
            62.0m,
            "C-02-01",
            "上海润滑材料有限公司",
            "低库存"),

        new(
            "MAT-004",
            "不锈钢螺栓",
            "M8×30-304",
            "pcs",
            "标准件",
            45600,
            38200,
            6000,
            1200,
            200,
            10000,
            0.82m,
            "A-05-04",
            "苏州标准件制造有限公司",
            "正常"),

        new(
            "MAT-005",
            "PCB 主板",
            "PCB-A-2401",
            "pcs",
            "半成品",
            2400,
            1720,
            500,
            180,
            0,
            1000,
            128.0m,
            "D-01-03",
            "东莞精密电路有限公司",
            "正常"),

        new(
            "MAT-006",
            "密封圈",
            "OR-45-NBR",
            "pcs",
            "易耗件",
            320,
            220,
            60,
            20,
            20,
            300,
            2.6m,
            "C-04-02",
            "无锡密封件有限公司",
            "低库存")
    ];

    public ObservableCollection<MaterialConsumptionItem> ConsumptionTrend { get; } =
    [
        new("周一", 7420, 7200),
        new("周二", 8160, 7980),
        new("周三", 7680, 7540),
        new("周四", 8920, 8640),
        new("周五", 9560, 9240),
        new("周六", 6240, 6080),
        new("周日", 4860, 4720)
    ];

    public ObservableCollection<InboundRecordItem> InboundRecords { get; } =
    [
        new(
            "IN-20261129-001",
            "MAT-001",
            "铝合金型材",
            "PO-20261120-01",
            2400,
            "kg",
            "宁波金属材料有限公司",
            "20261129-A01",
            new DateTime(2026, 11, 29, 8, 30, 0),
            "合格",
            "A-01-02",
            "李明"),

        new(
            "IN-20261129-002",
            "MAT-002",
            "控制芯片",
            "PO-20261122-03",
            1200,
            "pcs",
            "深圳电子科技有限公司",
            "LOT-STM-1128",
            new DateTime(2026, 11, 29, 9, 15, 0),
            "待检",
            "B-03-05",
            "王强"),

        new(
            "IN-20261128-004",
            "MAT-005",
            "PCB 主板",
            "PO-20261118-02",
            500,
            "pcs",
            "东莞精密电路有限公司",
            "PCB-20261128",
            new DateTime(2026, 11, 28, 14, 20, 0),
            "不合格",
            "隔离区-QC",
            "赵敏")
    ];

    public ObservableCollection<MaterialIssueItem> IssueRecords { get; } =
    [
        new(
            "ISS-20261129-001",
            "WO-10231",
            "一号生产线",
            "MAT-001",
            "铝合金型材",
            800,
            "kg",
            "A批次-291101",
            "20261129-A01",
            new DateTime(2026, 11, 29, 8, 15, 0),
            "陈浩",
            "已发料"),

        new(
            "ISS-20261129-002",
            "WO-10232",
            "二号生产线",
            "MAT-002",
            "控制芯片",
            350,
            "pcs",
            "B批次-291102",
            "LOT-STM-1128",
            new DateTime(2026, 11, 29, 9, 40, 0),
            "周婷",
            "待检验"),

        new(
            "ISS-20261129-003",
            "WO-10234",
            "三号生产线",
            "MAT-003",
            "工业润滑油",
            80,
            "L",
            "D批次-291104",
            "OIL-20261120",
            new DateTime(2026, 11, 29, 10, 5, 0),
            "刘洋",
            "缺料"),

        new(
            "RET-20261129-001",
            "WO-10231",
            "一号生产线",
            "MAT-001",
            "铝合金型材",
            42,
            "kg",
            "A批次-291101",
            "20261129-A01",
            new DateTime(2026, 11, 29, 11, 20, 0),
            "陈浩",
            "生产退料")
    ];

    public ObservableCollection<TraceabilityItem> TraceabilityRecords { get; } =
    [
        new(
            "TRC-001",
            "MAT-001",
            "铝合金型材",
            "20261129-A01",
            "宁波金属材料有限公司",
            new DateTime(2026, 11, 29, 8, 30, 0),
            "A-01-02",
            "WO-10231",
            "A批次-291101",
            "一号生产线",
            "在制"),

        new(
            "TRC-002",
            "MAT-002",
            "控制芯片",
            "LOT-STM-1128",
            "深圳电子科技有限公司",
            new DateTime(2026, 11, 29, 9, 15, 0),
            "B-03-05",
            "WO-10232",
            "B批次-291102",
            "二号生产线",
            "待检"),

        new(
            "TRC-003",
            "MAT-005",
            "PCB 主板",
            "PCB-20261128",
            "东莞精密电路有限公司",
            new DateTime(2026, 11, 28, 14, 20, 0),
            "隔离区-QC",
            "WO-10230",
            "E批次-281101",
            "三号生产线",
            "已隔离")
    ];
}

public record MaterialStockItem(
    string MaterialId,
    string MaterialName,
    string Specification,
    string Unit,
    string Category,
    decimal StockQuantity,
    decimal AvailableStock,
    decimal ReservedStock,
    decimal PendingInspection,
    decimal BlockedStock,
    decimal MinimumStock,
    decimal UnitPrice,
    string StorageLocation,
    string Supplier,
    string StockStatus)
{
    public decimal InventoryValue => StockQuantity * UnitPrice;
}

public record MaterialConsumptionItem(
    string Day,
    double PlannedConsumption,
    double ActualConsumption)
{
    public double PlannedHeight => Math.Clamp(PlannedConsumption / 70, 0, 150);
    public double ActualHeight => Math.Clamp(ActualConsumption / 70, 0, 150);
}

public record InboundRecordItem(
    string InboundId,
    string MaterialId,
    string MaterialName,
    string PurchaseOrderNo,
    decimal Quantity,
    string Unit,
    string Supplier,
    string BatchNo,
    DateTime InboundTime,
    string InspectionResult,
    string StorageLocation,
    string Operator);

public record MaterialIssueItem(
    string IssueId,
    string WorkOrderNo,
    string ProductionLine,
    string MaterialId,
    string MaterialName,
    decimal Quantity,
    string Unit,
    string ProductBatchNo,
    string MaterialBatchNo,
    DateTime IssueTime,
    string Operator,
    string Status);

public record TraceabilityItem(
    string TraceId,
    string MaterialId,
    string MaterialName,
    string MaterialBatchNo,
    string Supplier,
    DateTime InboundTime,
    string StorageLocation,
    string WorkOrderNo,
    string ProductBatchNo,
    string ProductionLine,
    string CurrentStatus);