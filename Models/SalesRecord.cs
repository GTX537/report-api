using System.ComponentModel.DataAnnotations.Schema; // <--- 记得加这行引用

namespace ReportApi.Models;

public class SalesRecord
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;

    // 👇 关键修改：告诉数据库，这是一个金额，总共18位，保留2位小数
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    public DateTime SaleDate { get; set; }
}