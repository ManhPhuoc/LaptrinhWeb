using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị một mặt hàng trong giỏ hàng
    /// </summary>
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }

        public int ProductId { get; set; }

        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = string.Empty;

        [Display(Name = "Ảnh")]
        public string? Photo { get; set; }

        [Display(Name = "Đơn giá")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải >= 1")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } = 1;

        /// <summary>
        /// Thành tiền = Price * Quantity
        /// </summary>
        [Display(Name = "Thành tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal TotalPrice => Price * Quantity;
    }
}
