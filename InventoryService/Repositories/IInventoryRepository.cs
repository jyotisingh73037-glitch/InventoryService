using InventoryService.Model;

namespace InventoryService.Repositories
{
    public interface IInventoryRepository
    {
        Task<InventoryItem> CreateAsync(InventoryItem item);
        Task<InventoryItem?> GetByIdAsync(Guid id);
        Task<List<InventoryItem>> GetAllAsync();
        Task<InventoryItem?> UpdateAsync(InventoryItem item);
        Task<bool> SoftDeleteAsync(Guid id);
    }
}
