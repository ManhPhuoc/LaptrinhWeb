using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Chi tiết đơn hàng (Mapping chính xác với bảng OrderDetails trong LiteCommerceDB)
    /// </summary>
    [Table("OrderDetails")]
    public class OrderDetail
    {
        [Column("OrderID")]
        public int OrderId { get; set; }

        [Column("ProductID")]
        public int ProductId { get; set; }

        [Column("Quantity")]
        public int Quantity { get; set; }

        /// <summary>
        /// Đơn giá bán (Ánh xạ với cột SalePrice trong DB)
        /// </summary>
        [Required]
        [Column("SalePrice", TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Tổng tiền = Quantity * SalePrice (không lưu vào DB)
        /// </summary>
        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice;

        // Navigation properties
        [ForeignKey(nameof(OrderId))]
        public virtual Order? Order { get; set; }

        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
