using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TechShop_Website.Controllers.User
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Profile()
        {
            return View();
        }

    }
}