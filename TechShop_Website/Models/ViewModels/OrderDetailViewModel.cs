using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;


namespace TechShop_Website.Models.ViewModels
{
    public class OrderDetailViewModel
    {
        public int OrderId { get; set; }
        public string OrderNo { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public bool IsCancel { get; set; }
        public CustomerViewModel Customer { get; set; }
        public PaymentViewModel Payment { get; set; }
        public CouponViewModel Coupon { get; set; }
        public List<OrderItemViewModel> OrderItems { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotal { get; set; }
    }
}