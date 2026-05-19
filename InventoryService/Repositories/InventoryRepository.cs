using InventoryService.Data;
using InventoryService.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly ApplicationDbContext _context;

        public InventoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryItem> CreateAsync(InventoryItem item)
        {
            await _context.InventoryItems.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<List<InventoryItem>> GetAllAsync()
        {
            return await _context.InventoryItems
                .Where(x => x.IsActive)
                .ToListAsync();
        }
        public async Task<InventoryItem?> GetByIdAsync(Guid id)
        {
            return await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ItemId == id && x.IsActive);
        }

        public async Task<InventoryItem?> UpdateAsync(InventoryItem item)
        {
            var existingItem = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ItemId == item.ItemId && x.IsActive);

            if (existingItem == null)
                return null;

            existingItem.ItemName = item.ItemName;
            existingItem.Category = item.Category;
            existingItem.Quantity = item.Quantity;
            existingItem.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return existingItem;
        }
        public async Task<bool> SoftDeleteAsync(Guid id)
        {
            var item = await _context.InventoryItems
                .FirstOrDefaultAsync(x => x.ItemId == id && x.IsActive);

            if (item == null)
                return false;

            item.IsActive = false;
            item.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
