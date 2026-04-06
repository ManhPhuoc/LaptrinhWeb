using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Shop.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SV22T1020704.Shop.Areas.Customer.Controllers
{
    /// <summary>
    /// Quản lý thông tin cá nhân và mật khẩu (yêu cầu đăng nhập)
    /// </summary>
    [Area("Customer")]
    [Authorize]
    public class ProfileController : Controller
    {
        public ProfileController()
        {
        }

        /// <summary>
        /// Xem thông tin cá nhân
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrEmpty(userData.UserId))
                return RedirectToAction("Login", "Account");

            var customer = await PartnerDataService.GetCustomerAsync(int.Parse(userData.UserId));
            if (customer == null)
                return NotFound();

            var model = new ProfileViewModel
            {
                Email = customer.Email,
                FullName = customer.CustomerName,
                PhoneNumber = customer.Phone
            };

            return View(model);
        }

        /// <summary>
        /// Cập nhật thông tin cá nhân
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(ProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View("Index", model);

            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrEmpty(userData.UserId))
                return RedirectToAction("Login", "Account");

            var customer = await PartnerDataService.GetCustomerAsync(int.Parse(userData.UserId));
            if (customer == null)
                return NotFound();

            // Cập nhật thông tin
            customer.CustomerName = model.FullName ?? customer.CustomerName;
            customer.Phone = model.PhoneNumber;

            var result = await PartnerDataService.UpdateCustomerAsync(customer);

            if (result)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công.";
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Không thể cập nhật thông tin. Vui lòng thử lại.");
                return View("Index", model);
            }

            return RedirectToAction("Index");
        }

        /// <summary>
        /// GET: Hiển thị form đổi mật khẩu
        /// </summary>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View(new ChangePasswordViewModel());
        }

        /// <summary>
        /// POST: Xử lý đổi mật khẩu
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrEmpty(userData.UserId))
                return RedirectToAction("Login", "Account");

            // Kiểm tra mật khẩu hiện tại (Chưa có hàm kiểm tra riêng, tạm gọi Authorize)
            string currentHashedPassword = CryptHelper.HashMD5(model.CurrentPassword);
            var checkAuth = await UserAccountService.AuthorizeCustomerAsync(userData.Email ?? "", currentHashedPassword);
            
            if (checkAuth == null)
            {
                ModelState.AddModelError("CurrentPassword", "Mật khẩu hiện tại không chính xác.");
                return View(model);
            }

            // Thực hiện đổi mật khẩu
            string newHashedPassword = CryptHelper.HashMD5(model.NewPassword);
            var result = await UserAccountService.ChangePasswordCustomerAsync(userData.Email ?? "", newHashedPassword);

            if (result)
            {
                TempData["SuccessMessage"] = "Đổi mật khẩu thành công.";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError(string.Empty, "Đã có lỗi xảy ra. Vui lòng thử lại.");
            return View(model);
        }
    }
}
