using SV22T1020704.Shop.Models;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Interface xử lý nghiệp vụ sản phẩm (read-only cho Shop)
    /// </summary>
    public interface IProductService
    {
        /// <summary>
        /// Lấy danh sách sản phẩm có phân trang và lọc theo loại hàng
        /// </summary>
        Task<ProductPagedResult> GetProductsAsync(int page = 1, int pageSize = 12, string? search = null, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null);

        /// <summary>
        /// Lấy chi tiết một sản phẩm
        /// </summary>
        Task<ProductDetailViewModel?> GetProductDetailAsync(int productId);

        /// <summary>
        /// Lấy danh sách loại hàng (cho filter)
        /// </summary>
        Task<List<CategoryViewModel>> GetCategoriesAsync();
    }

    /// <summary>
    /// Kết quả phân trang sản phẩm
    /// </summary>
    public class ProductPagedResult
    {
        public List<ProductListViewModel> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 1;
        public bool HasPreviousPage => Page > 1;
        public bool HasNextPage => Page < TotalPages;
    }

    /// <summary>
    /// ViewModel cho loại hàng (dùng cho filter dropdown)
    /// </summary>
    public class CategoryViewModel
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
