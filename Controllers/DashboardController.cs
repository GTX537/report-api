using Microsoft.AspNetCore.Mvc;
using ReportApi.Models;

namespace ReportApi.Controllers;

[ApiController]
// 👇 关键点：手动指定路由，让前端依然可以通过 /api/reports 访问
[Route("api/reports")]
public class DashboardController : ControllerBase
{
    // 模拟数据：对应前端 src/api/report.ts 中的 buildMockSummaries
    [HttpGet]
    public IActionResult GetSummaries([FromQuery] string region = "all", [FromQuery] string owner = "all")
    {
        var summaries = new List<ReportSummary>
        {
            new ReportSummary
            {
                Id = "north-0",
                Name = "NORTH Alice 报表",
                Owner = "Alice",
                Region = "north",
                UpdatedAt = DateTime.Now,
                Metrics = new ReportMetrics { Revenue = 320, Cost = 176, Profit = 144, Growth = 5 }
            },
            new ReportSummary
            {
                Id = "south-1",
                Name = "SOUTH Bob 报表",
                Owner = "Bob",
                Region = "south",
                UpdatedAt = DateTime.Now,
                Metrics = new ReportMetrics { Revenue = 400, Cost = 220, Profit = 180, Growth = 7 }
            },
            new ReportSummary
            {
                Id = "east-2",
                Name = "EAST Carol 报表",
                Owner = "Carol",
                Region = "east",
                UpdatedAt = DateTime.Now.AddDays(-1),
                Metrics = new ReportMetrics { Revenue = 500, Cost = 300, Profit = 200, Growth = 12 }
            }
        };

        // 简单的内存筛选
        if (region != "all")
            summaries = summaries.Where(x => x.Region.Equals(region, StringComparison.OrdinalIgnoreCase)).ToList();

        if (owner != "all")
            summaries = summaries.Where(x => x.Owner.Equals(owner, StringComparison.OrdinalIgnoreCase)).ToList();

        return Ok(summaries);
    }

    // 模拟详情：对应前端 src/api/report.ts 中的 buildMockDetail
    [HttpGet("{id}")]
    public IActionResult GetDetail(string id)
    {
        var detail = new ReportDetail
        {
            Id = id,
            Name = "自定义报表详情",
            Owner = "Alice",
            Region = "north",
            UpdatedAt = DateTime.Now,
            Metrics = new ReportMetrics { Revenue = 400, Cost = 210, Profit = 190, Growth = 8.5m },
            Breakdown = new List<BreakdownItem>
            {
                new() { Category = "线上", Value = 120 },
                new() { Category = "线下", Value = 280 }
            },
            Trend = new List<TrendItem>
            {
                new() { Label = "1月", Revenue = 50, Cost = 30 },
                new() { Label = "2月", Revenue = 80, Cost = 40 },
                new() { Label = "3月", Revenue = 100, Cost = 60 }
            },
            Rows = new List<ReportRow>
            {
                new() { Product = "产品A", Channel = "线上", Revenue = 100, Cost = 60, Profit = 40, Conversion = 3.5m },
                new() { Product = "产品B", Channel = "线下", Revenue = 200, Cost = 120, Profit = 80, Conversion = 4.2m }
            }
        };
        return Ok(detail);
    }
}