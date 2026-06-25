using Foodbank.MVC.Models;
using Foodbank.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Foodbank.MVC.Controllers;

public class FoodbankController : Controller
{
    private readonly IFoodItemService _service;

    public FoodbankController(IFoodItemService service) => _service = service;

    // ── GET: Index – listado + búsqueda avanzada + paginación ────────────
    public async Task<IActionResult> Index(FoodItemSearchViewModel search, int page = 1, int pageSize = 10)
    {
        search ??= new FoodItemSearchViewModel();

        // Obtener todos los items del API
        var all = await _service.GetFoodItemsAsync();

        // ── Aplicar filtros (lógica de búsqueda avanzada) ────────────────
        var filtered = all.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search.Name))
            filtered = filtered.Where(f => f.Name.Contains(search.Name, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Category))
            filtered = filtered.Where(f => f.Category != null &&
                f.Category.Contains(search.Category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Brand))
            filtered = filtered.Where(f => f.Brand != null &&
                f.Brand.Contains(search.Brand, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Description))
            filtered = filtered.Where(f => f.Description != null &&
                f.Description.Contains(search.Description, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Unit))
            filtered = filtered.Where(f => f.Unit != null &&
                f.Unit.Contains(search.Unit, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Barcode))
            filtered = filtered.Where(f => f.Barcode != null &&
                f.Barcode.Contains(search.Barcode, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Supplier))
            filtered = filtered.Where(f => f.Supplier != null &&
                f.Supplier.Contains(search.Supplier, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search.Ingredients))
            filtered = filtered.Where(f => f.Ingredients != null &&
                f.Ingredients.Contains(search.Ingredients, StringComparison.OrdinalIgnoreCase));

        if (search.PriceMin.HasValue)
            filtered = filtered.Where(f => f.Price >= search.PriceMin.Value);

        if (search.PriceMax.HasValue)
            filtered = filtered.Where(f => f.Price <= search.PriceMax.Value);

        if (search.QuantityInStockMin.HasValue)
            filtered = filtered.Where(f => f.QuantityInStock >= search.QuantityInStockMin.Value);

        if (search.CaloriesPerServingMax.HasValue)
            filtered = filtered.Where(f => f.CaloriesPerServing.HasValue &&
                f.CaloriesPerServing.Value <= search.CaloriesPerServingMax.Value);

        if (search.IsPerishable.HasValue)
            filtered = filtered.Where(f => f.IsPerishable == search.IsPerishable.Value);

        if (search.IsActive.HasValue)
            filtered = filtered.Where(f => f.IsActive == search.IsActive.Value);

        if (search.ExpirationDateFrom.HasValue)
            filtered = filtered.Where(f => f.ExpirationDate.HasValue &&
                f.ExpirationDate.Value >= search.ExpirationDateFrom.Value);

        if (search.ExpirationDateTo.HasValue)
            filtered = filtered.Where(f => f.ExpirationDate.HasValue &&
                f.ExpirationDate.Value <= search.ExpirationDateTo.Value);

        if (search.DateAddedFrom.HasValue)
            filtered = filtered.Where(f => f.DateAdded.HasValue &&
                f.DateAdded.Value.Date >= search.DateAddedFrom.Value.Date);

        if (search.RoleId.HasValue)
            filtered = filtered.Where(f => f.RoleId == search.RoleId.Value);

        // ── Paginación ───────────────────────────────────────────────────
        var list = filtered.ToList();
        int total = list.Count;
        int totalPages = (int)Math.Ceiling(total / (double)pageSize);
        page = Math.Max(1, Math.Min(page, Math.Max(1, totalPages)));

        var paged = list
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        ViewBag.Search = search;
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.Total = total;
        ViewBag.TotalPages = totalPages;

        return View(paged);
    }

    // ── POST: Crear ──────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FoodItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Datos inválidos. Verifique el formulario.";
            return RedirectToAction(nameof(Index));
        }

        await _service.CreateFoodItemAsync(model);
        TempData["Success"] = $"Item '{model.Name}' creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    // ── GET: Editar (partial para modal) ─────────────────────────────────
    [HttpGet]
    public async Task<IActionResult> GetEditForm(int id)
    {
        var item = await _service.GetFoodItemByIdAsync(id);
        if (item == null) return NotFound();
        return PartialView("_EditForm", item);
    }

    // ── POST: Editar ─────────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(FoodItemViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Datos inválidos. Verifique el formulario.";
            return RedirectToAction(nameof(Index));
        }

        await _service.UpdateFoodItemAsync(model);
        TempData["Success"] = $"Item '{model.Name}' actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    // ── POST: Eliminar ───────────────────────────────────────────────────
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteFoodItemAsync(id);
        TempData["Success"] = "Item eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}
