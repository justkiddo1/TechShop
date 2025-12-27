using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class ProductDetailViewModel
    {
        public Product Product { get; set; }
        public List<ReviewProduct> Reviews { get; set; }
        public Coupon Coupon { get; set; }
    }
}