using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Giỏ hàng (Ánh xạ chuẩn với LiteCommerceDB)
    /// </summary>
    [Table("CartItems")]
    public class CartItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CartItemId { get; set; }

        /// <summary>
        /// ID Khách hàng (Kiểu int - Ánh xạ với CustomerID)
        /// </summary>
        [Required]
        [Column("CustomerID")]
        public int UserId { get; set; }

        [Column("ProductID")]
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; } = 1;

        [Display(Name = "Ngày thêm")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        // Navigation properties
        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
