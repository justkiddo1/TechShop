using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("OrderDetail")]
    public class OrderDetail
    {
        [Key]
        [Column("OrderDetail_id")]
        public int OrderDetailId { get; set; }

        [Column("Quantity")]
        [Display(Name = "Số lượng")]
        public int? Quantity { get; set; }

        [Column("CreatedDate")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        [Column("Discount", TypeName = "decimal")]
        [Display(Name = "Giảm giá")]
        public decimal? Discount { get; set; }

        [Column("Total", TypeName = "decimal")]
        [Display(Name = "Tổng tiền")]
        public decimal? Total { get; set; }

        // Foreign Keys
        [Column("Order_id")]
        [Display(Name = "Đơn hàng")]
        public int OrderId { get; set; }

        [Column("Product_id")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        public OrderDetail()
        {
            CreatedDate = DateTime.Now;
        }
    }
}