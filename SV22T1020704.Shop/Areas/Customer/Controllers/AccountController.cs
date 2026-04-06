using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Partner;
using SV22T1020704.Shop.Models;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SV22T1020704.Shop.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // Mã hóa mật khẩu đầu vào bằng MD5 trước khi kiểm tra
                string hashedPassword = CryptHelper.HashMD5(model.Password);

                // Xác thực tài khoản khách hàng
                var userAccount = await UserAccountService.AuthorizeCustomerAsync(model.Email, hashedPassword);

                if (userAccount != null)
                {
                    // Tạo dữ liệu để lưu vào Cookie
                    var webUserData = new WebUserData()
                    {
                        UserId = userAccount.UserId,
                        UserName = userAccount.UserName,
                        DisplayName = userAccount.DisplayName,
                        Email = userAccount.Email,
                        Photo = userAccount.Photo,
                        Roles = userAccount.RoleNames?.Split(',').ToList() ?? new List<string>()
                    };

                    // Ghi nhận phiên đăng nhập
                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        webUserData.CreatePrincipal(),
                        new AuthenticationProperties
                        {
                            IsPersistent = model.RememberMe
                        });

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                ModelState.AddModelError(string.Empty, "Email hoặc mật khẩu không chính xác.");
            }
            return View(model);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl = null)
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home", new { area = "" });
            }
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (ModelState.IsValid)
            {
                // Kiểm tra email đã tồn tại chưa
                if (!await PartnerDataService.ValidateCustomerEmailAsync(model.Email))
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng bởi một tài khoản khác.");
                    return View(model);
                }

                // Tạo đối tượng khách hàng mới
                var customer = new SV22T1020704.Models.Partner.Customer
                {
                    CustomerName = model.FullName,
                    ContactName = model.FullName,
                    Phone = model.PhoneNumber,
                    Email = model.Email,
                    Password = CryptHelper.HashMD5(model.Password),
                    IsLocked = false
                };

                // Lưu vào CSDL bảng Customers
                int customerID = await PartnerDataService.AddCustomerAsync(customer);

                if (customerID > 0)
                {
                    // Đăng nhập ngay sau khi đăng ký thành công
                    var webUserData = new WebUserData()
                    {
                        UserId = customerID.ToString(),
                        UserName = model.Email,
                        DisplayName = model.Email,
                        Email = model.Email,
                        Photo = "",
                        Roles = new List<string>()
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        webUserData.CreatePrincipal());

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home", new { area = "" });
                }

                ModelState.AddModelError(string.Empty, "Đã có lỗi xảy ra trong quá trình đăng ký. Vui lòng thử lại.");
            }
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home", new { area = "" });
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
