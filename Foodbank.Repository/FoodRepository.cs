using Foodbank.DataAccess.SQLMSS;
using Foodbank.Models.Models;

namespace Foodbank.Repository;

public interface IFoodRepository
{
    Task<bool> UpsertAsync(FoodItem entity, bool isUpdating);
    Task<bool> CreateAsync(FoodItem entity);
    Task<bool> DeleteAsync(FoodItem entity);
    Task<IEnumerable<FoodItem>> ReadAsync();
    Task<FoodItem> FindAsync(int id);
    Task<bool> UpdateAsync(FoodItem entity);
    Task<bool> UpdateManyAsync(IEnumerable<FoodItem> entities);
    Task<bool> ExistsAsync(FoodItem entity);
}

public class FoodRepository(FoodbankContext context)
    : RepositoryBase<FoodItem>(context), IFoodRepository
{
}