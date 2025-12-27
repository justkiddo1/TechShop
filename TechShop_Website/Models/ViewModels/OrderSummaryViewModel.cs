using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TechShop_Website.Models.ViewModels
{
    public class OrderSummaryViewModel
    {
        public int OrderId { get; set; }
        public string OrderNo { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
        public int ProductCount { get; set; }


        public OrderSummaryViewModel()
        {
            OrderNo = $"ORD-{DateTime.Now:yyyyMMdd}-{OrderId:000}";
        }
    }
}