using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Loại hàng (Mapping chuẩn với LiteCommerceDB)
    /// </summary>
    [Table("Categories")]
    public class Category
    {
        [Key]
        [Column("CategoryID")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("CategoryName")]
        public string CategoryName { get; set; } = string.Empty;

        [Column("Description")]
        [StringLength(500)]
        public string? Description { get; set; }

        // Navigation: 1 Category → N Products
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
