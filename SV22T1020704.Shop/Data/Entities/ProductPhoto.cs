using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SV22T1020704.Shop.Data.Entities
{
    /// <summary>
    /// Ảnh của mặt hàng (Mapping với bảng ProductPhotos)
    /// </summary>
    [Table("ProductPhotos")]
    public class ProductPhoto
    {
        [Key]
        [Column("PhotoID")]
        public long PhotoId { get; set; }

        [Column("ProductID")]
        public int ProductId { get; set; }

        [Column("Photo")]
        [StringLength(200)]
        public string Photo { get; set; } = string.Empty;

        [Column("Description")]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Column("DisplayOrder")]
        public int DisplayOrder { get; set; }

        [Column("IsHidden")]
        public bool IsHidden { get; set; }

        // Navigation property
        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
