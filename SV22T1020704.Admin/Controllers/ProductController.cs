//using Microsoft.AspNetCore.Mvc;
//using SV22T1020704.Models;

//namespace SV22T1020704.Admin.Controllers
//{
//    public class ProductController : Controller
//    {
//        public IActionResult Index() => View();
//        public IActionResult Create() => View("Edit", new Product() { ProductID = 0 });
//        public IActionResult Edit(int id) => View(new Product() { ProductID = id });
//        public IActionResult Delete(int id) => View();

//        // Trang chi tiết mặt hàng (Hiển thị thông tin chung, ảnh, thuộc tính)
//        public IActionResult Detail(int id)
//        {
//            var data = new Product { ProductID = id, ProductName = "Trà sữa Trân châu" };
//            return View(data);
//        }

//        // Quản lý Ảnh (Action dùng cho Create/Edit/Delete Ảnh)
//        public IActionResult Photo(int id, string method, int photoId = 0)
//        {
//            ViewBag.ProductID = id;
//            switch (method)
//            {
//                case "add": return View("PhotoEdit", new ProductPhoto { ProductID = id });
//                case "edit": return View("PhotoEdit", new ProductPhoto { PhotoID = photoId });
//                case "delete": return View("ConfirmDeletePhoto");
//                default: return RedirectToAction("Detail", new { id });
//            }
//        }

//        // Quản lý Thuộc tính (Action tương tự như Ảnh)
//        public IActionResult Attribute(int id, string method, int attributeId = 0)
//        {
//            ViewBag.ProductID = id;
//            // Xử lý logic trả về View tương ứng...
//            return View();
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Catalog;

namespace SV22T1020704.Admin.Controllers
{

    public class ProductController : Controller
    {
        // 1. Danh sách mặt hàng (Tìm kiếm, lọc, phân trang)
        // Thêm hằng số để lưu Session
        private const string SEARCH_PRODUCT = "ProductSearch";
        private const int PAGESIZE = 20;

        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);
            if (input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = "",
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                };
            }
            return View(input);
        }

        public async Task<IActionResult> Search(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return View(result);
        }

        // 2. Tạo mới mặt hàng
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung mặt hàng";
            return View("Edit", new Product() { ProductID = 0 });
        }

        // 3. Chỉnh sửa mặt hàng
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật mặt hàng";

            // Lấy dữ liệu thật từ Database
            var data = await CatalogDataService.GetProductAsync(id);

            // Nếu không tìm thấy (id không tồn tại), quay về danh sách
            if (data == null)
                return RedirectToAction("Index");

            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> SaveData(Product data, IFormFile? uploadPhoto)
        {
            try
            {
                ViewBag.Title = data.ProductID == 0 ? "Bổ sung Mặt hàng" : "Cập nhật thông tin Mặt hàng";

                // Kiểm tra dữ liệu đầu vào
                if (string.IsNullOrWhiteSpace(data.ProductName))
                    ModelState.AddModelError(nameof(data.ProductName), "Vui lòng nhập tên mặt hàng");
                if (string.IsNullOrWhiteSpace(data.Unit))
                    ModelState.AddModelError(nameof(data.Unit), "Vui lòng nhập đơn vị tính");
                if (data.Price < 0)
                    ModelState.AddModelError(nameof(data.Price), "Giá không được âm");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // Xử lý upload ảnh đại diện
                if (uploadPhoto != null)
                {
                    // TODO: Kiểm tra định dạng và kích thước file ảnh nếu cần
                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(uploadPhoto.FileName)}";
                    var filePath = Path.Combine(ApplicationContext.WWWRootPath, "images/products", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await uploadPhoto.CopyToAsync(stream);
                    }
                    // TODO: Xóa ảnh cũ nếu có, tránh tồn đọng file trên server
                    data.Photo = fileName;
                }

                // Tiền xử lý dữ liệu
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";
                if (string.IsNullOrEmpty(data.ProductDescription)) data.ProductDescription = "";

                // Lưu vào database
                if (data.ProductID == 0)
                    await CatalogDataService.AddProductAsync(data);
                else
                    await CatalogDataService.UpdateProductAsync(data);

                ApplicationContext.SetSessionData(SEARCH_PRODUCT, new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = PAGESIZE,
                    SearchValue = data.ProductName,
                    CategoryID = 0,
                    SupplierID = 0,
                    MinPrice = 0,
                    MaxPrice = 0
                });
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // TODO: Ghi log lỗi
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Edit", data);
            }
        }


        // 4. Xóa mặt hàng
        public async Task<IActionResult> Delete(int id)
        {
            // 1. Nếu người dùng nhấn xác nhận xóa (POST)
            if (Request.Method == "POST")
            {
                await CatalogDataService.DeleteProductAsync(id);
                return RedirectToAction("Index");
            }

            // 2. Nếu chỉ là hiển thị trang xác nhận (GET)
            ViewBag.Title = "Xóa mặt hàng";

            // Lấy dữ liệu thật từ Database để hiển thị lên View
            var model = await CatalogDataService.GetProductAsync(id);

            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        // 5. Chi tiết mặt hàng (Hiển thị ListPhoto và ListAttributes bên trong)
        public IActionResult Detail(int id) => View(new Product() { ProductID = id });

        // 6. Quản lý Ảnh (Add/Edit/Delete Photo)
        public IActionResult Photo(int id, string method, int photoId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung ảnh cho mặt hàng";
                    return View("Photo", new ProductPhoto() { ProductID = id, PhotoID = 0 });
                case "edit":
                    ViewBag.Title = "Thay đổi ảnh của mặt hàng";
                    return View("Photo", new ProductPhoto() { ProductID = id, PhotoID = photoId });
                case "delete":
                    // Xử lý xóa và quay lại trang Detail
                    return RedirectToAction("Detail", new { id });
                default: return RedirectToAction("Edit");
            }
        }

        // 7. Quản lý Thuộc tính (Add/Edit/Delete Attribute)
        public IActionResult Attribute(int id, string method, int attributeId = 0)
        {
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung thuộc tính cho mặt hàng";
                    return View("Attribute", new ProductAttribute() { ProductID = id, AttributeID = 0 });
                case "edit":
                    ViewBag.Title = "Thay đổi thuộc tính của mặt hàng";
                    return View("Attribute", new ProductAttribute() { ProductID = id, AttributeID = attributeId });
                case "delete":
                    return RedirectToAction("Detail", new { id });
                default: return RedirectToAction("Edit");
            }
        }
    }
}