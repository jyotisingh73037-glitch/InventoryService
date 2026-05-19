using System.ComponentModel.DataAnnotations;

namespace InventoryService.Model
{
    public class CreateInventoryItemDto
    {
        [Required]
        public string ItemName { get; set; }

        public string Category { get; set; }

        [Required]
        public int Quantity { get; set; }
    }
}
