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

