using Microsoft.AspNetCore.Mvc;
using SV22T1020704.BusinessLayers;
using SV22T1020704.Models.Catalog;
using SV22T1020704.Models.Sales;
using SV22T1020704.Models.Partner;
using System.Buffers;
using System.Net.WebSockets;
using System.Threading.Tasks;
namespace SV22T1020704.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến đơn hàng, bán hàng
    /// </summary>
  /*   [Authorize(WebUserRoles = $"{WebUserRoles.Sales},{}")]*/
    public class OrderController : Controller
    {
        private const string SEARCH_PRODUCT = "SearchProductToSale";
        #region Các chức năng tìm kiếm đơn hàng
        // 1. Giao diện danh sách đơn hàng và tìm kiếm
        /// <summary>
        /// Gaio diện nhập đầu vào tìm kiếm đơn hàng
        /// </summary>
        /// <returns></returns>
        private const string ORDER_SEARCH = "OrderSearch";
        private const int PAGE_SIZE = 20;

        /// <summary>
        /// Giao diện nhập đầu vào tìm kiếm đơn hàng
        /// </summary>
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<OrderSearchInput>(ORDER_SEARCH);
            if (input == null)
            {
                input = new OrderSearchInput()
                {
                    Page = 1,
                    PageSize = PAGE_SIZE,
                    SearchValue = "",
                    Status = 0, // Tất cả trạng thái
                    DateFrom = null,
                    DateTo = null
                };
            }
            return View(input);
        }



        // 2. Thực hiện tìm kiếm đơn hàng (Thường trả về PartialView)
        /// <summary>
        /// TÌm kiếm, hiển thị danh sách đơn hàng
        /// </summary>
        /// <param name="page"></param>
        /// <param name="searchValue"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        /// <summary>
        /// Tìm kiếm, hiển thị danh sách đơn hàng (Kết quả trả về cho AJAX)
        /// </summary>
        public async Task<IActionResult> Search(OrderSearchInput input)
        {
            input.PageSize = PAGE_SIZE;
            var result = await SalesDataService.ListOrdersAsync(input);

            // Lưu lại bộ lọc vào Session
            ApplicationContext.SetSessionData(ORDER_SEARCH, input);

            return View(result); // View này thường là Search.cshtml (Partial)
        }

        // 3. Giao diện lập đơn hàng mới (Trang chọn sản phẩm & khách hàng)
        /// <summary>
        /// Tạo đơn hàng
        /// </summary>
        /// <returns></returns>
        /// 
        #endregion

        public IActionResult Create()
        {
            var input = ApplicationContext.GetSessionData<ProductSearchInput>(SEARCH_PRODUCT);
            if(input == null)
            {
                input = new ProductSearchInput()
                {
                    Page = 1,
                    PageSize = 5,
                    CategoryID = 0,
                    SupplierID = 0,
                    MaxPrice = 0,
                    MinPrice = 0,
                    SearchValue = ""
                };
            }    
            return View(input);
        }
        /// <summary>
        /// Tìm mặt hàng cần bán
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public async Task<IActionResult> SearchProduct(ProductSearchInput input)
        {
            var result = await CatalogDataService.ListProductsAsync(input);
            ApplicationContext.SetSessionData(SEARCH_PRODUCT, input);
            return View(result);
        }

        public IActionResult ShowCart()
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            return View(cart);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCartItem(int productID, int quantity, decimal salePrice)
        {
            var product = await CatalogDataService.GetProductAsync(productID);
            if (product == null)
                return Json(new ApiResult(0,"Mặt hàng không tồn tại"));

            //TODO : Kiểm tra số lượng, giá bán

            var item = new OrderDetailViewInfo()
            {
                ProductID = productID,
                ProductName = product.ProductName,
                Unit = product.Unit,
                Photo = product.Photo ?? "nophoto.png",
                Quantity = quantity,
                SalePrice = salePrice
            };
            ShoppingCartHelper.AddItemToCart(item);
            return Json(new ApiResult(1, ""));
        }
        
        // 4. Xem chi tiết một đơn hàng (Thông tin vận chuyển + List OrderDetail)
        /// <summary>
        /// Xem chi tiết đơn hàng và xử lí đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        // 4. Xem chi tiết một đơn hàng (Thông tin vận chuyển + List OrderDetail)
        /// <summary>
        /// Xem chi tiết đơn hàng và xử lí đơn hàng
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<IActionResult> Detail(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        // ===== API CHO AJAX DETAIL =====
        public async Task<IActionResult> LoadOrderDetails(int id)
        {
            var details = await SalesDataService.ListDetailsAsync(id);
            return PartialView("_OrderDetails", details);
        }

        public async Task<IActionResult> SearchCustomers(string q = "")
        {
            var result = await PartnerDataService.ListCustomersAsync(new SV22T1020704.Models.Common.PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = q ?? "" });
            return Json(result.DataItems);
        }

        public async Task<IActionResult> GetAllShippers()
        {
            var result = await PartnerDataService.ListShippersAsync(new SV22T1020704.Models.Common.PaginationSearchInput { Page = 1, PageSize = 100, SearchValue = "" });
            return Json(result.DataItems);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderCustomer(int orderID, int customerID)
        {
            var order = await SalesDataService.GetOrderAsync(orderID);
            if (order == null) return Json(new ApiResult(0, "Đơn hàng không tồn tại"));

            order.CustomerID = customerID;
            await SalesDataService.UpdateOrderAsync(order);
            return Json(new ApiResult(1, ""));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomerFromModal([FromForm] Customer model)
        {
            try {
                if (string.IsNullOrWhiteSpace(model.CustomerName) || string.IsNullOrWhiteSpace(model.Email))
                    return Json(new ApiResult(0, "Tên và Email không được để trống."));
                
                int id = await PartnerDataService.AddCustomerAsync(model);
                model.CustomerID = id;
                return Json(new { code = 1, data = model });
            } catch (Exception ex) {
                return Json(new ApiResult(0, ex.Message));
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrderShipperDelivery(int orderID, int shipperID, string deliveryProvince, string deliveryAddress)
        {
            var order = await SalesDataService.GetOrderAsync(orderID);
            if (order == null) return Json(new ApiResult(0, "Đơn hàng không tồn tại"));

            order.ShipperID = shipperID == 0 ? null : shipperID;
            order.DeliveryProvince = deliveryProvince;
            order.DeliveryAddress = deliveryAddress;
            await SalesDataService.UpdateOrderAsync(order);
            return Json(new ApiResult(1, ""));
        }

        [HttpPost]
        public async Task<IActionResult> CreateShipperFromModal([FromForm] Shipper model)
        {
            try {
                if (string.IsNullOrWhiteSpace(model.ShipperName))
                    return Json(new ApiResult(0, "Tên không được để trống."));
                
                int id = await PartnerDataService.AddShipperAsync(model);
                model.ShipperID = id;
                return Json(new { code = 1, data = model });
            } catch (Exception ex) {
                return Json(new ApiResult(0, ex.Message));
            }
        }

        // --- NHÓM CHỨC NĂNG QUẢN LÝ GIỎ HÀNG (Dùng khi đang Create đơn hàng) ---

        // 5. Chỉnh sửa mặt hàng trong giỏ hàng tạm
        [HttpGet]
        public IActionResult EditCartItem(int productId = 0)
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            var item = cart.FirstOrDefault(m => m.ProductID == productId);
            if (item == null) return Content("Mặt hàng không tồn tại trong giỏ!");
            return View(item);
        }

        [HttpPost]
        public IActionResult EditCartItem(int productId, int quantity, decimal salePrice)
        {
            ShoppingCartHelper.UpdateCartItem(productId, quantity, salePrice);
            return Json(new ApiResult(1, ""));
        }

        // 6. Xóa một mặt hàng khỏi giỏ hàng tạm
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteCartItem(int id = 0, int productId = 0)
        {
            ShoppingCartHelper.RemoveItemFormCart(id != 0 ? id : productId);
            return Json(new ApiResult(1, ""));
        }

        // --- MỚI: Giảm số lượng mặt hàng trong giỏ hàng ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DecreaseCartItem(int productId)
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            var item = cart.FirstOrDefault(m => m.ProductID == productId);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                {
                    ShoppingCartHelper.RemoveItemFormCart(productId);
                }
                else
                {
                    // Cập nhật lại session (Helper đã đọc tham chiếu list nên chỉ cần Set lại)
                    ApplicationContext.SetSessionData("ShoppingCart", cart);
                }
            }
            return Json(new ApiResult(1, ""));
        }

        // 7. Xóa sạch giỏ hàng để làm lại từ đầu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ClearCart()
        {
            ShoppingCartHelper.ClearCart();
            return Json(new ApiResult(1, ""));
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(int customerID = 0, string province = "", string address = "")
        {
            var cart = ShoppingCartHelper.GetShoppingCart();
            if (cart.Count == 0) return Json(new ApiResult(0, "Giỏ hàng trống"));
            if (customerID == 0) return Json(new ApiResult(0, "Vui lòng chọn khách hàng"));

            var order = new Order {
                CustomerID = customerID,
                DeliveryProvince = province,
                DeliveryAddress = address,
                EmployeeID = int.Parse(User.GetUserData()?.UserId ?? "1")
            };

            int orderId = await SalesDataService.AddOrderAsync(order);
            foreach (var item in cart)
            {
                await SalesDataService.AddDetailAsync(new OrderDetail {
                    OrderID = orderId,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.SalePrice
                });
            }
            ShoppingCartHelper.ClearCart();
            return Json(new { code = 1, id = orderId });
        }


        // --- NHÓM CHỨC NĂNG THAY ĐỔI TRẠNG THÁI ĐƠN HÀNG [Accept/Shipping/Finish...] ---

        // 8. Duyệt đơn hàng (Chuyển từ Đơn hàng mới -> Đã xác nhận)
        [HttpGet]
        public async Task<IActionResult> Accept(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id, IFormCollection form)
        {
            int employeeId = int.Parse(User.GetUserData()?.UserId ?? "1");
            bool res = await SalesDataService.AcceptOrderAsync(id, employeeId);
            if (!res) TempData["ErrorMessage"] = "Không thể duyệt đơn này.";
            return RedirectToAction("Detail", new { id });
        }

        // 9. Xác nhận đang giao hàng (Cập nhật ShippedTime)
        [HttpGet]
        public async Task<IActionResult> Shipping(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");

            ViewBag.Shippers = PartnerDataService.ListShippersAsync(new SV22T1020704.Models.Common.PaginationSearchInput { Page = 1, PageSize = 1000 }).Result.DataItems;
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Shipping(int id, int shipperID)
        {
            bool res = await SalesDataService.ShipOrderAsync(id, shipperID);
            if (!res) TempData["ErrorMessage"] = "Không thể chuyển giao.";
            return RedirectToAction("Detail", new { id });
        }

        // 10. Xác nhận đã hoàn tất đơn hàng (Cập nhật FinishedTime)
        [HttpGet]
        public async Task<IActionResult> Finish(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Finish(int id, IFormCollection form)
        {
            bool res = await SalesDataService.CompleteOrderAsync(id);
            if (!res) TempData["ErrorMessage"] = "Lỗi hoàn tất đơn.";
            return RedirectToAction("Detail", new { id });
        }

        // 11. Từ chối đơn hàng (Khi thông tin không hợp lệ)
        [HttpGet]
        public async Task<IActionResult> Reject(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, IFormCollection form)
        {
            int employeeId = int.Parse(User.GetUserData()?.UserId ?? "1");
            bool res = await SalesDataService.RejectOrderAsync(id, employeeId);
            if (!res) TempData["ErrorMessage"] = "Lỗi từ chối đơn.";
            return RedirectToAction("Detail", new { id });
        }

        // 12. Hủy đơn hàng (Khách hàng yêu cầu hủy)
        [HttpGet]
        public async Task<IActionResult> Cancel(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id, IFormCollection form)
        {
            bool res = await SalesDataService.CancelOrderAsync(id);
            if (!res) TempData["ErrorMessage"] = "Lỗi hủy đơn.";
            return RedirectToAction("Detail", new { id });
        }

        // 13. Xóa đơn hàng
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await SalesDataService.GetOrderAsync(id);
            if (data == null) return RedirectToAction("Index");
            return View(data);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, IFormCollection form)
        {
            bool res = await SalesDataService.DeleteOrderAsync(id);
            if (!res) {
                TempData["ErrorMessage"] = "Đơn hàng đang ở trạng thái không thể xóa.";
                return RedirectToAction("Detail", new { id });
            }
            return RedirectToAction("Index");
        }
    }
}