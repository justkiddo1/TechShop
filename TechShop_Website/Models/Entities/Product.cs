using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [Column("Product_id")]
        public int ProductId { get; set; }

        [Required]
        [StringLength(255)]
        [Column("ProductName")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Column("Description")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [Required]
        [Column("Price", TypeName = "decimal")]
        [Display(Name = "Giá")]
        public decimal Price { get; set; }

        [Required]
        [Column("Quantity")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Column("CreatedDate")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        [Column("Last_modified_by")]
        [StringLength(100)]
        [Display(Name = "Người sửa cuối")]
        public string LastModifiedBy { get; set; }

        [Column("Last_modified_at")]
        [Display(Name = "Ngày sửa cuối")]
        public DateTime? LastModifiedAt { get; set; }

        // Foreign Keys
        [Required]
        [Column("Category_id")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Column("Brand_id")]
        [Display(Name = "Thương hiệu")]
        public int? BrandId { get; set; }

        // Navigation Properties
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("BrandId")]
        public virtual Brand Brand { get; set; }

        // Collections - Navigation Properties theo ERD
        public virtual ICollection<Cart> Carts { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }
        public virtual ICollection<ReviewProduct> ReviewProducts { get; set; }
        public virtual ICollection<Warehouse> Warehouses { get; set; }

        public virtual ICollection<ProductImages> ProductImages { get; set; }


        public Product()
        {
            CreatedDate = DateTime.Now;
            Carts = new HashSet<Cart>();
            OrderDetails = new HashSet<OrderDetail>();
            ReviewProducts = new HashSet<ReviewProduct>();
            Warehouses = new HashSet<Warehouse>();
            ProductImages = new HashSet<ProductImages>();
        }
    }
}