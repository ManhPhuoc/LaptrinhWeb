using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị chi tiết một mặt hàng trong đơn hàng
    /// </summary>
    public class OrderDetailViewModel
    {
        public int OrderDetailId { get; set; }

        public int ProductId { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Ảnh")]
        public string? Photo { get; set; }

        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Display(Name = "Đơn giá")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Thành tiền = Quantity * UnitPrice
        /// </summary>
        [Display(Name = "Thành tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
