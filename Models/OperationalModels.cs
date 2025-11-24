using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportApi.Models;

// 1. Detail Report
public class DetailReportRecord
{
    [Key]
    public int Key { get; set; }
    public string Document { get; set; } = string.Empty;
    public string HrDate { get; set; } = string.Empty; // 保持字符串以匹配前端显示格式，或改为DateTime
    public string EmpId { get; set; } = string.Empty;
    public string EmpType { get; set; } = string.Empty;
    public string Factory { get; set; } = string.Empty;
    public string Plant { get; set; } = string.Empty;
    public string CostCode { get; set; } = string.Empty;
    public string CostCenter { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Requester { get; set; } = string.Empty;
    public string ReqExt { get; set; } = string.Empty;
    public string RequestDate { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string LastUpdate { get; set; } = string.Empty;
    public string UniformType { get; set; } = string.Empty;
    public string UniformSize { get; set; } = string.Empty;
    public string Shoe { get; set; } = string.Empty;
    public string Slipper { get; set; } = string.Empty;
    public int Qty { get; set; }
}

// 2. Summary Report
public class SummaryReportRecord
{
    [Key]
    public string Key { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;

    // Operator
    public int OperatorD { get; set; }
    public int OperatorN { get; set; }
    public int OperatorS { get; set; }
    public int OperatorNP { get; set; }
    public int OperatorTotal { get; set; }

    // Leader
    public int LeaderD { get; set; }
    public int LeaderN { get; set; }
    public int LeaderS { get; set; }
    public int LeaderNP { get; set; }
    public int LeaderTotal { get; set; }

    // QC
    public int QcD { get; set; }
    public int QcN { get; set; }
    public int QcS { get; set; }
    public int QcNP { get; set; }
    public int QcTotal { get; set; }

    // Warehouse
    public int WarehouseD { get; set; }
    public int WarehouseN { get; set; }
    public int WarehouseS { get; set; }
    public int WarehouseNP { get; set; }
    public int WarehouseTotal { get; set; }

    // Staff
    public int StaffD { get; set; }
    public int StaffN { get; set; }
    public int StaffS { get; set; }
    public int StaffNP { get; set; }
    public int StaffTotal { get; set; }

    public int SumTotal { get; set; }
}

// 3. Cost Center Allocate
public class CostCenterRecord
{
    [Key]
    public int Key { get; set; }
    public string Item { get; set; } = string.Empty;
    public string Plant { get; set; } = string.Empty;
    public string Factory { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string CostCode { get; set; } = string.Empty;
    public string CostCenter { get; set; } = string.Empty;
    public string Requester { get; set; } = string.Empty;

    public int UniformPerson { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UniformPrice { get; set; }

    public int SlipperPerson { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal SlipperPrice { get; set; }

    public int ShoePerson { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal ShoePrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Total { get; set; }
}

// 4. Factory Summary
public class FactorySummaryRecord
{
    [Key]
    public string Key { get; set; } = string.Empty;
    public string Factory { get; set; } = string.Empty;

    public int SlipperRequest { get; set; }
    public int ShoeRequest { get; set; }
    public int UniformRequest { get; set; }
    public int TotalRequest { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal SlipperExpense { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal ShoeExpense { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal UniformExpense { get; set; }
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalExpense { get; set; }
}