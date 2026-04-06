using Microsoft.EntityFrameworkCore;
using SV22T1020704.Shop.Data;
using SV22T1020704.Shop.Models;
using System.Text.Json;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Cài đặt nghiệp vụ giỏ hàng — Lưu trữ trong Session.
    /// Không cần bảng CartItems trong DB.
    /// </summary>
    public class CartService : ICartService
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string CartSessionKey = "ShoppingCart";

        public CartService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Lấy ISession hiện tại
        /// </summary>
        private ISession Session => _httpContextAccessor.HttpContext!.Session;

        /// <summary>
        /// Lấy giỏ hàng từ Session (key theo userId)
        /// </summary>
        private List<SessionCartItem> GetCartFromSession(string userId)
        {
            var key = $"{CartSessionKey}_{userId}";
            var json = Session.GetString(key);
            if (string.IsNullOrEmpty(json))
                return new List<SessionCartItem>();
            return JsonSerializer.Deserialize<List<SessionCartItem>>(json) ?? new List<SessionCartItem>();
        }

        /// <summary>
        /// Lưu giỏ hàng vào Session
        /// </summary>
        private void SaveCartToSession(string userId, List<SessionCartItem> items)
        {
            var key = $"{CartSessionKey}_{userId}";
            var json = JsonSerializer.Serialize(items);
            Session.SetString(key, json);
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng.
        /// Nếu sản phẩm đã có trong giỏ → tăng số lượng.
        /// </summary>
        public async Task AddToCartAsync(string userId, int productId, int quantity = 1)
        {
            if (quantity < 1)
                throw new ArgumentException("Số lượng phải >= 1.");

            // Kiểm tra sản phẩm có tồn tại và đang bán không
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new InvalidOperationException("Sản phẩm không tồn tại.");
            if (!product.IsSelling)
                throw new InvalidOperationException("Sản phẩm đã ngừng bán.");

            var cart = GetCartFromSession(userId);

            var existingItem = cart.FirstOrDefault(ci => ci.ProductId == productId);
            if (existingItem != null)
            {
                // Đã có → tăng số lượng
                existingItem.Quantity += quantity;
            }
            else
            {
                // Chưa có → thêm mới
                cart.Add(new SessionCartItem
                {
                    ProductId = productId,
                    Quantity = quantity,
                    DateAdded = DateTime.Now
                });
            }

            SaveCartToSession(userId, cart);
        }

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ.
        /// Nếu quantity <= 0 → xóa khỏi giỏ.
        /// </summary>
        public async Task UpdateQuantityAsync(string userId, int productId, int quantity)
        {
            var cart = GetCartFromSession(userId);
            var cartItem = cart.FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem == null)
                throw new InvalidOperationException("Sản phẩm không có trong giỏ hàng.");

            if (quantity <= 0)
            {
                cart.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = quantity;
            }

            SaveCartToSession(userId, cart);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Xóa một sản phẩm ra khỏi giỏ hàng
        /// </summary>
        public async Task RemoveFromCartAsync(string userId, int productId)
        {
            var cart = GetCartFromSession(userId);
            cart.RemoveAll(ci => ci.ProductId == productId);
            SaveCartToSession(userId, cart);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Lấy toàn bộ giỏ hàng của user, trả về CartViewModel.
        /// Query DB để lấy thông tin sản phẩm (tên, ảnh, giá).
        /// </summary>
        public async Task<CartViewModel> GetCartAsync(string userId)
        {
            var cart = GetCartFromSession(userId);

            if (!cart.Any())
            {
                return new CartViewModel { Items = new List<CartItemViewModel>() };
            }

            var productIds = cart.Select(ci => ci.ProductId).ToList();
            var products = await _context.Products
                .AsNoTracking()
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            var items = cart
                .OrderByDescending(ci => ci.DateAdded)
                .Select(ci =>
                {
                    var product = products.FirstOrDefault(p => p.ProductId == ci.ProductId);
                    return new CartItemViewModel
                    {
                        CartItemId = ci.ProductId, // Dùng ProductId làm key
                        ProductId = ci.ProductId,
                        ProductName = product?.ProductName ?? "Sản phẩm không tồn tại",
                        Photo = product?.Photo,
                        Price = product?.Price ?? 0,
                        Quantity = ci.Quantity
                    };
                })
                .Where(ci => ci.Price > 0) // Loại bỏ sản phẩm đã bị xóa
                .ToList();

            return new CartViewModel { Items = items };
        }

        /// <summary>
        /// Lấy số lượng mặt hàng (loại) trong giỏ — dùng cho badge trên navbar
        /// </summary>
        public async Task<int> GetCartItemCountAsync(string userId)
        {
            var cart = GetCartFromSession(userId);
            await Task.CompletedTask;
            return cart.Count;
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng của user
        /// </summary>
        public async Task ClearCartAsync(string userId)
        {
            var key = $"{CartSessionKey}_{userId}";
            Session.Remove(key);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Lấy danh sách cart items thô từ session (dùng cho OrderService)
        /// </summary>
        public List<SessionCartItem> GetRawCartItems(string userId)
        {
            return GetCartFromSession(userId);
        }
    }

    /// <summary>
    /// Model lưu trong Session (chỉ lưu ProductId + Quantity + DateAdded)
    /// </summary>
    public class SessionCartItem
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
        public DateTime DateAdded { get; set; } = DateTime.Now;
    }
}
