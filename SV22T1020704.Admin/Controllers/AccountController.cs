using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Security;
using System.Linq;
using System.Threading.Tasks;

namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng của tài khoản
    /// </summary>
    /// [Authorize]
    public class AccountController : Controller
    {
        [HttpGet]
        // Đăng nhập tài khoản
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Xử lý yêu cầu đăng nhập
        /// </summary>
        /// <param name="username"></param>
        /// <param name="password"></param>
        /// <returns></returns>

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password)
        {
            // Kiểm tra thông tin đăng nhập 
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Vui lòng nhập đủ thông tin");
                return View();
            }

            // Mã hóa mật khẩu đầu vào bằng MD5 (Theo chuẩn của hệ thống Admin)
            string hashedPassword = CryptHelper.HashMD5(password);

            // Xác thực tài khoản nhân viên từ CSDL
            var userAccount = await UserAccountService.AuthorizeEmployeeAsync(username, hashedPassword);

            if(userAccount == null)
            {
                ModelState.AddModelError("Error", "Đăng nhập thất bại");
                return View();
            }

            //Tạo thông tin để lưu trong Cookie
            var webUserData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(",").ToList()
            };

            //Ghi nhận phiên đăng nhập
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                webUserData.CreatePrincipal()
                );
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Thay đổi mật khẩu
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(oldPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ thông tin mật khẩu.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.ErrorMessage = "Xác nhận mật khẩu mới không khớp.";
                return View();
            }

            // Lấy thông tin user hiện tại từ Cookie/Claims
            var userData = User.GetUserData();
            if (userData == null || string.IsNullOrEmpty(userData.UserName))
            {
                return RedirectToAction("Login");
            }

            // 1. Kiểm tra mật khẩu cũ (Authorize)
            string hashedOldPassword = CryptHelper.HashMD5(oldPassword);
            var authResult = await UserAccountService.AuthorizeEmployeeAsync(userData.UserName, hashedOldPassword);

            if (authResult == null)
            {
                ViewBag.ErrorMessage = "Mật khẩu cũ không chính xác.";
                return View();
            }

            // 2. Cập nhật mật khẩu mới
            string hashedNewPassword = CryptHelper.HashMD5(newPassword);
            bool success = await UserAccountService.ChangePasswordEmployeeAsync(userData.UserName, hashedNewPassword);

            if (success)
            {
                ViewBag.SuccessMessage = "Thay đổi mật khẩu thành công!";
                return View();
            }
            else
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra khi cập nhật mật khẩu. Vui lòng thử lại sau.";
                return View();
            }
        }
        /// <summary>
        /// Đăng xuất
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            ViewBag.Title = "Tài khoản không được phép truy cập chức năng này";
            return View();
        }
    }
}