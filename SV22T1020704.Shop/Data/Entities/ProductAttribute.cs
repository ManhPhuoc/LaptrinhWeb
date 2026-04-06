using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Thuộc tính của mặt hàng (Mapping với bảng ProductAttributes)
    /// </summary>
    [Table("ProductAttributes")]
    public class ProductAttribute
    {
        [Key]
        [Column("AttributeID")]
        public long AttributeId { get; set; }

        [Column("ProductID")]
        public int ProductId { get; set; }

        [Column("AttributeName")]
        [StringLength(200)]
        public string AttributeName { get; set; } = string.Empty;

        [Column("AttributeValue")]
        [StringLength(200)]
        public string AttributeValue { get; set; } = string.Empty;

        [Column("DisplayOrder")]
        public int DisplayOrder { get; set; }

        // Navigation property
        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
