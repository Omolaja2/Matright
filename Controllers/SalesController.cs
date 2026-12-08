using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharMarket.Data;
using PharMarket.Exceptions;
using PharMarket.Helpers;
using PharMarket.Services;
using PharMarket.ViewModels.POS;

namespace PharMarket.Controllers;

[Authorize]
public class SalesController : BaseController
{
    private readonly ISalesService _salesService;
    private readonly AppDbContext _context;

    public SalesController(ISalesService salesService, AppDbContext context)
    {
        _salesService = salesService;
        _context = context;
    }

    public async Task<IActionResult> POS(int? id)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var model = new POSViewModel();
        if (id.HasValue)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Include(p => p.Stock)
                .FirstOrDefaultAsync(p => p.Id == id.Value && p.StoreId == storeId.Value && p.IsActive && !p.IsDeleted);

            if (product != null && product.SalesPrice > 0 && product.Stock != null &&
                product.Stock.StoreQuantity + product.Stock.ShelfQuantity > 0)
            {
                model.CartItems.Add(new POSItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Barcode = product.Barcode,
                    Quantity = 1,
                    UnitPrice = product.SalesPrice,
                    CostPrice = product.CostPrice,
                    AvailableStock = product.Stock.StoreQuantity + product.Stock.ShelfQuantity
                });
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ProcessSaleViewModel model)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        if (!ModelState.IsValid)
        {
            SetErrorMessage("Sale details are incomplete. Please check the cart and payment details.");
            return RedirectToAction(nameof(POS));
        }

        if (!model.Items.Any() || model.Items.Any(i => i.UnitPrice <= 0 || i.Quantity <= 0) ||
            model.Items.Sum(i => i.UnitPrice * i.Quantity) <= 0)
        {
            SetErrorMessage("Cart summary price is empty. Please add a product before processing.");
            return RedirectToAction(nameof(POS));
        }

        var userId = User.GetUserId();
        var sale = await _salesService.ProcessSaleAsync(model, storeId.Value, userId);
        SetSuccessMessage($"Sale completed. Invoice: {sale.InvoiceNumber}");
        return RedirectToAction(nameof(Details), new { id = sale.Id });
    }

    public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, Models.Enums.PaymentMethod? paymentMethod, int? userId)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var (model, _) = await _salesService.GetSalesReportAsync(storeId.Value, startDate, endDate, paymentMethod, userId: userId);
        
        var staff = await _context.Users
            .Where(u => u.StoreId == storeId.Value && u.IsActive)
            .Select(u => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = u.Id.ToString(), Text = u.FullName })
            .ToListAsync();
        ViewBag.Staff = staff;
        
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var model = await _salesService.GetSaleDetailsAsync(id, storeId.Value);
        if (model == null) throw new NotFoundException("Sale", id);
        return View(model);
    }

    public async Task<IActionResult> DailySummary(DateTime? date)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var targetDate = date ?? DateTime.UtcNow.Date;
        var sales = await _salesService.GetDailySalesSummaryAsync(targetDate, storeId.Value);
        ViewBag.Date = targetDate;
        return View(sales);
    }
}
