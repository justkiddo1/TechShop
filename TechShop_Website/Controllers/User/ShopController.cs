using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models.ViewModels;

namespace TechShop_Website.Controllers
{
    public class ShopController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Shop
        public ActionResult ShopPage()
        {
            var products = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ReviewProducts) // Thêm eager loading cho ReviewProducts để tránh lỗi
                .ToList();

            return View(products);
        }

        [ChildActionOnly]
        public ActionResult ShopMenu()
        {
            var viewModel = new ShopPageViewModel
            {
                Categories = db.Categories.ToList(),
                Brands = db.Brands.ToList()
            };
            return PartialView("_ShopMenuPartial", viewModel);
        }

        public ActionResult Detail(int id)
        {
            var product = db.Products.Include(p => p.ProductImages)
                .Include(p => p.ReviewProducts.Select(r => r.User))
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                // Thêm 'return' để dừng việc thực thi và trả về lỗi 404
                return HttpNotFound();
            }

            var coupon = db.Coupons.FirstOrDefault(c => c.IsActive && c.ExpiryDate >= DateTime.Now);

            var viewModel = new ProductDetailViewModel
            {
                Product = product,
                Reviews = product.ReviewProducts.ToList(),
                Coupon = coupon
            };
            return View(viewModel);
        }

        [ChildActionOnly]
        public ActionResult ProductCard(int id)
        {
            // Action này sẽ lấy thông tin chi tiết của một sản phẩm để render Partial View
            var product = db.Products.Include(p => p.ProductImages)
                .Include(p => p.ReviewProducts)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                return new EmptyResult(); // Trả về EmptyResult nếu không tìm thấy sản phẩm
            }

            return PartialView("_ProductCardPartial", product);
        }

        public ActionResult GetCategoriesByBrand(int brandId)
        {
            var categories = db.Categories.Where(c => c.BrandId == brandId).Select(c => new
            {
                id = c.CategoryId,
                name = c.CategoryName
            }).ToList();
            return Json(categories, JsonRequestBehavior.AllowGet);
        }
    }
}