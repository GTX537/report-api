namespace ReportApi.Models;

// 对应前端的 ReportSummary
public class ReportSummary
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public string Region { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public ReportMetrics Metrics { get; set; } = new();
}

public class ReportMetrics
{
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
    public decimal Growth { get; set; }
}

// 对应前端的 ReportDetail (点击仪表盘某一行进入的详情)
public class ReportDetail : ReportSummary
{
    public List<BreakdownItem> Breakdown { get; set; } = new();
    public List<TrendItem> Trend { get; set; } = new();
    public List<ReportRow> Rows { get; set; } = new();
}

public class BreakdownItem
{
    public string Category { get; set; } = string.Empty;
    public decimal Value { get; set; }
}

public class TrendItem
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
}

public class ReportRow
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Product { get; set; } = string.Empty;
    public string Channel { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public decimal Cost { get; set; }
    public decimal Profit { get; set; }
    public decimal Conversion { get; set; }
}