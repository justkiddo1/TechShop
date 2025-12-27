using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Order")]
    public class Order
    {
        [Key]
        [Column("Order_id")]
        public int OrderId { get; set; }

        [Required]
        [StringLength(50)]
        [Column("OrderNo")]
        [Display(Name = "Số đơn hàng")]
        public string OrderNo { get; set; }

        [Column("Quantity")]
        [Display(Name = "Số lượng tổng")]
        public int? Quantity { get; set; }

        [Required]
        [StringLength(50)]
        [Column("Status")]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Column("OrderDate")]
        [Display(Name = "Ngày đặt hàng")]
        public DateTime OrderDate { get; set; }

        [Column("IsCancel")]
        [Display(Name = "Đã hủy")]
        public bool IsCancel { get; set; }

        // Foreign Keys
        [Column("User_id")]
        [Display(Name = "Người dùng")]
        public int UserId { get; set; }

        [Column("Payment_id")]
        [Display(Name = "Thanh toán")]
        public int? PaymentId { get; set; }

        [Column("Coupon_id")]
        [Display(Name = "Mã giảm giá")]
        public int? CouponId { get; set; }

        [Column("Product_id")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; }

        [ForeignKey("CouponId")]
        public virtual Coupon Coupon { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        // Collection of Order Details
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public Order()
        {
            IsCancel = false;
            OrderDate = DateTime.Now;
            Status = "Pending";
            OrderDetails = new HashSet<OrderDetail>();
        }
    }
}