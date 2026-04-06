# GIẢI THÍCH CHI TIẾT TOÀN BỘ FILES TRONG DỰ ÁN SV22T1020704.SHOP

Tài liệu này đi sâu vào "mổ xẻ" ý nghĩa và chức năng của từng file code cụ thể trong phân hệ Shop (`SV22T1020704.Shop`).

---

## 1. FILE KHỞI ĐỘNG (ROOT)
### `Program.cs`
- **Vai trò:** Trái tim của ứng dụng, nơi cấu hình mọi thứ trước khi website khởi chạy.
- **Chi tiết:** Đọc chuỗi kết nối Database từ `appsettings.json`, nạp thư viện Entity Framework `AddDbContext`, cấu hình đăng ký tiêm phụ thuộc `AddScoped` cho các Services, bật tính năng `AddSession()` lưu giỏ hàng và `AddAuthentication()` để dùng Cookie đăng nhập. Cuối cùng thiết lập hệ thống định tuyến (Routing) cho Area Customer và URL mặc định.

---

## 2. THƯ MỤC `Controllers` & `Areas/Customer/Controllers`
Đóng vai trò là "Tổng đài viên", nhận Request từ URL và gọi Services dể trả về HTML.

### Thư mục ngoài: `Controllers/HomeController.cs`
- **Chức năng:** Xử lý trang chủ gốc (những trang không thuộc Area riêng biệt), trang Privacy, trang báo lỗi hệ thống Error. Lấy 4 sản phẩm đầu tiên thông qua `IProductService` đổ ra màn hình Home.

### Thư mục `Areas/Customer/Controllers/`:
Tất cả các Controller ở đây đều được gắn nhãn `[Area("Customer")]` để tránh đụng hàng với Admin.
- **`AccountController.cs`**: Quản lý khách hàng.
  - Chức năng Login: Nhận Email/Pass, dùng MD5 băm Password ra, gọi CSDL kiểm tra. Đúng thì gọi `HttpContext.SignInAsync` để phát Cookie.
  - Chức năng Register: Tạo `Customer` mới gán vào Database rồi đăng nhập luôn.
  - Chức năng Logout: Hủy Cookie và đẩy ra trang chủ.
- **`CartController.cs`**: Xử lý giỏ hàng.
  - Cung cấp các Endpoint nhận lệnh từ nút bấm: `AddToCart` (Thêm hàng), `UpdateCart` (Cập nhật số lượng), `RemoveFromCart` (Xóa món đồ), `ClearCart` (Xóa sạch). Toàn bộ đều gọi sang `CartService` chứ không đụng tới Database. Lệnh `Index` để hiển thị trang chi tiết rổ hàng.
- **`OrderController.cs`**: Xử lý thanh toán. **Tất cả các Action đều yêu cầu `[Authorize]`.**
  - Hàm `Checkout` (GET): Nạp giỏ hàng từ Session, hiển thị ra giao diện nhập thông tin địa chỉ giao.
  - Hàm `Checkout` (POST): Khách submit form thanh toán => Nhờ `OrderService` luân chuyển dữ liệu giỏ hàng ảo thành Bill thật dưới SQL Database.
  - Hàm `OrderHistory` & `OrderDetails`: Cho phép khách sau khi đăng nhập có thể xem lịch sử các đơn hàng họ đã mua.
- **`ProductController.cs`**: Hiển thị cửa hàng.
  - Hàm `Index`: Cung cấp trang tìm kiếm sản phẩm. Hỗ trợ đầy đủ tham số phân trang, tìm kiếm theo tên, danh mục (CategoryId) và lọc theo khoảng giá.
  - Hàm `Details`: Nhấn vào Sp để xem giao diện phóng to có miêu tả và hình ảnh bự.

---

## 3. THƯ MỤC `Services` (Dịch vụ hỗ trợ trực tiếp của Shop)
Đóng vai trò xử lý tính toán Logic và gọi DataLayers/Entity Framework. Tại sao không gọi mẹ Database từ Controller? Đi qua Service để code Controller gọn gàng và dễ viết Test.

- **`CartService.cs`**: (Cài đặt `ICartService`)
  - Chức năng: Đọc/Lưu chuỗi JSON vào **Session RAM**. Khi khách thêm món hàng `AddToCartAsync`, nó check xem Session có món đó chưa, có thì lấy CỘNG += Số lượng.
  - Khi cần vẽ giỏ hàng, hàm `GetCartAsync` sẽ lấy tập hợp ID từ Session, gửi câu Query vào DB để moi tên và giá gốc hiện tại ra (phòng hờ giá bị Sale thay đổi).
- **`OrderService.cs`**: (Cài đặt `IOrderService`)
  - Hàm `CreateOrderAsync`: Cực kỳ quan trọng. Lấy thông tin Address từ form Checkout, tạo bảng `Order`, sau đó Foreach qua Session Giỏ Hàng tạo N dòng dữ liệu lưu vào thẻ `OrderDetails` của SQL Server thông qua `_context.SaveChangesAsync()`. Đảm bảo dùng `Transaction` để hễ lỗi thì quay lùi Data (Rollback), không bị mất tiền nạp nhe nham.
  - Lấy lịch sử order: `GetOrdersByUserAsync`.
- **`ProductService.cs`**: (Cài đặt `IProductService`)
  - Dùng LINQ của Entity Framework gọi vào thẻ `_context.Products` để lấy danh sách xắp xếp phân trang. 

---

## 4. THƯ MỤC `Models` (Túi Đựng Dữ Liệu ViewModel)
Không phải bảng CSDL (`Data/Entities`), thư mục này chứa "ViewModel" chuyên dùng để mang dữ liệu phục vụ giao diện View cụ thể.

- **`AccountViewModels.cs`**: Tập hợp class `LoginViewModel` (chứa Email, Pass, RememberMe), `RegisterViewModel` (chứa Tên, SĐT, Email, Mật khẩu, Check mật khẩu lại). Đi kèm với Data Annotations như `[Required]`, `[EmailAddress]` báo màu đỏ trên giao diện khi khách gõ sai.
- **`CartItemViewModel.cs`**: Model cho 1 dòng báo giá trong Giỏ, có tên món, bức ảnh, số lượng và tổng cục tiền.
- **`CartViewModel.cs`**: Chứa tập hợp Mảng `List<CartItemViewModel>` để vẽ trọn vẹn 1 trang Giỏ tính tổng tiền cuối cùng.
- **`ProductListViewModel.cs`**: Mang theo List mặt hàng hiển thị kèm những Data phân trang như `Page`, `PageSize`, `TotalRows`.
- **`CheckoutViewModel.cs`**: Mẫu giấy chốt Bill. Khách cần điền `ReceiverName`, `ReceiverPhone`, `DeliveryAddress`. Có kẹp cả danh sách `Items` từ giỏ hàng Session để khách chốt đơn nhìn lại mình sắp thanh toán món gì. Khai báo các rule bắt buộc phải điền bằng `[Required]`.

---

## 5. THƯ MỤC `AppCodes`
Chứa các tiện ích dùng chung xuyên suốt cho Shop.

- **`CryptHelper.cs`**: Chứa duy nhất cái hàm dùng giải thuật MD5 băm chuỗi chữ thô "123456" thành dải kí tự khó đọc nhằm mục đích bảo mật dữ liệu trước khi so sánh CSDL.
- **`WebSecurityModels.cs`**: Định nghĩa cấu trúc cái "Giấy Thông Hành Cookie" của bạn.
  - Lớp `WebUserData`: Mang các thông tin cơ bản: UserId, Email, Photo, Roles. 
  - Hàm `CreatePrincipal()`: Đóng đai cái Lớp trên để tạo cái thẻ Nhãn (Claims) nạp vào Cookie hệ thống ASP.NET.
  - Hàm trợ giúp Extension `GetUserData`: Cho phép bất cứ file Controller hay View Razor nào cũng có thể rút ra nhanh chóng ID tài khoản của anh khách đang cầm điện thoại xem hàm bằng câu lệnh `User.GetUserData().UserId` (hỗ trợ trong `OrderController` bắt UserId gắn xuống Bill).
