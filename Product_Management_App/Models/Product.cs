using ProductManagementApp.Models.Enums;

namespace ProductManagementApp.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal OriginalPrice { get; set; }
        public int Stock { get; set; }

        // Entity chỉ lưu loại Discount, không chứa logic tính toán
        public DiscountType ActiveDiscount { get; set; }
    }
}