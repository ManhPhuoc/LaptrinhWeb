using Microsoft.EntityFrameworkCore;
using SV22T1020704.Shop.Data;
using SV22T1020704.Shop.Models;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Cài đặt nghiệp vụ sản phẩm (read-only cho Shop)
    /// </summary>
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lấy danh sách sản phẩm đang bán, có phân trang, tìm kiếm, lọc theo loại hàng.
        /// Dùng AsNoTracking + Select projection (không cần Include).
        /// </summary>
        public async Task<ProductPagedResult> GetProductsAsync(int page = 1, int pageSize = 12, string? search = null, int? categoryId = null, decimal? minPrice = null, decimal? maxPrice = null)
        {
            var query = _context.Products
                .AsNoTracking()
                .Where(p => p.IsSelling);

            // Lọc theo từ khóa tìm kiếm
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(p => p.ProductName.Contains(search)
                                      || (p.ProductDescription != null && p.ProductDescription.Contains(search)));
            }

            // Lọc theo loại hàng
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Lọc theo khoảng giá
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Tổng số kết quả
            int totalCount = await query.CountAsync();

            // Phân trang — Select projection tự động JOIN Category
            var items = await query
                .OrderBy(p => p.ProductName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductListViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    Price = p.Price,
                    Photo = p.Photo,
                    Unit = p.Unit,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    CategoryId = p.CategoryId
                })
                .ToListAsync();

            return new ProductPagedResult
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        /// <summary>
        /// Lấy chi tiết một sản phẩm
        /// </summary>
        public async Task<ProductDetailViewModel?> GetProductDetailAsync(int productId)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.ProductId == productId)
                .Select(p => new ProductDetailViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ProductDescription = p.ProductDescription,
                    Price = p.Price,
                    Unit = p.Unit,
                    Photo = p.Photo,
                    IsSelling = p.IsSelling,
                    CategoryName = p.Category != null ? p.Category.CategoryName : "",
                    CategoryId = p.CategoryId,
                    Photos = p.Photos
                              .Where(pp => !pp.IsHidden)
                              .OrderBy(pp => pp.DisplayOrder)
                              .ToList(),
                    Attributes = p.Attributes
                                  .OrderBy(pa => pa.DisplayOrder)
                                  .ToList()
                })
                .FirstOrDefaultAsync();

            return product;
        }

        /// <summary>
        /// Lấy danh sách loại hàng (cho dropdown filter)
        /// </summary>
        public async Task<List<CategoryViewModel>> GetCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .Select(c => new CategoryViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName
                })
                .ToListAsync();
        }
    }
}
