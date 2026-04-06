using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị toàn bộ giỏ hàng
    /// </summary>
    public class CartViewModel
    {
        /// <summary>
        /// Danh sách các mặt hàng trong giỏ
        /// </summary>
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();

        /// <summary>
        /// Tổng số mặt hàng (loại) trong giỏ
        /// </summary>
        [Display(Name = "Số mặt hàng")]
        public int ItemCount => Items.Count;

        /// <summary>
        /// Tổng số lượng tất cả sản phẩm
        /// </summary>
        [Display(Name = "Tổng số lượng")]
        public int TotalQuantity => Items.Sum(i => i.Quantity);

        /// <summary>
        /// Tổng tiền toàn bộ giỏ hàng
        /// </summary>
        [Display(Name = "Tổng tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);
    }
}
