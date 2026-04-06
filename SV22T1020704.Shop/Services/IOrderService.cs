using SV22T1020704.Shop.Models;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Interface xử lý nghiệp vụ đơn hàng
    /// </summary>
    public interface IOrderService
    {
        /// <summary>
        /// Tạo đơn hàng từ giỏ hàng hiện tại
        /// </summary>
        Task<int> CreateOrderAsync(string userId, CheckoutViewModel model);

        /// <summary>
        /// Lấy danh sách đơn hàng của user
        /// </summary>
        Task<List<OrderViewModel>> GetOrdersByUserAsync(string userId);

        /// <summary>
        /// Lấy chi tiết một đơn hàng (chỉ trả về nếu đơn thuộc userId)
        /// </summary>
        Task<OrderViewModel?> GetOrderDetailsAsync(int orderId, string userId);
    }
}
