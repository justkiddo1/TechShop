using System;
using System.Linq;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.Entities;
using System.Data.Entity;
using System.Web.DynamicData;
using Microsoft.AspNet.Identity;
using System.Collections.Generic;

namespace TechShop_Website.Controllers.User
{
    public class CartController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Cart
        public ActionResult Index()
        {
            if (Session["LoggedInUser"] == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var user = Session["LoggedInUser"] as Models.Entities.User;

            var cartItems = db.Carts
                              .Include(c => c.Product)
                              .Where(c => c.User_id == user.User_id)
                              .ToList();

            return View(cartItems);
        }

        // POST: Cart/AddToCart
        [HttpPost]
        public JsonResult AddToCart(int productId, int quantity = 1)
        {
            try
            {
                if (Session["LoggedInUser"] == null)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập" });
                }

                var user = Session["LoggedInUser"] as Models.Entities.User;

                // Kiểm tra sản phẩm có tồn tại không
                var product = db.Products.FirstOrDefault(p => p.ProductId == productId);
                if (product == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không tồn tại" });
                }

                // Kiểm tra sản phẩm đã có trong cart chưa
                var existingCartItem = db.Carts
                                        .FirstOrDefault(c => c.User_id == user.User_id && c.Product_id == productId);

                if (existingCartItem != null)
                {
                    // Cập nhật số lượng
                    existingCartItem.Quantity += quantity;
                }
                else
                {
                    // Thêm mới
                    var newCartItem = new Models.Entities.Cart
                    {
                        User_id = user.User_id,
                        Product_id = productId,
                        Quantity = quantity
                    };
                    db.Carts.Add(newCartItem);
                }

                db.SaveChanges();

                // Trả về số lượng items mới
                var newTotalQuantity = db.Carts
                                       .Where(c => c.User_id == user.User_id)
                                       .Sum(c => (int?)c.Quantity) ?? 0;

                return Json(new { success = true, cartCount = newTotalQuantity });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        public JsonResult GetCartCount()
        {
            try
            {
                if (Session["LoggedInUser"] == null)
                {
                    return Json(0, JsonRequestBehavior.AllowGet);
                }

                var user = Session["LoggedInUser"] as Models.Entities.User;
                var totalQuantity = db.Carts
                                   .Where(c => c.User_id == user.User_id)
                                   .Sum(c => (int?)c.Quantity) ?? 0;

                return Json(totalQuantity, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(0, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Cart/RemoveFromCart
        [HttpPost]
        public JsonResult RemoveFromCart(int cartId)
        {
            try
            {
                var user = Session["LoggedInUser"] as Models.Entities.User;
                if (user == null)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập." });
                }

                var cartItem = db.Carts.FirstOrDefault(c => c.Cart_id == cartId && c.User_id == user.User_id);

                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không có trong giỏ hàng." });
                }

                db.Carts.Remove(cartItem);
                db.SaveChanges();

                return Json(new { success = true, message = "Sản phẩm đã được xóa khỏi giỏ hàng." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Cart/UpdateQuantity
        [HttpPost]
        public JsonResult UpdateQuantity(int cartId, int quantity)
        {
            try
            {
                var user = Session["LoggedInUser"] as Models.Entities.User;
                if (user == null)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập." });
                }

                if (quantity <= 0)
                {
                    return Json(new { success = false, message = "Số lượng phải lớn hơn 0." });
                }

                var cartItem = db.Carts.FirstOrDefault(c => c.Cart_id == cartId && c.User_id == user.User_id);

                if (cartItem == null)
                {
                    return Json(new { success = false, message = "Sản phẩm không có trong giỏ hàng." });
                }

                cartItem.Quantity = quantity;
                db.SaveChanges();

                return Json(new { success = true, message = "Cập nhật số lượng thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Cart/ClearCart
        [HttpPost]
        public JsonResult ClearCart()
        {
            try
            {
                var user = Session["LoggedInUser"] as Models.Entities.User;
                if (user == null)
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập." });
                }

                var cartItems = db.Carts.Where(c => c.User_id == user.User_id);
                db.Carts.RemoveRange(cartItems);
                db.SaveChanges();

                return Json(new { success = true, message = "Giỏ hàng đã được xóa sạch" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        [ChildActionOnly]
        public ActionResult CartSummary()
        {
            try
            {
                if (Session["LoggedInUser"] != null)
                {
                    var user = Session["LoggedInUser"] as Models.Entities.User;
                    var carts = db.Carts
                                  .Include(c => c.Product)
                                  .Where(c => c.User_id == user.User_id)
                                  .ToList();

                    return PartialView("_CartSummary", carts);
                }

                return PartialView("_CartSummary", new List<TechShop_Website.Models.Entities.Cart>());
            }
            catch
            {
                return PartialView("_CartSummary", new List<TechShop_Website.Models.Entities.Cart>());
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}