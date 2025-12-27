namespace TechShop_Website.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using TechShop_Website.Models.Entities;
    using TechShop_Website.Data;

    internal sealed class Configuration : DbMigrationsConfiguration<TechShopDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false; 
        }

        protected override void Seed(TechShop_Website.Data.TechShopDbContext context)
        {
            // Seed Roles
            context.Roles.AddOrUpdate(
                r => r.RoleId,
                new Role { RoleId = UserRole.Admin, RoleName = "Admin" },
                new Role { RoleId = UserRole.User, RoleName = "User" },
                new Role { RoleId = UserRole.Employee, RoleName = "Employee" }
            );

            // Seed Admin User
            if (!context.Users.Any(u => u.UserName == "admin"))
            {
                var admin = new User
                {
                    Name = "Administrator",
                    UserName = "admin",
                    Email = "admin@techshop.com",
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin@1234"),   
                    RoleId = UserRole.Admin,
                    Mobile = "0000000000",
                    Address = "Head Office",
                    PostCode = "10000",
                    ImageUrl = null,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                context.Users.Add(admin);
            }

            context.SaveChanges();
        }

    }
}
