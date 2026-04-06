using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Common;
using SV22T1020704.Models.HR;

namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đế nhân viên
    /// </summary>
    /// 
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class EmployeeController : Controller
    {
        // Danh sách nhân viên
        /// <summary>
        /// Tìm kiếm, hiển thị danh sách nhân viên using 
        /// </summary>
        /// <returns></returns>
        public const int PAGESIZE = 10;
        public const string SEARCH_EMPLOYEE = "SearchEmployee";

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SEARCH_EMPLOYEE);
            if (input == null)
            {
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = ""
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
/*            await Task.Delay(1000);*/
            // Gọi hàm từ HRDataService bạn vừa gửi
            var result = await HRDataService.ListEmployeesAsync(input);

            // Lưu lại session
            ApplicationContext.SetSessionData(SEARCH_EMPLOYEE, input);

            return View(result);
        }

        // Giao diện Thêm mới
        /// <summary>
        /// Bổ sung nhân viên mới
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Nhân viên";
            var data = new Employee() { EmployeeID = 0, Photo = "nophoto.png" };
            return View("Edit", data);
        }

        // Giao diện Chỉnh sửa
        /// <summary>
        /// Cập nhật thông tin nhân viên(không cập nhật mật khẩu, phân quyền)
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Nhân viên";
            var data = await HRDataService.GetEmployeeAsync(id);
            if (data == null)
            {
                return RedirectToAction("Index");
            }
            return View(data);
        }


        [HttpPost]
        public async Task<IActionResult> SaveData(Employee data)
        {
            ViewBag.Title = data.EmployeeID == 0 ? "Bổ sung Nhân viên" : "Cập nhật Nhân viên";

            // 1. Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(data.FullName))
                ModelState.AddModelError(nameof(data.FullName), "Vui lòng nhập họ tên nhân viên");

            // 2. Kiểm tra số điện thoại
            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");

            // 3. Kiểm tra Email
            if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Vui lòng nhập email");

            // Nếu có lỗi, trả về View Edit cùng với dữ liệu đã nhập
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            // Nếu hợp lệ, tiến hành lưu (gọi Service của bạn)
            // ... logic lưu data ...

            return RedirectToAction("Index");
        }

        // Giao diện Xóa
        // Giao diện xác nhận Xóa
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là yêu cầu POST (người dùng nhấn nút Xóa xác nhận)
            if (Request.Method == "POST")
            {
                await HRDataService.DeleteEmployeeAsync(id);
                return RedirectToAction("Index");
            }

            // Nếu là yêu cầu GET (hiển thị trang xác nhận)
            ViewBag.Title = "Xóa nhân viên";

            // Lấy dữ liệu thật từ Database dựa vào id
            var model = await HRDataService.GetEmployeeAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        // Giao diện Đổi mật khẩu
        /// <summary>
        /// Đổi mật khẩu của nhân viên
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // Giao diện Đổi mật khẩu
        public async Task<IActionResult> ChangePassword(int id)
        {
            ViewBag.Title = "Đổi mật khẩu nhân viên";

            // Lấy dữ liệu thật từ Database dựa vào id
            var model = await HRDataService.GetEmployeeAsync(id);

            // Nếu không tìm thấy nhân viên, quay lại trang danh sách
            if (model == null)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // Giao diện Thay đổi vai trò
        /// <summary>
        /// Phân quyền cho nhân viên
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> ChangeRoles(int id)
        {
            ViewBag.Title = "Thiết lập vai trò cho nhân viên";
            var model = await HRDataService.GetEmployeeAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRoles(int id, string[] roleNames)
        {
            string roles = roleNames != null ? string.Join(",", roleNames) : "";
            await HRDataService.UpdateRolesAsync(id, roles);
            return RedirectToAction("Index");
        }
    }
}