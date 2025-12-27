using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.ViewModels;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models;
using System.Web.Security;
using System.Net.Mail;
using TechShop_Website.Helper;
using System.Net;
using Antlr.Runtime;
using System.Configuration;
using System.Web.DynamicData;

namespace TechShop_Website.Controllers
{
    public class HomeController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        public ActionResult Index()
        {
            return View("~/Views/Home/Index.cshtml");
        }

        public ActionResult CreateDropDownCategory()
        {
            var categories = db.Categories.ToList();

            ViewBag.Categories = new SelectList(categories, "CategoryId", "CategoryName");

            return View();
        }
    }
}
