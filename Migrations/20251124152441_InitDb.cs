using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ReportApi.Migrations
{
    /// <inheritdoc />
    public partial class InitDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CostCenterRecords",
                columns: table => new
                {
                    Key = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Item = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Factory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostCenter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Requester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UniformPerson = table.Column<int>(type: "int", nullable: false),
                    UniformPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SlipperPerson = table.Column<int>(type: "int", nullable: false),
                    SlipperPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShoePerson = table.Column<int>(type: "int", nullable: false),
                    ShoePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CostCenterRecords", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "DetailReports",
                columns: table => new
                {
                    Key = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Document = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HrDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmpType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Factory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Plant = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostCenter = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Department = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Requester = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReqExt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequestDate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastUpdate = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UniformType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UniformSize = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Shoe = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slipper = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailReports", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "FactorySummaries",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Factory = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SlipperRequest = table.Column<int>(type: "int", nullable: false),
                    ShoeRequest = table.Column<int>(type: "int", nullable: false),
                    UniformRequest = table.Column<int>(type: "int", nullable: false),
                    TotalRequest = table.Column<int>(type: "int", nullable: false),
                    SlipperExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ShoeExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UniformExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalExpense = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FactorySummaries", x => x.Key);
                });

            migrationBuilder.CreateTable(
                name: "ReportSummary",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Owner = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Region = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Metrics_Revenue = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Metrics_Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Metrics_Profit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Metrics_Growth = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReportSummary", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SalesRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaleDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SalesRecords", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SummaryReports",
                columns: table => new
                {
                    Key = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OperatorD = table.Column<int>(type: "int", nullable: false),
                    OperatorN = table.Column<int>(type: "int", nullable: false),
                    OperatorS = table.Column<int>(type: "int", nullable: false),
                    OperatorNP = table.Column<int>(type: "int", nullable: false),
                    OperatorTotal = table.Column<int>(type: "int", nullable: false),
                    LeaderD = table.Column<int>(type: "int", nullable: false),
                    LeaderN = table.Column<int>(type: "int", nullable: false),
                    LeaderS = table.Column<int>(type: "int", nullable: false),
                    LeaderNP = table.Column<int>(type: "int", nullable: false),
                    LeaderTotal = table.Column<int>(type: "int", nullable: false),
                    QcD = table.Column<int>(type: "int", nullable: false),
                    QcN = table.Column<int>(type: "int", nullable: false),
                    QcS = table.Column<int>(type: "int", nullable: false),
                    QcNP = table.Column<int>(type: "int", nullable: false),
                    QcTotal = table.Column<int>(type: "int", nullable: false),
                    WarehouseD = table.Column<int>(type: "int", nullable: false),
                    WarehouseN = table.Column<int>(type: "int", nullable: false),
                    WarehouseS = table.Column<int>(type: "int", nullable: false),
                    WarehouseNP = table.Column<int>(type: "int", nullable: false),
                    WarehouseTotal = table.Column<int>(type: "int", nullable: false),
                    StaffD = table.Column<int>(type: "int", nullable: false),
                    StaffN = table.Column<int>(type: "int", nullable: false),
                    StaffS = table.Column<int>(type: "int", nullable: false),
                    StaffNP = table.Column<int>(type: "int", nullable: false),
                    StaffTotal = table.Column<int>(type: "int", nullable: false),
                    SumTotal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SummaryReports", x => x.Key);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CostCenterRecords");

            migrationBuilder.DropTable(
                name: "DetailReports");

            migrationBuilder.DropTable(
                name: "FactorySummaries");

            migrationBuilder.DropTable(
                name: "ReportSummary");

            migrationBuilder.DropTable(
                name: "SalesRecords");

            migrationBuilder.DropTable(
                name: "SummaryReports");
        }
    }
}
