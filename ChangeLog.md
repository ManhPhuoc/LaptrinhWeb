Trong file layout :
- @RenderBody() : Dat tai vi tri ma noi dung cua cac trang web se duoc "ghi" vao do
- @{
    await Html.RenderPartialAsyc("PartialView");
}
hoac :
- @await Html.PartialAsync("PartialView") : Dung de lay noi dung cua mot PartialView(phan code HTML duoc tach r o 1 file view) va "ghi/chen" vao mot vi tri nao do
-  @await RenderSectionAsync("SectionName", required: false)
Vi sao code script phai dat cuoi trang truoc body : De xu ly cac the html, truong hop xu ly het cac the o tren cung
Section nam o dau hay o cuoi gi cung duoc, mien chen dung vao vi tri 

Trong cac view co the su dung await Html.RenderPartialAsyc("PartialView"); va @await Html.PartialAsync("PartialView") 
Con trong RenderBody chi duoc su dung @RenderBody() va RenderSecsion

SQL
Domain : 
  + Data Dictionary
  + Partner : Supplier, Customer, Shipper
  + HR : Employee, 
  + Catalog : Category, Product, Product Attribyte, ProductPhoto
  + Sales : OrderStatus, Order, Order Detail
  Security : User Account
  Common
  
  
  KET QUA PHAN TRANG TRA VE PAGERESULT
  
  
  
  Interfaces : Dung de dinh nghia cac "giao dien" xu ly du lieu
  
  
  Tim kiem phan trang : Dau vao tim kiem , phan trang : Page, PageSize, SearchValue( nha cung cap, khach hang, shipper, employee)
  Lay thong tin cua 1 doi tuong dua vao id
  Bo sung 1 doi tuong vao CSDL
  Cap nhat 1 doi tuong trong CSDL
  Xoa 1 doi tuong ra khoi CSDL dua vao id
  
  
  
  Mat hang :
  Tim kiem, phan trang : Dau vao co thay doi
  Lay thong tin 1 mat hang
  Bo sung mat hang
  Cap nhat mat hang
  Xoa mat hang
  Kiem tra du lieu lien quan ?
  ttribute : List/ Get/Add/Update/Delete
  Photo : List/ Get/ Add/ Update/ Delete
    Kiem tra xem 1 doi tuong co du lieju lien quan hay khong
  
  - Khi action co tra du lieu ve cho View thi phai biet kieu du lieu tra ve la gi
  - Trong Viw(Tren cung), phai co chi thi khia bao kieu du lieu ma Action tra ve
      @Model Kieu_du_lieu
   - Trong View, du lieu ma Action tra ve luu trong thuoc tinh co ten la Model(Trong View thong qua thuoc tinh nay de lay du lieu)
  
  
  
  
  Cho cac lop sau :
  Pagtion
  Pageressult
  pageitem
  Category
  Cho interface IGenericRopository
  Lop BaseRepository
  
  Viet lop CategoryRepository ke thua BaseRepository va implement interface IGenericRepository
  
  
  Tuong tu viet SupplierRepository cho Supplier nhu sau : (code Supplier.cs)


  Muon gui du lieu len 


### QUY TRÌNH ĐĂNG NHẬP
- Người dùng cung cấp thông tin để kiểm tra xem có được phép vào hệ thống hay không ?
- Hệ thống kiểm tra, nếu hợp lệ thì cấp cho một Cookies(Giấy chứng nhận)
- Phía client xuất trình Cookie mỗi khi thực hiện các Request (kèm cookie trong header của lời gọi)
- Phía server dựa vài cookie để kiểm tra

2 THUẬT NGỮ :
- AUthentication
- Authorization : dùng để kiểm tra quyền truy cập (xác thực & phân quyền) trước khi cho user vào controller hoặc action.


- CryptHelper(MD5) : lớp dùng để mã hóa chuỗi,Hàm HashMD5 sẽ chuyển chuỗi đầu vào thành mảng byte, sau đó dùng MD5 để tạo hash 128-bit.
Kết quả được chuyển sang dạng chuỗi hex để dễ lưu trữ.
- WebSecurityModels : Đoạn code này dùng để quản lý thông tin người dùng sau khi đăng nhập bằng Cookie Authentication.
Nó chuyển thông tin user thành Claims, sau đó tạo ClaimsPrincipal để ASP.NET lưu vào cookie.
Khi cần, hệ thống có thể đọc lại thông tin user từ cookie thông qua extension method GetUserData.


### BỘ CÂU HỎI VÀ TRẢ LỜI: LUỒNG GIAO DIỆN SHOP

**1. Luồng Khởi tạo & Hiển thị Sản phẩm**
- **1.1: Khi gõ URL `localhost:5071/Customer/Product`, file nào chạy?**
  *Trả lời:* Routing sẽ điều hướng Request vào hàm `Index()` của `ProductController` (nằm trong thư mục `Areas/Customer/Controllers`). Tại đây, Controller sẽ gọi phương thức từ `IProductService` để truy vấn CSDL lấy danh sách sản phẩm, đóng gói thành `ProductListViewModel` và đưa sang file `.cshtml` tương ứng để render HTML.
- **1.2: Phân trang (Paginate) hoạt động ra sao khi qua trang 2?**
  *Trả lời:* Khi bấm "Trang 2", URL sẽ kèm theo tham số (Query String) như `?page=2`. `ProductController` hứng tham số này, truyền vào hàm tìm kiếm. Ở Database, câu truy vấn sẽ sử dụng các lệnh như `SKIP(20).TAKE(20)` (offset/fetch) để nhặt đúng khoảng dữ liệu ở trang 2 đưa về.
- **1.3: Tại sao dùng `IProductService ` thay vì gọi trực tiếp `ApplicationDbContext` (DB) ở Controller?**
  *Trả lời:* Để đảm bảo nguyên lý "Separation of Concerns" (Phân tách mối quan tâm). Controller chỉ lo đón request và chuyển tiếp view. Service lo việc tính toán các quy định nghiệp vụ và giao tiếp với DB. Cách chia này giúp mã gọn gàng, tái sử dụng dễ dàng và thuận tiện cho việc viết Test độc lập (Unit Test).

**2. Luồng Giỏ hàng (Session)**
- **2.1: Nhấn thêm 10 mặt hàng, dữ liệu lưu ở đâu? Tại sao tải lại trang không mất?**
  *Trả lời:* Dữ liệu được lưu ở **Session RAM** của Server. Trình duyệt của khách sẽ giữ một Session Cookie chứa một chuỗi ID ngẫu nhiên. Khi tải lại trang trình duyệt đưa cái ID đó lên, Server lôi kho RAM ra đối chiếu ngẫu nhiên là biết dữ liệu giỏ hàng vừa nãy. Do Session lưu ở trên máy chủ, tải lại phía máy khách (F5) không tác động đến dữ liệu.
- **2.2: Tại sao lưu giỏ hàng vào Session thay vì Database?**
  *Trả lời:* Nhấn "Thêm vào giỏ" chỉ là một thao tác nháp. Lưu vào Session RAM hoạt động cực kỳ nhanh, và đặc biệt tránh tạo ra các dòng dữ liệu dư thừa rác rưởi trong Database (nếu khách hàng thoát trang bỏ đi, không chịu đặt Mua).
- **2.3: Đóng trình duyệt có mất giỏ hàng không? Cấu hình ở đâu?**
  *Trả lời:* Tắt trình duyệt (End Session) thường sẽ mất giỏ hàng. Ngoài ra, tuổi thọ của Session được cài tại `Program.cs` bởi cấu hình `options.IdleTimeout = TimeSpan.FromHours(2);`. Nếu khách hàng để treo máy tính 2 tiếng, Server cũng tự quét bay cái giỏ hàng ảo này ra khỏi RAM.

**3. Luồng Xác thực User (Authentication)**
- **3.1: Ở trang Checkout, làm sao hệ thống biết khách chưa đăng nhập để ép về trang Login?**
  *Trả lời:* Là nhờ có thẻ Attribute `[Authorize]` đặt trên đầu các hàm trong `OrderController`. Middleware bảo mật của quy trình hệ thống sẽ chặn tất cả yêu cầu chạy vô Action này để rà Cookie. Nếu không có Cookie chứng thực xịn nộp lên, nó sẽ từ chối ("đá văng") Request qua lệnh Redirect sang trang Login.
- **3.2: Tại sao mật khẩu phải được băm qua `CryptHelper.cs` (MD5)?**
  *Trả lời:* Là bắt buộc để bảo mật nếu Database rò rỉ. Nếu Hacker có vào trộm CSDL thì chỉ thấy một mớ ký tự Hex vô nghĩa chứ không mò được mật khẩu thật là "123456" của khách hàng.
- **3.3: Vai trò của đối tượng `ClaimsPrincipal` và `WebUserData` là gì?**
  *Trả lời:* Chuyên để gom đóng gói Data lúc phát thẻ Cookie. Sau khi AccountController đăng nhập thành thạo, các dữ liệu (ID, Tên, Mail...) được bỏ vào `WebUserData`. Từ đó, nó sẽ đúc ra chuỗi Claims cho hệ thống ASP.NET mã hóa nhồi xuống Cookie một cách gọn gàng thống nhất toàn bộ App.

**4. Luồng Chốt Đơn hàng (Checkout & Database Transaction)**
- **4.1: Nhấn xác nhận Submit form Checkout, dữ liệu mang theo nằm ở Model gì?**
  *Trả lời:* Khi POST, nó sẽ nhét các dòng Tên người nhận, Số điện thoại và Địa điểm nhận hàng vào một cái túi là `CheckoutViewModel` rồi quăng vào Argument `model` của hàm POST `Checkout()` trong OrderController. 
- **4.2: Khi gọi vào `OrderService`, thao tác này đụng vô các bảng cứng nào?**
  *Trả lời:* Nó ghi đè xuống Database cứng: sinh ra 1 Record chung trong bảng `Orders` (Lấy OrderId) rồi ForLoop tiếp tục rải các Record nhỏ xuống bảng `OrderDetails`.
- **4.3: Transaction sinh ra giải quyết vấn đề gì?**
  *Trả lời:* Lệnh Insert ảnh hưởng sang nhiều Tables liên tiếp. Nếu Insert `Orders` thành công, máy ngắt kết nối không điền được dòng bên bảng `OrderDetails` thì đơn hàng bị rỗng hóa lố bịch. Lệnh Transaction (Rollback) làm cái lưới gánh. Đặt "All or Nothing" (Ghi hết 100% tất cả Table thành công thì mởi chốt Commit, nếu không hủy bỏ lùi sạch về cũ) giúp Data không bị lỗi nửa vời.