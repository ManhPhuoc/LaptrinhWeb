using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel cho trang thanh toán (checkout)
    /// </summary>
    public class CheckoutViewModel
    {
        /// <summary>
        /// Tên người nhận
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận")]
        [StringLength(100)]
        [Display(Name = "Họ và tên")]
        public string ReceiverName { get; set; } = string.Empty;

        /// <summary>
        /// Số điện thoại người nhận
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
        [RegularExpression(@"^(0[3|5|7|8|9])+([0-9]{8})$", ErrorMessage = "Số điện thoại không hợp lệ")]
        [Display(Name = "Số điện thoại")]
        public string ReceiverPhone { get; set; } = string.Empty;

        /// <summary>
        /// Địa chỉ giao hàng
        /// </summary>
        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng")]
        [StringLength(200)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string DeliveryAddress { get; set; } = string.Empty;

        /// <summary>
        /// Tỉnh/Thành giao hàng
        /// </summary>
        [Required(ErrorMessage = "Vui lòng chọn Tỉnh/Thành")]
        [StringLength(100)]
        [Display(Name = "Tỉnh/Thành")]
        public string DeliveryProvince { get; set; } = string.Empty;

        /// <summary>
        /// Ghi chú đơn hàng (tùy chọn)
        /// </summary>
        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string? Notes { get; set; }

        /// <summary>
        /// Danh sách mặt hàng trong giỏ (hiển thị khi checkout)
        /// </summary>
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();

        /// <summary>
        /// Tổng tiền đơn hàng
        /// </summary>
        [Display(Name = "Tổng tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    }
}
