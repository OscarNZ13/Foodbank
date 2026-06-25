using Foodbank.Architecture.Providers;
using Foodbank.MVC.Models;
using Foodbank.Repository;

namespace Foodbank.MVC.Services;

public interface IFoodItemService
{
    Task<IEnumerable<FoodItemViewModel>> GetFoodItemsAsync();
    Task<FoodItemViewModel?> GetFoodItemByIdAsync(int id);
    Task CreateFoodItemAsync(FoodItemViewModel model);
    Task UpdateFoodItemAsync(FoodItemViewModel model);
    Task DeleteFoodItemAsync(int id);
}

public class FoodItemService : IFoodItemService
{
    private readonly IRestProvider _restProvider;
    public FoodItemService(IRestProvider restProvider) => _restProvider = restProvider;

    public async Task<IEnumerable<FoodItemViewModel>> GetFoodItemsAsync()
    {
        var content = await _restProvider.GetAsync("https://localhost:44312/CategoryApi", null);
        return JsonProvider.DeserializeSimple<IEnumerable<FoodItemViewModel>>(content) ?? Enumerable.Empty<FoodItemViewModel>();
    }

    public async Task<FoodItemViewModel?> GetFoodItemByIdAsync(int id)
    {
        var content = await _restProvider.GetAsync($"https://localhost:44312/CategoryApi/{id}", null);
        return JsonProvider.DeserializeSimple<FoodItemViewModel>(content);
    }

    public async Task CreateFoodItemAsync(FoodItemViewModel model)
    {
        var json = JsonProvider.Serialize(model);
        await _restProvider.PostAsync("https://localhost:44312/CategoryApi", json);
    }

    public async Task UpdateFoodItemAsync(FoodItemViewModel model)
    {
        var json = JsonProvider.Serialize(model);
        await _restProvider.PutAsync($"https://localhost:44312/CategoryApi/{model.FoodItemId}", model.FoodItemId.ToString(), json);
    }

    public async Task DeleteFoodItemAsync(int id)
    {
        await _restProvider.DeleteAsync($"https://localhost:44312/CategoryApi/{id}", id.ToString());
    }

}