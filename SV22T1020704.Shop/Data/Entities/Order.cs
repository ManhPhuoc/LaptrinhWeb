using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Đơn hàng (Ánh xạ chuẩn với LiteCommerceDB)
    /// </summary>
    [Table("Orders")]
    public class Order
    {
        [Key]
        [Column("OrderID")]
        public int OrderId { get; set; }

        /// <summary>
        /// ID Khách hàng (Kiểu int - Ánh xạ với CustomerID)
        /// </summary>
        [Required]
        [Column("CustomerID")]
        public int UserId { get; set; }

        [Column("OrderTime")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column("DeliveryAddress")]
        [StringLength(200)]
        public string? DeliveryAddress { get; set; }

        [Column("DeliveryProvince")]
        [StringLength(100)]
        public string? DeliveryProvince { get; set; }

        [Column("Status")]
        public int Status { get; set; } = 1;

        public int? EmployeeID { get; set; }
        public DateTime? AcceptTime { get; set; }
        public int? ShipperID { get; set; }
        public DateTime? ShippedTime { get; set; }
        public DateTime? FinishedTime { get; set; }

        // Navigation properties
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // Thuộc tính tính toán (Không có trong DB)
        [NotMapped]
        public decimal TotalAmount => OrderDetails?.Sum(od => od.Quantity * od.UnitPrice) ?? 0;
    }
}
