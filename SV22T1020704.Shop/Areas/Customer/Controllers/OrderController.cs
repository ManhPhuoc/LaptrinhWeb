using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020704.Shop.Models;
using SV22T1020704.Shop.Services;
using System.Security.Claims;

namespace SV22T1020704.Shop.Areas.Customer.Controllers
{
    /// <summary>
    /// Đặt hàng và xem lịch sử đơn hàng (yêu cầu đăng nhập)
    /// </summary>
    [Area("Customer")]
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;

        public OrderController(IOrderService orderService, ICartService cartService)
        {
            _orderService = orderService;
            _cartService = cartService;
        }

        /// <summary>
        /// Lấy UserId hiện tại từ Cookie
        /// </summary>
        private string GetUserId()
        {
            var userData = User.GetUserData();
            return userData?.UserId
                ?? throw new UnauthorizedAccessException("Không xác định được người dùng.");
        }

        /// <summary>
        /// GET: Hiển thị trang checkout (form nhập địa chỉ giao hàng + tóm tắt giỏ hàng)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Checkout()
        {
            var cart = await _cartService.GetCartAsync(GetUserId());

            if (!cart.Items.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng trống, không thể thanh toán.";
                return RedirectToAction("Index", "Cart", new { area = "Customer" });
            }

            var model = new CheckoutViewModel
            {
                Items = cart.Items
            };

            return View(model);
        }

        /// <summary>
        /// POST: Xử lý đặt hàng
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // Load lại giỏ hàng cho view
                var cart = await _cartService.GetCartAsync(GetUserId());
                model.Items = cart.Items;
                return View(model);
            }

            try
            {
                var orderId = await _orderService.CreateOrderAsync(GetUserId(), model);
                TempData["SuccessMessage"] = $"Đặt hàng thành công! Mã đơn hàng: #{orderId}";
                return RedirectToAction("OrderDetails", new { id = orderId });
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
                // Load lại giỏ hàng cho view
                var cart = await _cartService.GetCartAsync(GetUserId());
                model.Items = cart.Items;
                return View(model);
            }
        }

        /// <summary>
        /// Lịch sử đơn hàng
        /// </summary>
        public async Task<IActionResult> OrderHistory()
        {
            var orders = await _orderService.GetOrdersByUserAsync(GetUserId());
            return View(orders);
        }

        /// <summary>
        /// Chi tiết một đơn hàng (chỉ xem được đơn của chính mình)
        /// </summary>
        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _orderService.GetOrderDetailsAsync(id, GetUserId());
            if (order == null)
                return NotFound();

            return View(order);
        }
    }
}
