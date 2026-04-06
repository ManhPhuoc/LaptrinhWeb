using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020704.Shop.Services;
using System.Security.Claims;

namespace SV22T1020704.Shop.Areas.Customer.Controllers
{
    /// <summary>
    /// Quản lý giỏ hàng (yêu cầu đăng nhập)
    /// </summary>
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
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
        /// Hiển thị giỏ hàng
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartAsync(GetUserId());
            return View(cart);
        }

        /// <summary>
        /// Thêm sản phẩm vào giỏ hàng.
        /// Sau khi thêm → quay lại trang trước (không bắt về Cart).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1, string? returnUrl = null)
        {
            try
            {
                await _cartService.AddToCartAsync(GetUserId(), productId, quantity);
                TempData["SuccessMessage"] = "Đã thêm sản phẩm vào giỏ hàng.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            // Quay lại trang trước nếu có, không thì về Cart
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Cập nhật số lượng sản phẩm trong giỏ
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int productId, int quantity)
        {
            try
            {
                await _cartService.UpdateQuantityAsync(GetUserId(), productId, quantity);
                TempData["SuccessMessage"] = "Cập nhật số lượng thành công.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa sản phẩm ra khỏi giỏ hàng
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int productId)
        {
            await _cartService.RemoveFromCartAsync(GetUserId(), productId);
            TempData["SuccessMessage"] = "Đã xóa sản phẩm khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// Xóa toàn bộ giỏ hàng
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Clear()
        {
            await _cartService.ClearCartAsync(GetUserId());
            TempData["SuccessMessage"] = "Đã xóa sạch giỏ hàng.";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// API: Lấy số lượng item trong giỏ (cho badge trên navbar)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCartCount()
        {
            var count = await _cartService.GetCartItemCountAsync(GetUserId());
            return Json(new { count });
        }
    }
}
