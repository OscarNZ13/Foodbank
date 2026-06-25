namespace Foodbank.MVC.Models;
public class FoodItemSearchViewModel
{
    public string? Name { get; set; }
    public string? Category { get; set; }
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public string? Unit { get; set; }
    public string? Barcode { get; set; }
    public string? Supplier { get; set; }
    public string? Ingredients { get; set; }

    public decimal? PriceMin { get; set; }
    public decimal? PriceMax { get; set; }
    public int? QuantityInStockMin { get; set; }
    public int? CaloriesPerServingMax { get; set; }
    public int? RoleId { get; set; }

    public bool? IsPerishable { get; set; }
    public bool? IsActive { get; set; }

    public DateOnly? ExpirationDateFrom { get; set; }
    public DateOnly? ExpirationDateTo { get; set; }
    public DateTime? DateAddedFrom { get; set; }
}
