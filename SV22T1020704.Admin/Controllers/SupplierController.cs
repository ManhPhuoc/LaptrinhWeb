using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using SV22T1020704.Admin;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Common;
using SV22T1020704.Models.Partner;

namespace SV22T1020704.Admin.Controllers
{
    [Authorize(Roles = $"{WebUserRoles.Administrator}")]
    public class SupplierController : Controller
    {
/*        public const int PAGESIZE = 20;*/
        public IActionResult Index()
        {
            var input = new PaginationSearchInput()
            {
                Page = 1,
                PageSize = ApplicationContext.PageSize,
                SearchValue = ""
            };

            return View(input);   
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
/*            await Task.Delay(1000);*/

            var result = await PartnerDataService.ListSuppliersAsync(input);

            return View(result);
        }
        /*  public async Task<IActionResult> Create(Supplier data)
          {
              if (data.SupplierID == 0)
              {
                  await PartnerDataService.AddSupplierAsync(data);
              }
              else
              {
                  await PartnerDataService.UpdateSupplierAsync(data);
              }

              return RedirectToAction("Index");
          }*/
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung Nhà cung cấp";
            ModelState.Clear();
            var model = new Supplier()
            {
                SupplierID = 0
            };
            return View("Edit", model);
        }
        /* public IActionResult Edit(int id)
         {
             ViewBag.Title = "Cập nhật thông tin nhà cung cấp";
             return View("Edit");
         }*/

        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin Nhà cung cấp";
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            ViewBag.Title = data.SupplierID == 0 ? "Bổ sung nhà cung cấp" : "Cập nhật thông tin nhà cung cấp";

            //TODO: Kiểm tra dữ liệu đầu vào có hợp lệ hay không ?
            //Sử dụng ModelState để kiểm soát lỗi và thông báo lỗi
            if (string.IsNullOrWhiteSpace(data.SupplierName))
                ModelState.AddModelError(nameof(data.SupplierName), "Vui lòng nhập tên nhà cung cấp");

           if (string.IsNullOrWhiteSpace(data.Email))
                ModelState.AddModelError(nameof(data.Email), "Hãy cho biết email của nhà cung cấp");
/*            else if (!(await PartnerDataService.ValidateCustomerEmailAsync(data.Email, data.SupplierID)))
                ModelState.AddModelError(nameof(data.Email), "Email này đã tồn tại");*/

            if (string.IsNullOrWhiteSpace(data.Province))
                ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn Tỉnh/Thành");

            //Điều chỉnh dữ liệu theo logic/qui ước của hệ thống
            if (string.IsNullOrEmpty(data.ContactName)) data.ContactName = "";
            if (string.IsNullOrEmpty(data.Phone)) data.Phone = "";
            if (string.IsNullOrEmpty(data.Address)) data.Address = "";

            //Nếu có lỗi thì thông báo cho người dùng qua View
            if (!ModelState.IsValid)
            {
                return View("Edit", data);
            }
            //Lưu dữ liệu vào CSDL
            if (data.SupplierID == 0)
            {
                await PartnerDataService.AddSupplierAsync(data);
            }
            else
            {
                await PartnerDataService.UpdateSupplierAsync(data);
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                // Gọi xuống Business Layer để xóa thật trong DB
                await PartnerDataService.DeleteSupplierAsync(id);

                // Sau khi xóa xong, phải quay về trang danh sách (Index)
                return RedirectToAction("Index");
            }

            // Nếu chỉ là mở trang để xem xác nhận (GET)
            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
    }
}
