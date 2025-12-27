using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Payment")]
    public class Payment
    {
        [Key]
        [Column("Payment_id")]
        public int PaymentId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("Name")]
        [Display(Name = "Tên chủ thẻ")]
        public string Name { get; set; }

        [StringLength(20)]
        [Column("CardNo")]
        [Display(Name = "Số thẻ")]
        public string CardNo { get; set; }

        [StringLength(7)]
        [Column("ExpiryDate")]
        [Display(Name = "Ngày hết hạn")]
        public string ExpiryDate { get; set; }

        [Column("CvvNo")]
        [Display(Name = "Mã CVV")]
        public int? CvvNo { get; set; }

        [StringLength(500)]
        [Column("Address")]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Required]
        [StringLength(50)]
        [Column("PaymentMode")]
        [Display(Name = "Phương thức thanh toán")]
        public string PaymentMode { get; set; }

        // Foreign Keys
        [Column("Order_id")]
        [Display(Name = "Đơn hàng")]
        public int? OrderId { get; set; }

        [Column("User_id")]
        [Display(Name = "Người dùng")]
        public int UserId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        public Payment()
        {
            PaymentMode = "Cash"; 
        }
    }
}