using SV22T1020704.Shop.Models;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Interface xử lý nghiệp vụ giỏ hàng
    /// </summary>
    public interface ICartService
    {
        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng (nếu đã có thì tăng số lượng)
        /// </summary>
        Task AddToCartAsync(string userId, int productId, int quantity = 1);

        /// <summary>
        /// Cập nhật số lượng của một sản phẩm trong giỏ
        /// </summary>
        Task UpdateQuantityAsync(string userId, int productId, int quantity);

        /// <summary>
        /// Xóa một sản phẩm ra khỏi giỏ hàng
        /// </summary>
        Task RemoveFromCartAsync(string userId, int productId);

        /// <summary>
        /// Lấy toàn bộ giỏ hàng của user
        /// </summary>
        Task<CartViewModel> GetCartAsync(string userId);

        /// <summary>
        /// Lấy số lượng mặt hàng trong giỏ (cho badge trên navbar)
        /// </summary>
        Task<int> GetCartItemCountAsync(string userId);

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// </summary>
        Task ClearCartAsync(string userId);
    }
}
