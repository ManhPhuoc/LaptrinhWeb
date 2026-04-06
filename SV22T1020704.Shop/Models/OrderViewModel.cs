using System.ComponentModel.DataAnnotations;

namespace SV22T1020704.Shop.Models
{
    /// <summary>
    /// ViewModel hiển thị đơn hàng (trang danh sách đơn / chi tiết đơn)
    /// </summary>
    public class OrderViewModel
    {
        public int OrderId { get; set; }

        [Display(Name = "Ngày đặt hàng")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}")]
        public DateTime OrderDate { get; set; }

        [Display(Name = "Địa chỉ giao hàng")]
        public string? DeliveryAddress { get; set; }

        [Display(Name = "Tỉnh/Thành")]
        public string? DeliveryProvince { get; set; }

        [Display(Name = "Trạng thái")]
        public int Status { get; set; }

        /// <summary>
        /// Tên hiển thị trạng thái (New, Accepted, Shipping, ...)
        /// </summary>
        [Display(Name = "Trạng thái")]
        public string StatusText
        {
            get
            {
                return Status switch
                {
                    1 => "Đơn mới",
                    2 => "Đã duyệt",
                    3 => "Đang giao",
                    4 => "Hoàn tất",
                    -1 => "Đã hủy",
                    -2 => "Bị từ chối",
                    _ => "Không xác định"
                };
            }
        }

        /// <summary>
        /// CSS class cho badge trạng thái
        /// </summary>
        public string StatusBadgeClass
        {
            get
            {
                return Status switch
                {
                    1 => "bg-info",
                    2 => "bg-primary",
                    3 => "bg-warning text-dark",
                    4 => "bg-success",
                    -1 => "bg-secondary",
                    -2 => "bg-danger",
                    _ => "bg-dark"
                };
            }
        }

        [Display(Name = "Tổng tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} đ")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Chi tiết đơn hàng (dùng khi xem chi tiết)
        /// </summary>
        public List<OrderDetailViewModel> OrderDetails { get; set; } = new List<OrderDetailViewModel>();
    }
}
