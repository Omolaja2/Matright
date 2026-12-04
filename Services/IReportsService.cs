using PharMarket.ViewModels.Dashboard;
using PharMarket.ViewModels.Reports;

namespace PharMarket.Services;

public interface IReportsService
{
    Task<DashboardViewModel> GetDashboardDataAsync(int storeId, DateTime? salesDate = null);
    Task<ProfitLossViewModel> GetProfitLossReportAsync(int storeId, DateTime? startDate, DateTime? endDate);
    Task<List<RecentSale>> GetRecentSalesAsync(int storeId, DateTime? date = null, int count = 10);
}

public class RecentSale
{
    public int Id { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime SaleDate { get; set; }
    public int ItemCount { get; set; }
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public Models.Enums.PaymentMethod PaymentMethod { get; set; }
    public int? UserId { get; set; }
    public string StaffName { get; set; } = "Unknown";
    public string ProductNames { get; set; } = string.Empty;
}
