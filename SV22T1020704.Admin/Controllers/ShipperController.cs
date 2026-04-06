using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Common;
using SV22T1020704.Models.Partner;
using System.Drawing.Printing;

namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến người giao hàng
    /// </summary>
    /// 
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class ShipperController : Controller
    {
        public const int PAGESIZE = 20;
        // Hiển thị danh sách Shipper
        /// <summary>
        /// Tìm kiếm, hiển thị danh sách người giao hàng
        /// </summary>
        /// <returns></returns>
        public IActionResult Index()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = PAGESIZE,
                SearchValue = ""
            };

            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
/*            await Task.Delay(500); */

            var result = await PartnerDataService.ListShippersAsync(input);

            return View(result); 
        }

        // Giao diện Thêm mới
        /// <summary>
        /// Bổ sung người giao hàng mới
        /// </summary>
        /// <returns></returns>
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Người giao hàng";
            var data = new Shipper() { ShipperID = 0 };
            return View("Edit", data);
        }

        // Giao diện Chỉnh sửa
        /// <summary>
        /// Chỉnh sửa thông tin người giao hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public IActionResult Edit(int id)
        {
            ViewBag.Title = "Cập nhật Người giao hàng";
            var data = new Shipper()
            {
                ShipperID = id,
                ShipperName = "Giao Hàng Tiết Kiệm",
                Phone = "0905123456"
            };
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            ViewBag.Title = data.ShipperID == 0 ? "Bổ sung Người giao hàng" : "Cập nhật Người giao hàng";

            // 1. Kiểm tra dữ liệu đầu vào (Validation)
            if (string.IsNullOrWhiteSpace(data.ShipperName))
                ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

            if (string.IsNullOrWhiteSpace(data.Phone))
                ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");

            // 2. Nếu có lỗi thì trả lại View kèm theo thông báo
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }

            // 3. Nếu không có lỗi thì thực hiện lưu
            if (data.ShipperID == 0)
            {
                await PartnerDataService.AddShipperAsync(data);
            }
            else
            {
                await PartnerDataService.UpdateShipperAsync(data);
            }

            return RedirectToAction("Index");
        }

        // Giao diện xác nhận Xóa
        /// <summary>
        /// Xóa người giao hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // Giao diện xác nhận Xóa
        public async Task<IActionResult> Delete(int id)
        {
            // Nếu là yêu cầu POST (người dùng nhấn nút Xóa xác nhận)
            if (Request.Method == "POST")
            {
                await PartnerDataService.DeleteShipperAsync(id);
                return RedirectToAction("Index");
            }

            // Nếu là yêu cầu GET (hiển thị trang xác nhận)
            ViewBag.Title = "Xóa Người giao hàng";
            var model = await PartnerDataService.GetShipperAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            // Kiểm tra xem có cho phép xóa hay không (nếu cần)
            bool allowDelete = !(await PartnerDataService.IsUsedShipperAsync(id));
            ViewBag.AllowDelete = allowDelete;

            return View(model);
        }
    }
}