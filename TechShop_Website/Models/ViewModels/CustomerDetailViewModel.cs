using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class CustomerDetailViewModel
    {
        public TechShop_Website.Models.Entities.User Customer { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public List<TechShop_Website.Models.Entities.Order> RecentOrders { get; set; }
    }
}