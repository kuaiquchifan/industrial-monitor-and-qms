using System.IO;
using Microsoft.Win32;
using ReactiveUI;
using ReactiveUI.Primitives;
using System.Collections.ObjectModel;
using System.Text;

namespace myclient.ViewModels;

public class ReportCenterViewModel : ReactiveObject
{
    private string _exportStatus = "可导出当前统计报表";

    public int AvailableReports => 12;
    public int TodayReports => 4;
    public int MonthlyProduction => 246850;
    public double AveragePassRate => 98.16;
    public double AverageOee => 82.4;
    public decimal MonthlyEnergyConsumption => 14280m;

    public string ExportStatus
    {
        get => _exportStatus;
        private set => this.RaiseAndSetIfChanged(ref _exportStatus, value);
    }

    public ReactiveCommand<RxVoid, RxVoid> ExportProductionCommand { get; }
    public ReactiveCommand<RxVoid, RxVoid> ExportQualityCommand { get; }
    public ReactiveCommand<RxVoid, RxVoid> RefreshCommand { get; }

    public ObservableCollection<ReportProductionPoint> ProductionTrend { get; } =
    [
        new("11-23", 11200, 10420),
        new("11-24", 11800, 11080),
        new("11-25", 11600, 10740),
        new("11-26", 12400, 11860),
        new("11-27", 12600, 12120),
        new("11-28", 12800, 12240),
        new("11-29", 12800, 10680)
    ];

    public ObservableCollection<QualityControlPoint> QualityControlPoints { get; } =
    [
        new("1", 98.10),
        new("2", 98.34),
        new("3", 97.92),
        new("4", 98.26),
        new("5", 98.08),
        new("6", 98.51),
        new("7", 97.86),
        new("8", 98.22),
        new("9", 96.84),
        new("10", 98.16),
        new("11", 98.37),
        new("12", 98.12)
    ];

    public ObservableCollection<ReportCategoryItem> ReportCategories { get; } =
    [
        new("生产日报表", 246850, "生产数据"),
        new("质量统计报表", 12564, "质量数据"),
        new("设备运行报表", 48, "设备数据"),
        new("能源消耗报表", 14280, "能源数据"),
        new("物料消耗报表", 59420, "物料数据")
    ];

    public ObservableCollection<ReportDefinitionItem> ReportList { get; } =
    [
        new(
            "生产日报",
            "统计每日计划产量、实际产量及产能达成率",
            "日报",
            "生产管理",
            "2026-11-29 08:30"),

        new(
            "生产趋势分析",
            "按日、周、月展示产量趋势和订单完成情况",
            "周期报表",
            "生产数据分析",
            "2026-11-29 09:00"),

        new(
            "质量控制图",
            "展示产品合格率变化及质量控制上下限",
            "质量报表",
            "质量管理",
            "2026-11-29 09:10"),

        new(
            "设备运行效率",
            "统计设备利用率、OEE、停机时间和故障排名",
            "设备报表",
            "设备管理",
            "2026-11-29 09:20"),

        new(
            "物料消耗汇总",
            "统计物料入库、领料、退料和库存数据",
            "物料报表",
            "物料管理",
            "2026-11-29 09:30"),

        new(
            "能源消耗分析",
            "统计电力、水及燃气消耗和单位产品能耗",
            "能源报表",
            "生产数据分析",
            "2026-11-29 09:40")
    ];

    public ReportCenterViewModel()
    {
        ExportProductionCommand =
            ReactiveCommand.Create(ExportProductionReport);

        ExportQualityCommand =
            ReactiveCommand.Create(ExportQualityReport);

        RefreshCommand =
            ReactiveCommand.Create(RefreshReports);
    }

    private void ExportProductionReport()
    {
        var content = new StringBuilder();
        content.AppendLine("日期,计划产量,实际产量,产量达成率");

        foreach (var item in ProductionTrend)
        {
            content.AppendLine(
                $"{item.Date},{item.PlannedOutput},{item.ActualOutput}," +
                $"{item.AchievementRate:F2}%");
        }

        SaveCsv("生产趋势报表", content.ToString());
    }

    private void ExportQualityReport()
    {
        var content = new StringBuilder();
        content.AppendLine("序号,合格率,中心线,上控制限,下控制限,状态");

        foreach (var item in QualityControlPoints)
        {
            content.AppendLine(
                $"{item.Index},{item.PassRate:F2}%,{item.CenterLine:F2}%," +
                $"{item.UpperControlLimit:F2}%," +
                $"{item.LowerControlLimit:F2}%,{item.Status}");
        }

        SaveCsv("质量控制报表", content.ToString());
    }

    private void SaveCsv(string reportName, string content)
    {
        var dialog = new SaveFileDialog
        {
            Title = $"导出{reportName}",
            FileName = $"{reportName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
            Filter = "CSV 文件 (*.csv)|*.csv|所有文件 (*.*)|*.*",
            DefaultExt = ".csv",
            AddExtension = true
        };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        // UTF-8 BOM，避免 Excel 打开中文时产生乱码。
        File.WriteAllText(
            dialog.FileName,
            "\uFEFF" + content,
            new UTF8Encoding(true));

        ExportStatus =
            $"{reportName}已导出：{Path.GetFileName(dialog.FileName)}";
    }

    private void RefreshReports()
    {
        ExportStatus =
            $"报表已刷新，更新时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
    }
}

public record ReportProductionPoint(
    string Date,
    int PlannedOutput,
    int ActualOutput)
{
    public double PlannedHeight =>
        Math.Clamp(PlannedOutput / 90.0, 0, 150);

    public double ActualHeight =>
        Math.Clamp(ActualOutput / 90.0, 0, 150);

    public double AchievementRate =>
        PlannedOutput == 0
            ? 0
            : ActualOutput * 100.0 / PlannedOutput;
}

public record QualityControlPoint(string Index, double PassRate)
{
    public double CenterLine => 98.2;
    public double UpperControlLimit => 99.0;
    public double LowerControlLimit => 97.2;

    public double ChartHeight =>
        Math.Clamp((PassRate - 96) * 50, 0, 150);

    public string Status =>
        PassRate > UpperControlLimit || PassRate < LowerControlLimit
            ? "异常"
            : "正常";
}

public record ReportCategoryItem(
    string Category,
    double Value,
    string Description);

public record ReportDefinitionItem(
    string ReportName,
    string ReportDescription,
    string ReportType,
    string DataSource,
    string LastGeneratedTime);