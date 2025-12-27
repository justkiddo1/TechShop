using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace TechShop_Website.Models.Entities
{
    public enum DiscountType
    {
        [Display(Name ="Giảm giá theo phần trăm")]
        Percentage = 1,
        [Display(Name ="Giảm giá theo giá tiền")]
        FixedAmount = 2
    }

    public class Coupon
    {
        [Key]
        public int CouponId { get; set; }

        [Required]
        [StringLength(50)]
        [Index(IsUnique = true)]
        public string CouponCode { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; }

        [Required]
        
        public decimal DiscountValue { get; set; }

        
        public decimal? MinimumOrderAmount { get; set; }

        public int? UsageLimit { get; set; }

        public int UsedCount { get; set; } = 0;

        [Required]
        public DateTime ExpiryDate { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        
    }
}