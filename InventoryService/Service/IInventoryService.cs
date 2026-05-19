using InventoryService.Model;

namespace InventoryService.Service
{
    public interface IInventoryService
    {
        Task<InventoryItem> CreateAsync(CreateInventoryItemDto dto);
        Task<List<InventoryItem>> GetAllAsync();
        Task<InventoryItem?> GetByIdAsync(Guid id);
        Task<InventoryItem?> UpdateAsync(Guid id, UpdateInventoryItemDto dto);
        Task<bool> SoftDeleteAsync(Guid id);
    }
}
