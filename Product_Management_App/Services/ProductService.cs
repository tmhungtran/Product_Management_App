using System.Collections.Generic;
using System.Linq;
using ProductManagementApp.Interfaces;
using ProductManagementApp.Models;
using ProductManagementApp.Models.Enums;

namespace ProductManagementApp.Services
{
    public class ProductService : IProductService
    {
        // Inject danh sách TẤT CẢ các strategy đã đăng ký
        private readonly IEnumerable<IDiscountStrategy> _discountStrategies;

        public ProductService(IEnumerable<IDiscountStrategy> discountStrategies)
        {
            _discountStrategies = discountStrategies;
        }

        public IEnumerable<ProductViewModel> GetAllProducts()
        {
            // Mock Data (Giả lập truy vấn từ Database)
            var dbProducts = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop Dell XPS 15", OriginalPrice = 30000000, Stock = 10, ActiveDiscount = DiscountType.None },
                new Product { Id = 2, Name = "Chuột Logitech G Pro", OriginalPrice = 2000000, Stock = 50, ActiveDiscount = DiscountType.Clearance },
                new Product { Id = 3, Name = "Bàn phím cơ Keychron", OriginalPrice = 3000000, Stock = 20, ActiveDiscount = DiscountType.Vip },
                new Product { Id = 4, Name = "Màn hình LG 4K", OriginalPrice = 10000000, Stock = 5, ActiveDiscount = DiscountType.FlashSale }
            };

            var viewModels = new List<ProductViewModel>();

            foreach (var product in dbProducts)
            {
                // Tìm Strategy phù hợp với DiscountType của sản phẩm. Fallback về Default nếu không tìm thấy.
                var strategy = _discountStrategies.FirstOrDefault(s => s.TargetType == product.ActiveDiscount)
                            ?? _discountStrategies.First(s => s.TargetType == DiscountType.None);

                viewModels.Add(new ProductViewModel
                {
                    Id = product.Id,
                    Name = product.Name,
                    OriginalPrice = product.OriginalPrice,
                    DiscountedPrice = strategy.ApplyDiscount(product.OriginalPrice),
                    Stock = product.Stock,
                    DiscountBadge = product.ActiveDiscount.ToString()
                });
            }

            return viewModels;
        }
    }
}