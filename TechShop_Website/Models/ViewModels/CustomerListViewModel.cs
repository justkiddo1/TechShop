using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TechShop_Website.Models.ViewModels
{
    public class CustomerListViewModel
    {
        public List<TechShop_Website.Models.Entities.User> Customers { get; set; }
        public Dictionary<int, CustomerOrderStatsViewModel> OrderStats { get; set; }
        public List<int> CustomersWithOrders { get; set; }
        public int TotalCustomers { get; set; }
        public int ActiveCustomers { get; set; }
        public int OrdersThisMonth { get; set; }
        public decimal RevenueThisMonth { get; set; }
    }
}