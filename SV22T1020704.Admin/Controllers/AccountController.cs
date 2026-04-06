using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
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
        public IActionResult ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                ViewBag.ErrorMessage = "Vui lòng nhập đầy đủ thông tin mật khẩu.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp nhau.";
                return View();
            }

            // Logic cập nhật mật khẩu vào Database sẽ viết tại đây sau này
            return RedirectToAction("Index", "Home");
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