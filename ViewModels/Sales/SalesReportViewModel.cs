using PharMarket.Models.Enums;

namespace PharMarket.ViewModels.Sales;

public class SalesReportViewModel
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public PaymentMethod? PaymentMethodFilter { get; set; }
    public int? UserIdFilter { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }
    public List<SalesReportItem> Sales { get; set; } = new();
    public decimal TotalSales { get; set; }
    public int TotalTransactions { get; set; }
    public decimal AverageTransactionValue => TotalTransactions > 0 ? TotalSales / TotalTransactions : 0;
}

public class SalesReportItem
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string? CashierName { get; set; }
    public int? UserId { get; set; }
    public string StaffName { get; set; } = "Unknown";
    public string ProductNames { get; set; } = string.Empty;
    public int ItemCount { get; set; }
}
