using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models;
using SV22T1020704.Models.Catalog;
using SV22T1020704.Models.Common;


namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến loại hàng
    /// </summary>
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class CategoryController : Controller
    {
        // Hiển thị danh sách loại hàng
        /// <summary>
        /// Tìm kiếm, hiển thị danh sách loại hàng
        /// </summary>
        /// <returns></returns>
        public const int PAGESIZE = 10;
        public const string SEARCH_CATEGORY = "SearchCategory";

        public IActionResult Index()
        {
            // Lấy lại điều kiện tìm kiếm từ Session nếu có
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SEARCH_CATEGORY);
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
/*            await Task.Delay(500); */// Tạo hiệu ứng loading nhẹ
                                   // Gọi Service lấy dữ liệu thật (Sử dụng CommonDataService cho Category)
            var result = await CatalogDataService.ListCategoriesAsync(input);

            // Lưu lại điều kiện vào Session
            ApplicationContext.SetSessionData(SEARCH_CATEGORY, input);

            return View(result);
        }

        // Giao diện Thêm mới

        /// <summary>
        /// Bổ sung loại hàng mới
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Loại hàng";
            var data = new Category() { CategoryID = 0 };
            return View("Edit", data);
        }

        // Giao diện Chỉnh sửa
        /// <summary>
        /// Chỉnh sửa thông tin loại hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // Giao diện Chỉnh sửa
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật Loại hàng";

            // Lấy dữ liệu thật từ Database bằng Service
            var data = await CatalogDataService.GetCategoryAsync(id);

            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }


        [HttpPost]
        public async Task<IActionResult> SaveData(Category data)
        {
            ViewBag.Title = data.CategoryID == 0 ? "Bổ sung loại hàng" : "Cập nhật loại hàng";

            // 1. Kiểm tra dữ liệu đầu vào
            if (string.IsNullOrWhiteSpace(data.CategoryName))
                ModelState.AddModelError(nameof(data.CategoryName), "Vui lòng nhập tên loại hàng");

            // 2. Nếu có lỗi thì trả về View Edit kèm theo thông báo
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            // 3. Nếu không có lỗi thì thực hiện lưu (Gợi ý: gọi Business Layer của bạn)
            if (data.CategoryID == 0)
                await CatalogDataService.AddCategoryAsync(data);
            else
                await CatalogDataService.UpdateCategoryAsync(data);

            return RedirectToAction("Index");
        }
        // Giao diện xác nhận Xóa

        /// <summary>
        /// Xóa loại hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // Giao diện xác nhận Xóa
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là yêu cầu POST (người dùng nhấn nút Xóa xác nhận)
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteCategoryAsync(id);
                return RedirectToAction("Index");
            }

            // Nếu là yêu cầu GET (hiển thị trang xác nhận)
            ViewBag.Title = "Xóa loại hàng";
            var model = await CatalogDataService.GetCategoryAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
    }
}