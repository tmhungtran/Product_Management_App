using ProductManagementApp.Models.Enums;

namespace ProductManagementApp.Interfaces
{
    public interface IDiscountStrategy
    {
        // Thuộc tính này giúp Service tìm đúng chiến lược tương ứng với Product
        DiscountType TargetType { get; }
        decimal ApplyDiscount(decimal originalPrice);
    }
}