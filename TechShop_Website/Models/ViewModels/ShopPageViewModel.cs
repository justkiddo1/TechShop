using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Collections.Generic;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class ShopPageViewModel
    {
        public List<Category> Categories { get; set; }

        public List<Brand> Brands { get; set; }

        public List<Product> Products { get; set; }
    }

}