using Microsoft.AspNetCore.Mvc;
using SV22T1020704.Shop.Services;

namespace SV22T1020704.Shop.Areas.Customer.Controllers
{
    /// <summary>
    /// Danh sách sản phẩm và chi tiết sản phẩm
    /// </summary>
    [Area("Customer")]
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Index(int page = 1, int pageSize = 12, string? search = null, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var result = await _productService.GetProductsAsync(page, pageSize, search, categoryId, minPrice, maxPrice);
            var categories = await _productService.GetCategoriesAsync();

            ViewBag.Categories = categories;
            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCategoryId = categoryId;
            ViewBag.CurrentMinPrice = minPrice;
            ViewBag.CurrentMaxPrice = maxPrice;

            return View(result);
        }

        /// <summary>
        /// Chi tiết sản phẩm
        /// </summary>
        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductDetailAsync(id);
            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}
