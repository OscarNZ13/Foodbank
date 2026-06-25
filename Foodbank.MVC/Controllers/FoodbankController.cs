using Foodbank.MVC.Models;
using Foodbank.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Foodbank.MVC.Controllers;

public class FoodbankController : Controller
{
    private readonly IFoodItemService _service;
    
    public FoodbankController(IFoodItemService service) => _service = service;

    //GET: Listado
    public IActionResult Index()
    {
        var foodItems = _service.GetFoodItemsAsync();
        return View(foodItems);
    }

    //Editar
    public async Task<IActionResult> Edit(int id)
    {
        var foodItem = await _service.GetFoodItemByIdAsync(id);
        if (foodItem == null) return NotFound();
        return View(foodItem);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(FoodItemViewModel model)
    {
        if (ModelState.IsValid)
        {
            await _service.UpdateFoodItemAsync(model);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    //Eliminar
    public async Task<IActionResult> Delete(int id)
    {
        var foodItem = await _service.GetFoodItemByIdAsync(id);
        if (foodItem == null) return NotFound();
        return View(foodItem);
    }

    [HttpPost, ActionName("DeleteConfirmed")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _service.DeleteFoodItemAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
