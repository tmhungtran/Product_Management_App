using ProductManagementApp.Interfaces;
using ProductManagementApp.Models.Enums;

namespace ProductManagementApp.Services.Discounts
{
    public class DefaultDiscount : IDiscountStrategy
    {
        public DiscountType TargetType => DiscountType.None;
        public decimal ApplyDiscount(decimal originalPrice) => originalPrice;
    }

    public class ClearanceDiscount : IDiscountStrategy
    {
        public DiscountType TargetType => DiscountType.Clearance;
        public decimal ApplyDiscount(decimal originalPrice) => originalPrice * 0.8m; // Giảm 20%
    }

    public class VipDiscount : IDiscountStrategy
    {
        public DiscountType TargetType => DiscountType.Vip;
        public decimal ApplyDiscount(decimal originalPrice) => originalPrice * 0.7m; // Giảm 30%
    }

    public class FlashSaleDiscount : IDiscountStrategy
    {
        public DiscountType TargetType => DiscountType.FlashSale;
        public decimal ApplyDiscount(decimal originalPrice) => originalPrice * 0.5m; // Giảm 50%
    }
}