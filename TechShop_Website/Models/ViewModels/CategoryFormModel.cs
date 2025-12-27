using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class CategoryFormModel
    {
        public TechShop_Website.Models.Entities.Category Form { get; set; }
        public List<TechShop_Website.Models.Entities.Category> List { get; set; }

        public List<Brand> Brands { get; set; }
    }
}