using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportApi.Models;

namespace ReportApi.Controllers;

[ApiController]
[Route("api/operational")]
public class OperationalReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public OperationalReportsController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Detail Report
    // GET: api/operational/detail
    [HttpGet("detail")]
    public async Task<ActionResult<IEnumerable<DetailReportRecord>>> GetDetailReport(
        [FromQuery] string? plant,
        [FromQuery] string? costCenter)
    {
        var query = _context.DetailReports.AsQueryable();

        if (!string.IsNullOrEmpty(plant) && plant != "All")
            query = query.Where(x => x.Plant == plant);

        if (!string.IsNullOrEmpty(costCenter) && costCenter != "All")
            query = query.Where(x => x.CostCenter == costCenter);

        return await query.ToListAsync();
    }

    // 2. Summary Report
    // GET: api/operational/summary
    [HttpGet("summary")]
    public async Task<ActionResult<IEnumerable<SummaryReportRecord>>> GetSummaryReport()
    {
        return await _context.SummaryReports.ToListAsync();
    }

    // 3. Cost Center Allocate
    // GET: api/operational/costcenter
    [HttpGet("costcenter")]
    public async Task<ActionResult<IEnumerable<CostCenterRecord>>> GetCostCenterReport(
        [FromQuery] string? plant)
    {
        var query = _context.CostCenterRecords.AsQueryable();
        if (!string.IsNullOrEmpty(plant) && plant != "All")
            query = query.Where(x => x.Plant == plant);

        return await query.ToListAsync();
    }

    // 4. Factory Summary
    // GET: api/operational/factory
    [HttpGet("factory")]
    public async Task<ActionResult<IEnumerable<FactorySummaryRecord>>> GetFactorySummary()
    {
        return await _context.FactorySummaries.ToListAsync();
    }

    // 初始化测试数据接口 (方便你一键填入数据)
    [HttpPost("seed")]
    public async Task<IActionResult> SeedData()
    {
        if (!_context.DetailReports.Any())
        {
            // 这里你可以复制 src/data/reportSamples.ts 里的 JSON 数据
            // 为了演示，我只加一条
            _context.DetailReports.Add(new DetailReportRecord
            {
                Document = "251000314",
                Name = "CHADANUD CHAIWANGYEN",
                Factory = "QUALITY IMAGING",
                Plant = "CPTH1",
                UniformType = "Q/C",
                Qty = 2
            });

            _context.SummaryReports.Add(new SummaryReportRecord
            {
                Key = "small",
                Size = "Small",
                OperatorD = 3,
                OperatorN = 15,
                OperatorS = 18,
                OperatorTotal = 36,
                SumTotal = 51
            });

            await _context.SaveChangesAsync();
        }
        return Ok("Data Seeded");
    }
}