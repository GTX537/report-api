using Microsoft.EntityFrameworkCore;

namespace ReportApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // 仪表盘数据（如果需要持久化）
    // 注意：ReportDetail 包含复杂嵌套对象，通常建议用 NoSQL 或拆分表。
    // 简化起见，这里我们主要关注 4 个业务报表表的持久化

    public DbSet<DetailReportRecord> DetailReports { get; set; }
    public DbSet<SummaryReportRecord> SummaryReports { get; set; }
    public DbSet<CostCenterRecord> CostCenterRecords { get; set; }
    public DbSet<FactorySummaryRecord> FactorySummaries { get; set; }

    // 之前的表
    public DbSet<SalesRecord> SalesRecords { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 配置 ReportMetrics 为 Owned Entity (如果一定要存 DashboardSummary)
        modelBuilder.Entity<ReportSummary>().OwnsOne(x => x.Metrics);
        base.OnModelCreating(modelBuilder);
    }
}