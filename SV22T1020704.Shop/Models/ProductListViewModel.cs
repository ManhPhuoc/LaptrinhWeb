using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị sản phẩm trong danh sách (trang chủ, trang danh mục)
    /// Định nghĩa các thuộc tính và dùng Data Annotation 
    /// </summary>
    public class ProductListViewModel
    {
        public int ProductId { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Giá")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal Price { get; set; }

        [Display(Name = "Ảnh")]
        public string? Photo { get; set; }

        [Display(Name = "Đơn vị tính")]
        public string Unit { get; set; } = string.Empty;

        [Display(Name = "Loại hàng")]
        public string CategoryName { get; set; } = string.Empty;

        public int CategoryId { get; set; }
    }
}
