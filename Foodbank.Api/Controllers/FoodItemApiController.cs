using Foodbank.Models.Models;
using Foodbank.MVC.Models;
using Foodbank.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Foodbank.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class FoodItemApiController : ControllerBase
{
    private readonly IFoodRepository _foodRepository;

    public FoodItemApiController (IFoodRepository foodRepository)
    {
        _foodRepository = foodRepository;
    }

    // GET: Listado
    [HttpGet]
    public async Task<IEnumerable<FoodItemViewModel>> Get()
    {
        var food = await _foodRepository.ReadAsync();
        return food.Select(c => new FoodItemViewModel
        {
            FoodItemId = c.FoodItemId,
            Name = c.Name,
            Category = c.Category,
            Brand = c.Brand,
            Description = c.Description,
            Price = c.Price,
            Unit = c.Unit,
            QuantityInStock = c.QuantityInStock,
            ExpirationDate = c.ExpirationDate,
            IsPerishable = c.IsPerishable,
            CaloriesPerServing = c.CaloriesPerServing,
            Ingredients = c.Ingredients,
            Barcode = c.Barcode,
            Supplier = c.Supplier,
            DateAdded = c.DateAdded,
            IsActive = c.IsActive,
            RoleId = c.RoleId
        });
    }

    // GET
    [HttpGet("{id}")]
    public async Task<ActionResult<FoodItemViewModel>> GetById(int id)
    {
        var food = await _foodRepository.FindAsync(id);

        if (food == null) return NotFound();

        return new FoodItemViewModel
        {
            FoodItemId = food.FoodItemId,
            Name = food.Name,
            Category = food.Category,
            Brand = food.Brand,
            Description = food.Description,
            Price = food.Price,
            Unit = food.Unit,
            QuantityInStock = food.QuantityInStock,
            ExpirationDate = food.ExpirationDate,
            IsPerishable = food.IsPerishable,
            CaloriesPerServing = food.CaloriesPerServing,
            Ingredients = food.Ingredients,
            Barcode = food.Barcode,
            Supplier = food.Supplier,
            DateAdded = food.DateAdded,
            IsActive = food.IsActive,
            RoleId = food.RoleId
        };
    }

    // POST
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] FoodItemViewModel model)
    {
        if (model == null) return BadRequest("Modelo vacío");

        var foodItem = new FoodItem
        {
            Name = model.Name,
            Category = model.Category,
            Brand = model.Brand,
            Description = model.Description,
            Price = model.Price,
            Unit = model.Unit,
            QuantityInStock = model.QuantityInStock,
            ExpirationDate = model.ExpirationDate,
            IsPerishable = model.IsPerishable,
            CaloriesPerServing = model.CaloriesPerServing,
            Ingredients = model.Ingredients,
            Barcode = model.Barcode,
            Supplier = model.Supplier,
            DateAdded = DateTime.Now, 
            IsActive = true,
            RoleId = model.RoleId
        };
        var result = await _foodRepository.CreateAsync(foodItem);
        if (!result) return BadRequest("Failed to create food item.");
        return CreatedAtAction(nameof(GetById), new { id = foodItem.FoodItemId }, foodItem);
    }

    // PUT
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, [FromBody] FoodItemViewModel model)
    {
        var entity = await _foodRepository.FindAsync(id);

        if (model == null || id != model.FoodItemId) return BadRequest("Invalid data");

        if (entity == null) return NotFound();
        entity.Name = model.Name;
        entity.Category = model.Category;
        entity.Brand = model.Brand;
        entity.Description = model.Description;
        entity.Price = model.Price;
        entity.Unit = model.Unit;
        entity.QuantityInStock = model.QuantityInStock;
        entity.ExpirationDate = model.ExpirationDate;
        entity.IsPerishable = model.IsPerishable;
        entity.CaloriesPerServing = model.CaloriesPerServing;
        entity.Ingredients = model.Ingredients;
        entity.Barcode = model.Barcode;
        entity.Supplier = model.Supplier;
        entity.IsActive = model.IsActive;
        entity.RoleId = model.RoleId;

        var result = await _foodRepository.UpdateAsync(entity);

        if (!result) return BadRequest("Failed to update food item.");

        return Ok(model);
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _foodRepository.FindAsync(id);
        if (entity == null) return NotFound();

        var result = await _foodRepository.DeleteAsync(entity);
        if (!result) return BadRequest("Failed to delete food item.");

        return Ok();
    }
}
