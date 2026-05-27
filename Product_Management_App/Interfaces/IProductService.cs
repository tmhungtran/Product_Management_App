using System.Collections.Generic;
using ProductManagementApp.Models;

namespace ProductManagementApp.Interfaces
{
    public interface IProductService
    {
        IEnumerable<ProductViewModel> GetAllProducts();
    }
}