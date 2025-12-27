using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class BrandFormModel
    {
        public Brand Form { get; set; }
        public IEnumerable<Brand> List { get; set; }
    }
}