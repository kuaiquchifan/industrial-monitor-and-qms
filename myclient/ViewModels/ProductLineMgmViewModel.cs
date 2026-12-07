using System.Collections.ObjectModel;
using ReactiveUI;

namespace myclient.ViewModels;

public class ProductLineMgmViewModel : ReactiveObject
{
    public int TodayPlan => 12800;
    public int TodayOutput => 10680;
    public double CompletionRate => 83.4;
    public int ActiveWorkOrders => 24;
    public int DelayedOrders => 3;
    public double QualifiedRate => 98.6;

    public ObservableCollection<ProductionPlanItem> ProductionPlans { get; } =
    [
        new("PLAN-20261128-01", "A 系列主板", 3200, 2860, "生产中"),
        new("PLAN-20261128-02", "B 系列控制器", 2400, 2400, "已完成"),
        new("PLAN-20261128-03", "C 系列检测仪", 1800, 1120, "生产中")
    ];

    public ObservableCollection<WorkOrderItem> WorkOrders { get; } =
    [
        new("WO-10231", "一号生产线", "A 系列主板", "张伟", "生产中"),
        new("WO-10232", "二号生产线", "B 系列控制器", "李梅", "已完成"),
        new("WO-10233", "三号生产线", "C 系列检测仪", "王强", "延期")
    ];

    // 图表数据：已完成百分比
    public ObservableCollection<ChartPoint> WeeklyOutput { get; } =
    [
        new("周一", 72),
        new("周二", 81),
        new("周三", 76),
        new("周四", 88),
        new("周五", 92),
        new("周六", 85),
        new("周日", 83)
    ];
}

public record ProductionPlanItem(
    string PlanNo,
    string ProductName,
    int PlannedQuantity,
    int ActualQuantity,
    string Status);

public record WorkOrderItem(
    string WorkOrderNo,
    string ProductionLine,
    string ProductName,
    string ResponsiblePerson,
    string Status);

public record ChartPoint(string Label, double Value)
{
    public double ChartHeight => Value * 1.5;
}