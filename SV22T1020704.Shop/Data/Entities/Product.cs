using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Mặt hàng (Mapping chính xác với bảng Products)
    /// </summary>
    [Table("Products")]
    public class Product
    {
        [Key]
        [Column("ProductID")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(200)]
        [Column("ProductName")]
        public string ProductName { get; set; } = string.Empty;

        [Column("ProductDescription")]
        [StringLength(4000)]
        public string? ProductDescription { get; set; }

        [Column("SupplierID")]
        public int SupplierID { get; set; }

        [Column("CategoryID")]
        public int CategoryId { get; set; }

        [Column("Unit")]
        [StringLength(50)]
        public string Unit { get; set; } = string.Empty;

        [Column("Price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column("Photo")]
        [StringLength(500)]
        public string? Photo { get; set; }

        [Column("IsSelling")]
        public bool IsSelling { get; set; } = true;

        // Navigation properties
        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        public virtual ICollection<ProductPhoto> Photos { get; set; } = new List<ProductPhoto>();

        public virtual ICollection<ProductAttribute> Attributes { get; set; } = new List<ProductAttribute>();
    }
}
