using Microsoft.EntityFrameworkCore;
using SV22T1020704.Shop.Data;
using SV22T1020704.Shop.Data.Entities;
using SV22T1020704.Shop.Models;

namespace SV22T1020704.Shop.Services
{
    /// <summary>
    /// Cài đặt nghiệp vụ đơn hàng
    /// </summary>
    public class OrderService : IOrderService
    {
        private readonly ApplicationDbContext _context;
        private readonly ICartService _cartService;

        public OrderService(ApplicationDbContext context, ICartService cartService)
        {
            _context = context;
            _cartService = cartService;
        }

        /// <summary>
        /// Tạo đơn hàng từ giỏ hàng hiện tại (Session).
        /// Kiểm tra giỏ hàng không rỗng, sản phẩm còn bán, rồi tạo Order + OrderDetails.
        /// Sau khi tạo xong → xóa giỏ hàng.
        /// </summary>
        public async Task<int> CreateOrderAsync(string userId, CheckoutViewModel model)
        {
            int customerId = int.Parse(userId);

            // Lấy giỏ hàng từ Session qua CartService
            var cart = await _cartService.GetCartAsync(userId);

            // Kiểm tra giỏ hàng rỗng
            if (!cart.Items.Any())
                throw new InvalidOperationException("Giỏ hàng trống, không thể đặt hàng.");

            // Lấy thông tin sản phẩm từ DB để kiểm tra
            var productIds = cart.Items.Select(ci => ci.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.ProductId))
                .ToListAsync();

            // Kiểm tra tất cả sản phẩm còn bán
            var unavailableProducts = products.Where(p => !p.IsSelling).ToList();
            if (unavailableProducts.Any())
            {
                var names = string.Join(", ", unavailableProducts.Select(p => p.ProductName));
                throw new InvalidOperationException($"Sản phẩm sau đã ngừng bán: {names}. Vui lòng xóa khỏi giỏ hàng.");
            }

            // Sử dụng transaction để đảm bảo tính toàn vẹn dữ liệu
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Tạo đơn hàng
                var order = new Order
                {
                    UserId = customerId,
                    OrderDate = DateTime.Now,
                    DeliveryAddress = $"{model.ReceiverName} - {model.ReceiverPhone} - {model.DeliveryAddress}",
                    DeliveryProvince = model.DeliveryProvince,
                    Status = 1 // New
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync(); // Lưu để lấy OrderId

                // Tạo chi tiết đơn hàng từ giỏ hàng Session
                var orderDetails = cart.Items.Select(ci => new OrderDetail
                {
                    OrderId = order.OrderId,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    UnitPrice = ci.Price
                }).ToList();

                _context.OrderDetails.AddRange(orderDetails);
                await _context.SaveChangesAsync();

                // Xóa giỏ hàng sau khi đặt hàng thành công
                await _cartService.ClearCartAsync(userId);

                await transaction.CommitAsync();

                return order.OrderId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        /// <summary>
        /// Lấy danh sách đơn hàng của user, sắp xếp theo ngày mới nhất
        /// </summary>
        public async Task<List<OrderViewModel>> GetOrdersByUserAsync(string userId)
        {
            int customerId = int.Parse(userId);
            var orders = await _context.Orders
                .AsNoTracking()
                .Where(o => o.UserId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    DeliveryAddress = o.DeliveryAddress,
                    DeliveryProvince = o.DeliveryProvince,
                    Status = o.Status,
                    TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.UnitPrice)
                })
                .ToListAsync();

            return orders;
        }

        /// <summary>
        /// Lấy chi tiết một đơn hàng (chỉ trả về nếu đơn thuộc userId — bảo mật)
        /// </summary>
        public async Task<OrderViewModel?> GetOrderDetailsAsync(int orderId, string userId)
        {
            int customerId = int.Parse(userId);
            var order = await _context.Orders
                .AsNoTracking()
                .Where(o => o.OrderId == orderId && o.UserId == customerId)
                .Select(o => new OrderViewModel
                {
                    OrderId = o.OrderId,
                    OrderDate = o.OrderDate,
                    DeliveryAddress = o.DeliveryAddress,
                    DeliveryProvince = o.DeliveryProvince,
                    Status = o.Status,
                    TotalAmount = o.OrderDetails.Sum(od => od.Quantity * od.UnitPrice),
                    OrderDetails = o.OrderDetails.Select(od => new OrderDetailViewModel
                    {
                        OrderDetailId = 0, // Không dùng ID lẻ nữa
                        ProductId = od.ProductId,
                        ProductName = od.Product!.ProductName,
                        Photo = od.Product.Photo,
                        Quantity = od.Quantity,
                        UnitPrice = od.UnitPrice
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return order;
        }
    }
}
