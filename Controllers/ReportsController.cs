using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReportApi.Models;
using System;

namespace ReportApi.Controllers;

[Route("api/[controller]")] // 访问地址会是 /api/reports
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/reports
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SalesRecord>>> GetSales()
    {
        // 直接查库返回所有数据
        return await _context.SalesRecords.ToListAsync();
    }

    // POST: api/reports (方便你用 Postman 或 Swagger 加测试数据)
    [HttpPost]
    public async Task<ActionResult<SalesRecord>> PostSale(SalesRecord sale)
    {
        _context.SalesRecords.Add(sale);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetSales), new { id = sale.Id }, sale);
    }
}