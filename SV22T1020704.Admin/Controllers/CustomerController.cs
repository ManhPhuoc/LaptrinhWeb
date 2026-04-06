using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Partner;
using SV22T1020704.Models;
using SV22T1020704.Models.Common;
using System.Threading.Tasks; // Đảm bảo đã Reload project Models để hết gạch đỏ dòng này

namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến khách hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class CustomerController : Controller
    {
/*        public const int PAGESIZE = 10; // Hard code*/
        public const string SEARCH_CUSTOMER = "SearchCustomer";
        // 1. Trang danh sách khách hàng
        /// <summary>
        /// Nhập đầu vào tìm kiếm và hiển thị kết quả tìm
        /// </summary>
        /// <returns></returns>

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SEARCH_CUSTOMER);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = " "
                };
            }
            return View(input);
        }

        /// <summary>
        /// Tìm kiếm và trả về kết quả phân trang
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
/*            await Task.Delay(1000);*/
            //Tìm kiếm
            var result = await PartnerDataService.ListCustomersAsync(input);

            //Lưu lại điều kiện tìm kiếm vào Session
            ApplicationContext.SetSessionData(SEARCH_CUSTOMER, input);

            //Trả về kết quả cho View
            return View(result);

        }

        // 2. Trang giao diện Thêm mới
        /// <summary>
        /// Tạo khách hàng mới
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Khách hàng";
            var model = new Customer()
            {
                CustomerID = 0
            };
            return View("Edit", model);
        }

        // 3. Trang giao diện Chỉnh sửa
        /// <summary>
        /// Chỉnh sửa thông tin khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Khách hàng";
            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }

        /// <summary>
        /// Lưu dữ liệu
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaveData(Customer data)
        {
            ViewBag.Title = data.CustomerID == 0 ? "Bổ sung khách hàng" : "Cập nhật thông tin khách hàng";
             
            //TODO: Kiểm tra dữ liệu đầu vào có hợp lệ hay không ?
            //Sử dụng ModelState để kiểm soát lỗi và thông báo lỗi
            if (string.IsNullOrWhiteSpace(data.CustomerName))
                ModelState.AddModelError(nameof(data.CustomerName), "Vui lòng nhập tên khách hàng");

            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Hãy cho biết email của khách hàng");
            else if (!(await PartnerDataService.ValidateCustomerEmailAsync(data.Email, data.CustomerID)))
                ModelState.AddModelError(nameof(data.Email), "Email này đã có người sử dụng");

            if(string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn Tỉnh/Thành");

            //Điều chỉnh dữ liệu theo logic/qui ước của hệ thống
            if (string.IsNullOrEmpty(data.ContactName)) data.ContactName = "";
            if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
            if (string.IsNullOrEmpty(data.Address)) data.Address = "";

            //Nếu có lỗi thì thông báo cho người dùng qua View
            if(!ModelState.IsValid)
            {
                return View("Edit", data);
            }    
            //Lưu dữ liệu vào CSDL
            if (data.CustomerID == 0)
            {
                await PartnerDataService.AddCustomerAsync(data);
                PaginationSearchInput input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = data.ContactName
                };
            }
            else
            {
                await PartnerDataService.UpdateCustomerAsync(data);
            }
            return RedirectToAction("Index");
        }
        // 4. Trang xác nhận xóa
        /// <summary>
        /// Xóa khách hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Delete(int id)
        {
            if(Request.Method == "POST")
            {
                await PartnerDataService.DeleteCustomerAsync(id);
                return RedirectToAction("Index");
            }    

            var model = await PartnerDataService.GetCustomerAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            bool allowDelete = !(await PartnerDataService.IsUsedCustomerAsync(id));
            ViewBag.AllowDelete = allowDelete;
            return View(model);
        }

        // 5. Trang thay đổi mật khẩu (File ChangePassword.cshtml bạn đã tạo)
        public async Task<IActionResult> ChangePassword(int id)
        {
            ViewBag.Title = "Thay đổi mật khẩu khách hàng";

            // Lấy dữ liệu thật từ Database dựa vào id
            var model = await PartnerDataService.GetCustomerAsync(id);

            // Nếu không tìm thấy khách hàng, quay lại trang Index
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // 6. Xử lý nút Lưu dữ liệu (Action này nhận dữ liệu từ Form)
        [HttpPost]
        public IActionResult Save(Customer data)
        {
            // Tạm thời điều hướng về trang chủ sau khi nhấn Lưu
            return RedirectToAction("Index");
        }
    }
}