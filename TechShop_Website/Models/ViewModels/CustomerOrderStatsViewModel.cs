using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class CustomerOrderStatsViewModel
    {
        public int OrderCount { get; set; }
        public decimal TotalSpent { get; set; }
    }
}