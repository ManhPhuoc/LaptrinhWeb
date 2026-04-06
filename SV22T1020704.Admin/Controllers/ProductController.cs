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
using System.IO;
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
                    string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                    string adminPath = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);
                    
                    // Lưu vào Admin
                    using (var stream = new FileStream(adminPath, FileMode.Create))
                    {
                        uploadPhoto.CopyTo(stream);
                    }
                    data.Photo = fileName;

                    // Đồng bộ sang Shop
                    try {
                        string solutionDir = Path.GetFullPath(Path.Combine(ApplicationContext.WWWRootPath, "..", ".."));
                        string shopPath = Path.Combine(solutionDir, "SV22T1020704.Shop", "wwwroot", "images", "products", fileName);
                        string? shopDir = Path.GetDirectoryName(shopPath);
                        if (shopDir != null && Directory.Exists(shopDir)) {
                            System.IO.File.Copy(adminPath, shopPath, true);
                        }
                    } catch { /* Bỏ qua nếu không đồng bộ được */ }

                }

                // Tiền xử lý dữ liệu
                if (string.IsNullOrEmpty(data.Photo)) data.Photo = "nophoto.png";
                if (string.IsNullOrEmpty(data.ProductDescription)) data.ProductDescription = "";

                // Lưu vào database
                if (data.ProductID == 0)
                    await CatalogDataService.AddProductAsync(data);
                else
                    await CatalogDataService.UpdateProductAsync(data);

                TempData["Message"] = "Lưu dữ liệu mặt hàng thành công!";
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
                // Lấy danh sách ảnh để xóa file vật lý trước khi xóa mặt hàng trong DB
                var photos = await CatalogDataService.ListPhotosAsync(id);
                foreach (var photo in photos)
                {
                    if (!string.IsNullOrEmpty(photo.Photo) && photo.Photo != "nophoto.png")
                    {
                        DeletePhysicalPhoto(photo.Photo);
                    }
                }

                // Xóa ảnh đại diện của mặt hàng
                var product = await CatalogDataService.GetProductAsync(id);
                if (product != null && !string.IsNullOrEmpty(product.Photo) && product.Photo != "nophoto.png")
                {
                    DeletePhysicalPhoto(product.Photo);
                }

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
        public async Task<IActionResult> Detail(int id)
        {
            var model = await CatalogDataService.GetProductAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }

        // 6. Quản lý Ảnh (Add/Edit/Delete Photo)
        public async Task<IActionResult> Photo(int id, string method, [FromQuery(Name = "photoId")] long photoId = 0)
        {
            ViewBag.ProductID = id;
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung ảnh cho mặt hàng";
                    return View("Photo", new ProductPhoto() { ProductID = id, PhotoID = 0, DisplayOrder = 1 });
                case "edit":
                    ViewBag.Title = "Thay đổi ảnh của mặt hàng";
                    var photo = await CatalogDataService.GetPhotoAsync(photoId);
                    if (photo == null) return RedirectToAction("Edit", new { id });
                    return View("Photo", photo);
                case "delete":
                    var photoResult = await CatalogDataService.DeletePhotoAsync(photoId);
                    if (!photoResult)
                    {
                        TempData["Error"] = $"Lỗi: Không thể xóa ảnh có ID {photoId}.";
                    }
                    else
                    {
                        TempData["Message"] = "Đã xóa ảnh thành công!";
                    }
                    return RedirectToAction("Edit", new { id });
                default: 
                    return RedirectToAction("Edit", new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SavePhoto(ProductPhoto data, IFormFile? uploadPhoto)
        {
            try
            {
                if (uploadPhoto != null)
                {
                    string fileName = $"{DateTime.Now.Ticks}_{uploadPhoto.FileName}";
                    string adminPath = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);

                    // Lưu vào Admin
                    using (var stream = new FileStream(adminPath, FileMode.Create))
                    {
                        uploadPhoto.CopyTo(stream);
                    }
                    data.Photo = fileName;

                    // Đồng bộ sang Shop
                    try
                    {
                        string solutionDir = Path.GetFullPath(Path.Combine(ApplicationContext.WWWRootPath, "..", ".."));
                        string shopPath = Path.Combine(solutionDir, "SV22T1020704.Shop", "wwwroot", "images", "products", fileName);
                        string? shopDir = Path.GetDirectoryName(shopPath);
                        if (shopDir != null && Directory.Exists(shopDir))
                        {
                            System.IO.File.Copy(adminPath, shopPath, true);
                        }
                    }
                    catch { /* Bỏ qua nếu không đồng bộ được */ }

                }

                if (string.IsNullOrEmpty(data.Photo))
                {
                    ModelState.AddModelError(nameof(data.Photo), "Vui lòng chọn ảnh");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Title = data.PhotoID == 0 ? "Bổ sung ảnh" : "Thay đổi ảnh";
                    return View("Photo", data);
                }

                if (data.PhotoID == 0)
                    await CatalogDataService.AddPhotoAsync(data);
                else
                    await CatalogDataService.UpdatePhotoAsync(data);

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Photo", data);
            }
        }
        
        /// <summary>
        /// Xóa ảnh bằng AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeletePhoto(long photoId)
        {
            var photo = await CatalogDataService.GetPhotoAsync(photoId);
            if (photo != null && !string.IsNullOrEmpty(photo.Photo) && photo.Photo != "nophoto.png")
            {
                DeletePhysicalPhoto(photo.Photo);
            }

            var result = await CatalogDataService.DeletePhotoAsync(photoId);
            return Json(new { success = result });
        }

        /// <summary>
        /// Hàm hỗ trợ xóa file ảnh vật lý ở cả Admin và Shop
        /// </summary>
        private void DeletePhysicalPhoto(string fileName)
        {
            try
            {
                // Xóa ở Admin
                string adminPath = Path.Combine(ApplicationContext.WWWRootPath, "images", "products", fileName);
                if (System.IO.File.Exists(adminPath))
                {
                    System.IO.File.Delete(adminPath);
                }

                // Xóa ở Shop (nếu có)
                string solutionDir = Path.GetFullPath(Path.Combine(ApplicationContext.WWWRootPath, "..", ".."));
                string shopPath = Path.Combine(solutionDir, "SV22T1020704.Shop", "wwwroot", "images", "products", fileName);
                if (System.IO.File.Exists(shopPath))
                {
                    System.IO.File.Delete(shopPath);
                }
            }
            catch (Exception ex)
            {
                // Ghi log lỗi nếu cần, nhưng không làm gián đoạn luồng chính
                Console.WriteLine($"Error deleting file {fileName}: {ex.Message}");
            }
        }


        // 7. Quản lý Thuộc tính (Add/Edit/Delete Attribute)
        public async Task<IActionResult> Attribute(int id, string method, [FromQuery(Name = "attributeId")] long attributeId = 0)
        {
            ViewBag.ProductID = id;
            switch (method)
            {
                case "add":
                    ViewBag.Title = "Bổ sung thuộc tính cho mặt hàng";
                    return View("Attribute", new ProductAttribute() { ProductID = id, AttributeID = 0, DisplayOrder = 1 });
                case "edit":
                    ViewBag.Title = "Thay đổi thuộc tính của mặt hàng";
                    var attr = await CatalogDataService.GetAttributeAsync(attributeId);
                    if (attr == null) return RedirectToAction("Edit", new { id });
                    return View("Attribute", attr);
                case "delete":
                    var attrResult = await CatalogDataService.DeleteAttributeAsync(attributeId);
                    if (!attrResult)
                    {
                        TempData["Error"] = $"Lỗi: Không thể xóa thuộc tính có ID {attributeId}.";
                    }
                    else
                    {
                        TempData["Message"] = "Đã xóa thuộc tính thành công!";
                    }
                    return RedirectToAction("Edit", new { id });
                default:
                    return RedirectToAction("Edit", new { id });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveAttribute(ProductAttribute data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.AttributeName))
                    ModelState.AddModelError(nameof(data.AttributeName), "Tên thuộc tính không được để trống");
                if (string.IsNullOrWhiteSpace(data.AttributeValue))
                    ModelState.AddModelError(nameof(data.AttributeValue), "Giá trị thuộc tính không được để trống");

                if (!ModelState.IsValid)
                {
                    ViewBag.Title = data.AttributeID == 0 ? "Bổ sung thuộc tính" : "Thay đổi thuộc tính";
                    return View("Attribute", data);
                }

                if (data.AttributeID == 0)
                    await CatalogDataService.AddAttributeAsync(data);
                else
                    await CatalogDataService.UpdateAttributeAsync(data);

                return RedirectToAction("Edit", new { id = data.ProductID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View("Attribute", data);
            }
        }

        /// <summary>
        /// Xóa thuộc tính sản phẩm bằng AJAX
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> DeleteAttribute(long attributeId)

        {
            var result = await CatalogDataService.DeleteAttributeAsync(attributeId);
            return Json(new { success = result });
        }
    }
}