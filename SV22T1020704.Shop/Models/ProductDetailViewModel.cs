using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị chi tiết sản phẩm
    /// </summary>
    public class ProductDetailViewModel
    {
        public int ProductId { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Mô tả")]
        public string? ProductDescription { get; set; }

        [Display(Name = "Giá")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal Price { get; set; }

        [Display(Name = "Đơn vị tính")]
        public string Unit { get; set; } = string.Empty;

        [Display(Name = "Ảnh")]
        public string? Photo { get; set; }

        [Display(Name = "Đang bán")]
        public bool IsSelling { get; set; }

        [Display(Name = "Loại hàng")]
        public string CategoryName { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public List<SV22T1020704.Shop.Data.Entities.ProductPhoto> Photos { get; set; } = new List<SV22T1020704.Shop.Data.Entities.ProductPhoto>();

        public List<SV22T1020704.Shop.Data.Entities.ProductAttribute> Attributes { get; set; } = new List<SV22T1020704.Shop.Data.Entities.ProductAttribute>();
    }
}
