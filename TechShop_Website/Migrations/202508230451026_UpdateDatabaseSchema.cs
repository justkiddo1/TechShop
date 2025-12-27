namespace TechShop_Website.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDatabaseSchema : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Brand",
                c => new
                    {
                        Brand_Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 255),
                        Description = c.String(maxLength: 500),
                        CountryOfOrigin = c.String(maxLength: 100),
                        Website = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Brand_Id);
            
            CreateTable(
                "dbo.Product",
                c => new
                    {
                        Product_id = c.Int(nullable: false, identity: true),
                        ProductName = c.String(nullable: false, maxLength: 255),
                        Description = c.String(),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Quantity = c.Int(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        Last_modified_by = c.String(maxLength: 100),
                        Last_modified_at = c.DateTime(),
                        Category_id = c.Int(nullable: false),
                        Brand_id = c.Int(),
                    })
                .PrimaryKey(t => t.Product_id)
                .ForeignKey("dbo.Brand", t => t.Brand_id)
                .ForeignKey("dbo.Category", t => t.Category_id, cascadeDelete: true)
                .Index(t => t.Category_id)
                .Index(t => t.Brand_id);
            
            CreateTable(
                "dbo.Cart",
                c => new
                    {
                        Cart_id = c.Int(nullable: false, identity: true),
                        Quantity = c.Int(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        Product_id = c.Int(nullable: false),
                        User_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Cart_id)
                .ForeignKey("dbo.Product", t => t.Product_id)
                .ForeignKey("dbo.User", t => t.User_id, cascadeDelete: true)
                .Index(t => t.Product_id)
                .Index(t => t.User_id);
            
            CreateTable(
                "dbo.User",
                c => new
                    {
                        User_id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        UserName = c.String(nullable: false, maxLength: 50),
                        Mobile = c.String(nullable: false, maxLength: 11),
                        Email = c.String(nullable: false, maxLength: 100),
                        Address = c.String(maxLength: 500),
                        PostCode = c.String(maxLength: 20),
                        Password = c.String(nullable: false, maxLength: 100),
                        ImageUrl = c.String(maxLength: 255),
                        RoleId = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        IsEmailVerified = c.Boolean(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                        LastLoginDate = c.DateTime(),
                        PasswordResetToken = c.String(maxLength: 255),
                        ResetTokenExpiry = c.DateTime(),
                        EmailVerificationToken = c.String(maxLength: 255),
                        EmailTokenExpiry = c.DateTime(),
                    })
                .PrimaryKey(t => t.User_id)
                .ForeignKey("dbo.Role", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserName, unique: true)
                .Index(t => t.Email, unique: true)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.Order",
                c => new
                    {
                        Order_id = c.Int(nullable: false, identity: true),
                        OrderNo = c.String(nullable: false, maxLength: 50),
                        Quantity = c.Int(),
                        Status = c.String(nullable: false, maxLength: 50),
                        OrderDate = c.DateTime(nullable: false),
                        IsCancel = c.Boolean(nullable: false),
                        User_id = c.Int(nullable: false),
                        Payment_id = c.Int(),
                        Coupon_id = c.Int(),
                        Product_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Order_id)
                .ForeignKey("dbo.Coupon", t => t.Coupon_id)
                .ForeignKey("dbo.Payment", t => t.Payment_id)
                .ForeignKey("dbo.Product", t => t.Product_id)
                .ForeignKey("dbo.User", t => t.User_id, cascadeDelete: true)
                .Index(t => t.User_id)
                .Index(t => t.Payment_id)
                .Index(t => t.Coupon_id)
                .Index(t => t.Product_id);
            
            CreateTable(
                "dbo.Coupon",
                c => new
                    {
                        CouponId = c.Int(nullable: false, identity: true),
                        CouponCode = c.String(nullable: false, maxLength: 50),
                        DiscountType = c.Int(nullable: false),
                        DiscountValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MinimumOrderAmount = c.Decimal(precision: 18, scale: 2),
                        UsageLimit = c.Int(),
                        UsedCount = c.Int(nullable: false),
                        ExpiryDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CouponId)
                .Index(t => t.CouponCode, unique: true);
            
            CreateTable(
                "dbo.OrderDetail",
                c => new
                    {
                        OrderDetail_id = c.Int(nullable: false, identity: true),
                        Quantity = c.Int(),
                        CreatedDate = c.DateTime(nullable: false),
                        Discount = c.Decimal(precision: 18, scale: 2),
                        Total = c.Decimal(precision: 18, scale: 2),
                        Order_id = c.Int(nullable: false),
                        Product_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.OrderDetail_id)
                .ForeignKey("dbo.Order", t => t.Order_id, cascadeDelete: true)
                .ForeignKey("dbo.Product", t => t.Product_id)
                .Index(t => t.Order_id)
                .Index(t => t.Product_id);
            
            CreateTable(
                "dbo.Payment",
                c => new
                    {
                        Payment_id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        CardNo = c.String(maxLength: 20),
                        ExpiryDate = c.String(maxLength: 7),
                        CvvNo = c.Int(),
                        Address = c.String(maxLength: 500),
                        PaymentMode = c.String(nullable: false, maxLength: 50),
                        Order_id = c.Int(),
                        User_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Payment_id)
                .ForeignKey("dbo.Order", t => t.Order_id)
                .ForeignKey("dbo.User", t => t.User_id, cascadeDelete: true)
                .Index(t => t.Order_id)
                .Index(t => t.User_id);
            
            CreateTable(
                "dbo.ReviewProduct",
                c => new
                    {
                        Review_id = c.Int(nullable: false, identity: true),
                        Rating = c.Int(nullable: false),
                        Comment = c.String(maxLength: 1000),
                        ReviewImage = c.String(),
                        CreatedDate = c.DateTime(nullable: false),
                        Product_id = c.Int(nullable: false),
                        User_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Review_id)
                .ForeignKey("dbo.Product", t => t.Product_id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_id, cascadeDelete: true)
                .Index(t => t.Product_id)
                .Index(t => t.User_id);
            
            CreateTable(
                "dbo.Role",
                c => new
                    {
                        RoleId = c.Int(nullable: false),
                        RoleName = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.RoleId);
            
            CreateTable(
                "dbo.Category",
                c => new
                    {
                        Category_id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        CategoryImageUrl = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreateDate = c.DateTime(nullable: false),
                        Brand_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Category_id)
                .ForeignKey("dbo.Brand", t => t.Brand_id, cascadeDelete: true)
                .Index(t => t.Brand_id);
            
            CreateTable(
                "dbo.Warehouse",
                c => new
                    {
                        Warehouse_id = c.Int(nullable: false, identity: true),
                        UpdateDate = c.DateTime(nullable: false),
                        UpdateBy = c.String(nullable: false, maxLength: 100),
                        User_id = c.Int(nullable: false),
                        Product_id = c.Int(nullable: false),
                        Quantity = c.Int(),
                        Location = c.String(maxLength: 200),
                        Notes = c.String(maxLength: 500),
                        CreatedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Warehouse_id)
                .ForeignKey("dbo.Product", t => t.Product_id, cascadeDelete: true)
                .ForeignKey("dbo.User", t => t.User_id, cascadeDelete: true)
                .Index(t => t.User_id)
                .Index(t => t.Product_id);
            
            CreateTable(
                "dbo.ProductImage",
                c => new
                    {
                        Image_id = c.Int(nullable: false, identity: true),
                        ImageUrl = c.String(nullable: false, maxLength: 500),
                        DefaultImage = c.Boolean(),
                        Product_id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.Image_id)
                .ForeignKey("dbo.Product", t => t.Product_id, cascadeDelete: true)
                .Index(t => t.Product_id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ProductImage", "Product_id", "dbo.Product");
            DropForeignKey("dbo.Warehouse", "User_id", "dbo.User");
            DropForeignKey("dbo.Warehouse", "Product_id", "dbo.Product");
            DropForeignKey("dbo.Product", "Category_id", "dbo.Category");
            DropForeignKey("dbo.Category", "Brand_id", "dbo.Brand");
            DropForeignKey("dbo.Cart", "User_id", "dbo.User");
            DropForeignKey("dbo.User", "RoleId", "dbo.Role");
            DropForeignKey("dbo.ReviewProduct", "User_id", "dbo.User");
            DropForeignKey("dbo.ReviewProduct", "Product_id", "dbo.Product");
            DropForeignKey("dbo.Order", "User_id", "dbo.User");
            DropForeignKey("dbo.Order", "Product_id", "dbo.Product");
            DropForeignKey("dbo.Order", "Payment_id", "dbo.Payment");
            DropForeignKey("dbo.Payment", "User_id", "dbo.User");
            DropForeignKey("dbo.Payment", "Order_id", "dbo.Order");
            DropForeignKey("dbo.OrderDetail", "Product_id", "dbo.Product");
            DropForeignKey("dbo.OrderDetail", "Order_id", "dbo.Order");
            DropForeignKey("dbo.Order", "Coupon_id", "dbo.Coupon");
            DropForeignKey("dbo.Cart", "Product_id", "dbo.Product");
            DropForeignKey("dbo.Product", "Brand_id", "dbo.Brand");
            DropIndex("dbo.ProductImage", new[] { "Product_id" });
            DropIndex("dbo.Warehouse", new[] { "Product_id" });
            DropIndex("dbo.Warehouse", new[] { "User_id" });
            DropIndex("dbo.Category", new[] { "Brand_id" });
            DropIndex("dbo.ReviewProduct", new[] { "User_id" });
            DropIndex("dbo.ReviewProduct", new[] { "Product_id" });
            DropIndex("dbo.Payment", new[] { "User_id" });
            DropIndex("dbo.Payment", new[] { "Order_id" });
            DropIndex("dbo.OrderDetail", new[] { "Product_id" });
            DropIndex("dbo.OrderDetail", new[] { "Order_id" });
            DropIndex("dbo.Coupon", new[] { "CouponCode" });
            DropIndex("dbo.Order", new[] { "Product_id" });
            DropIndex("dbo.Order", new[] { "Coupon_id" });
            DropIndex("dbo.Order", new[] { "Payment_id" });
            DropIndex("dbo.Order", new[] { "User_id" });
            DropIndex("dbo.User", new[] { "RoleId" });
            DropIndex("dbo.User", new[] { "Email" });
            DropIndex("dbo.User", new[] { "UserName" });
            DropIndex("dbo.Cart", new[] { "User_id" });
            DropIndex("dbo.Cart", new[] { "Product_id" });
            DropIndex("dbo.Product", new[] { "Brand_id" });
            DropIndex("dbo.Product", new[] { "Category_id" });
            DropTable("dbo.ProductImage");
            DropTable("dbo.Warehouse");
            DropTable("dbo.Category");
            DropTable("dbo.Role");
            DropTable("dbo.ReviewProduct");
            DropTable("dbo.Payment");
            DropTable("dbo.OrderDetail");
            DropTable("dbo.Coupon");
            DropTable("dbo.Order");
            DropTable("dbo.User");
            DropTable("dbo.Cart");
            DropTable("dbo.Product");
            DropTable("dbo.Brand");
        }
    }
}
