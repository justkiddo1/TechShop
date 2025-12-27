using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Warehouse")]
    public class Warehouse
    {
        [Key]
        [Column("Warehouse_id")]
        public int WarehouseId { get; set; }

        [Required]
        [Column("UpdateDate")]
        [Display(Name = "Ngày cập nhật")]
        public DateTime UpdateDate { get; set; }

        [Required]
        [StringLength(100)]
        [Column("UpdateBy")]
        [Display(Name = "Người cập nhật")]
        public string UpdateBy { get; set; }

        // Foreign Keys
        [Required]
        [Column("User_id")]
        [Display(Name = "Người quản lý")]
        public int UserId { get; set; }

        [Required]
        [Column("Product_id")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [Column("Quantity")]
        [Display(Name = "Số lượng trong kho")]
        public int? Quantity { get; set; }

        [StringLength(200)]
        [Column("Location")]
        [Display(Name = "Vị trí kho")]
        public string Location { get; set; }

        [StringLength(500)]
        [Column("Notes")]
        [Display(Name = "Ghi chú")]
        public string Notes { get; set; }

        [Column("CreatedDate")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        public Warehouse()
        {
            CreatedDate = DateTime.Now;
            UpdateDate = DateTime.Now;
            Quantity = 0;
        }
    }
}