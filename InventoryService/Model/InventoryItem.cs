using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace InventoryService.Model
{
    [Table("inventory_items")]
    public class InventoryItem
    {
        [Key]
        [Column("item_id")]
        public Guid ItemId { get; set; }

        [Required]
        [Column("item_name")]
        [MaxLength(150)]
        public string ItemName { get; set; }

        [Column("category")]
        [MaxLength(100)]
        public string Category { get; set; }

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
    

