using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PharMarket.Data;
using PharMarket.Exceptions;
using PharMarket.Helpers;
using PharMarket.Services;
using PharMarket.ViewModels.Products;

namespace PharMarket.Controllers;

[Authorize]
public class ProductsController : BaseController
{
    private readonly IProductService _productService;
    private readonly AppDbContext _context;

    public ProductsController(IProductService productService, AppDbContext context)
    {
        _productService = productService;
        _context = context;
    }

    private async Task<SelectList> GetCategoriesSelectList(int storeId) =>
        new(await _context.Categories.Where(c => c.StoreId == storeId).ToListAsync(), "Id", "Name");

    public async Task<IActionResult> Index(string? search, int? categoryId, int? supplierId, int page = 1)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var model = await _productService.GetAllProductsAsync(storeId.Value, search, categoryId, supplierId, page);
        ViewBag.Categories = await GetCategoriesSelectList(storeId.Value);
        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var product = await _productService.GetProductByIdAsync(id, storeId.Value);
        if (product == null) throw new NotFoundException("Product", id);
        return View(product);
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var model = new ProductViewModel
        {
            Categories = await GetCategoriesSelectList(storeId.Value)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProductViewModel model)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoriesSelectList(storeId.Value);
            return View(model);
        }

        await _productService.CreateProductAsync(model, storeId.Value);
        SetSuccessMessage("Product created successfully.");
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        var product = await _productService.GetProductByIdAsync(id, storeId.Value);
        if (product == null) throw new NotFoundException("Product", id);

        var model = new ProductViewModel
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            CategoryId = product.CategoryId,
            CostPrice = product.CostPrice,
            SalesPrice = product.SalesPrice,
            MinimumStock = product.MinimumStock,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            Categories = await GetCategoriesSelectList(storeId.Value)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(ProductViewModel model)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        if (!ModelState.IsValid)
        {
            model.Categories = await GetCategoriesSelectList(storeId.Value);
            return View(model);
        }

        await _productService.UpdateProductAsync(model, storeId.Value);
        SetSuccessMessage("Product updated successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return RedirectToAction("Setup", "Store");

        await _productService.DeleteProductAsync(id, storeId.Value);
        SetSuccessMessage("Product deleted successfully.");
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string q)
    {
        var storeId = User.GetStoreId();
        if (!storeId.HasValue) return Json(Array.Empty<object>());

        // If query is empty, return top 20 active products with stock
        if (string.IsNullOrWhiteSpace(q))
        {
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Stock)
                .Where(p => p.IsActive && p.StoreId == storeId.Value)
                .OrderBy(p => p.Name)
                .Take(20)
                .Select(p => new 
                {
                    p.Id,
                    p.Name,
                    p.Barcode,
                    p.ImageUrl,
                    SalesPrice = p.SalesPrice,
                    p.CostPrice,
                    Category = p.Category.Name,
                    StoreQuantity = p.Stock == null ? 0 : p.Stock.StoreQuantity,
                    ShelfQuantity = p.Stock == null ? 0 : p.Stock.ShelfQuantity,
                    ExpirationDate = p.Stock == null ? (DateTime?)null : p.Stock.ExpirationDate,
                    MinimumStock = p.MinimumStock
                })
                .ToListAsync();
            return Json(products);
        }

        var searchProducts = await _productService.SearchProductsAsync(q, storeId.Value);
        return Json(searchProducts.Select(p => new { 
            p.Id, 
            p.Name, 
            p.Barcode, 
            p.ImageUrl, 
            SalesPrice = p.SalesPrice, 
            p.CostPrice, 
            Category = p.Category?.Name,
            StoreQuantity = p.Stock?.StoreQuantity ?? 0,
            ShelfQuantity = p.Stock?.ShelfQuantity ?? 0,
            ExpirationDate = p.Stock?.ExpirationDate,
            MinimumStock = p.MinimumStock
        }));
    }
}
