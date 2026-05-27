using Microsoft.AspNetCore.Mvc;
using ProductManagementApp.Interfaces;

namespace ProductManagementApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        // Constructor Injection
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var model = _productService.GetAllProducts();
            return View(model);
        }
    }
}