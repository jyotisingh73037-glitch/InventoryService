using InventoryService.Model;
using InventoryService.Repositories;

namespace InventoryService.Service
{
    public class InventoryServiceImpl : IInventoryService
    {
        private readonly IInventoryRepository _repository;

        public InventoryServiceImpl(IInventoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<InventoryItem> CreateAsync(CreateInventoryItemDto dto)
        {
            var item = new InventoryItem
            {
                ItemId = Guid.NewGuid(),
                ItemName = dto.ItemName,
                Category = dto.Category,
                Quantity = dto.Quantity,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await _repository.CreateAsync(item);
        }

        public async Task<List<InventoryItem>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<InventoryItem?> GetByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<InventoryItem?> UpdateAsync(Guid id, UpdateInventoryItemDto dto)
        {
            var item = new InventoryItem
            {
                ItemId = id,
                ItemName = dto.ItemName,
                Category = dto.Category,
                Quantity = dto.Quantity
            };

            return await _repository.UpdateAsync(item);
        }

        public async Task<bool> SoftDeleteAsync(Guid id)
        {
            return await _repository.SoftDeleteAsync(id);
        }

    }
}
