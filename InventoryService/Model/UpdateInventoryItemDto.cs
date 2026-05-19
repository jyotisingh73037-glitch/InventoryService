namespace InventoryService.Model
{
    public class UpdateInventoryItemDto
    {
        public string ItemName { get; set; }

        public string Category { get; set; }

        public int Quantity { get; set; }
    }
}
