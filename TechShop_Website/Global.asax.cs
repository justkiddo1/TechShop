using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using Unity;
using TechShop_Website.App_Start;
using System.Web.Optimization;
using Unity.Mvc5;
using TechShop_Website.Data;
using System.Security.Principal;

namespace TechShop_Website
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());
        }

        protected void Application_AuthenticateRequest(Object sender, EventArgs e)
        {
            if(HttpContext.Current.User != null && HttpContext.Current.User.Identity.IsAuthenticated)
            {
                string username = HttpContext.Current.User.Identity.Name;
                var db = new TechShopDbContext();
                var user = db.Users.FirstOrDefault(u => u.UserName == username);
                if(user != null)
                {
                    string[] roles = { user.RoleId.ToString() }; // "Admin" or "User"
                    HttpContext.Current.User = new System.Security.Principal.GenericPrincipal(
                    new System.Security.Principal.GenericIdentity(username), roles);
                }
            }
        }
    }
}
