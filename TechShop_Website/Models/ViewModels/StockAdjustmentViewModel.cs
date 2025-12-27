using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;

namespace TechShop_Website.Models.ViewModels
{
    public class StockAdjustmentViewModel
    {
        [Required]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required]
        [Display(Name = "Người thực hiện")]
        public int UserId { get; set; }

        [Required]
        [Range(1,int.MaxValue, ErrorMessage = "Số lượng phải hơn 0")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "Loại điều chỉnh ")]
        public string AdjustmentType { get; set; }

        [StringLength(200)]
        [Display(Name = "Vị Trí Kho")]
        public string Location { get; set; }

        [StringLength(500)]
        [Display(Name = "Ghi chú")]
        public string Notes { get; set; }
    }
}