using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("ProductImage")]
    public class ProductImages
    {
        [Key]
        [Column("Image_id")]
        public int ImageId { get; set; }

        [Required]
        [StringLength(500)]
        [Column("ImageUrl")]
        [Display(Name = "Đường dẫn hình ảnh")]
        public string ImageUrl { get; set; }

        [Column("DefaultImage")]
        [Display(Name = "Hình ảnh mặc định")]
        public bool? DefaultImage { get; set; }

        // Foreign Key
        [Required]
        [Column("Product_id")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        // Navigation Property
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [NotMapped]
        [Display(Name = "File hình ảnh")]
        public HttpPostedFileBase ImageFile { get; set; }

        public ProductImages()
        {
            DefaultImage = false;
        }
    }
}