using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class UpdateUserRoleViewModel
    {
        public User UserToUpdate { get; set; }
        public List<User> AdminUsers { get; set; }

        public List<User> EmployeeUsers { get; set; }
        public List<User> GeneralUsers { get; set; }
        public List<UserRole> Roles { get; set; }
    }
}