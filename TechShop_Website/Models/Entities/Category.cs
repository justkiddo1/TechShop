using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Category")]
    public class Category
    {
        [Key]
        [Column("Category_id")]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Name")]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }

        [Column("CategoryImageUrl")]
        [Display(Name = "Hình ảnh danh mục")]
        public string CategoryImageUrl { get; set; }

        [Column("IsActive")]
        [Display(Name = "Trạng thái hoạt động")]
        public bool IsActive { get; set; }

        [Column("CreateDate")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreateDate { get; set; }

        // Foreign Key to Brand
        [Column("Brand_id")]
        [Display(Name = "Thương hiệu")]
        public int BrandId { get; set; }

        // Navigation Properties
        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

        public virtual ICollection<Product> Products { get; set; }

        [NotMapped]
        [Display(Name = "File hình ảnh")]
        public HttpPostedFileBase ImageFile { get; set; }

        public Category()
        {
            Products = new HashSet<Product>();
            CreateDate = DateTime.Now;
            IsActive = true;
        }
    }
}