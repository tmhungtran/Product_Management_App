namespace ProductManagementApp.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        public decimal DiscountedPrice { get; set; }
        public int Stock { get; set; }
        public string DiscountBadge { get; set; } = string.Empty;
    }
}