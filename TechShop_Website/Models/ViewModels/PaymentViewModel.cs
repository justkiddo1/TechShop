using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace TechShop_Website.Models.ViewModels
{
    public class PaymentViewModel
    {
        public string PaymentMode { get; set; }
        public string CardNo { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
    }
}