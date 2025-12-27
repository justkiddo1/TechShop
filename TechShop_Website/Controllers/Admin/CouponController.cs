using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using TechShop_Website.Models.Entities;
using TechShop_Website.Data;

namespace TechShop_Website.Controllers
{
    public class CouponController : Controller
    {
        private TechShopDbContext db = new TechShopDbContext();

        // GET: Promotion
        public ActionResult Index()
        {
            ViewBag.Title = "Quản Lý Khuyến Mãi";
            return View();
        }

        // API: Get all promotions for DataTable
        [HttpGet]
        public JsonResult GetPromotions()
        {
            try
            {
                var promotions = db.Coupons.Select(c => new
                {
                    CouponId = c.CouponId,
                    CouponCode = c.CouponCode ?? "", // Đảm bảo không null
                    DiscountType = (int)c.DiscountType,
                    DiscountValue = c.DiscountValue,
                    MinimumOrderAmount = c.MinimumOrderAmount ?? 0,
                    UsageLimit = c.UsageLimit ?? 0,
                    UsedCount = c.UsedCount,
                    ExpiryDate = c.ExpiryDate,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate,
                    Status = c.ExpiryDate < DateTime.Now ? "Expired" :
                            (c.IsActive ? "Active" : "Inactive")
                }).OrderByDescending(c => c.CreatedDate).ToList();

                // Thêm log để debug
                System.Diagnostics.Debug.WriteLine($"Found {promotions.Count} promotions");

                return Json(new { success = true, data = promotions }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetPromotions: " + ex.ToString());
                return Json(new { success = false, message = "Lỗi khi tải dữ liệu: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get promotion statistics
        [HttpGet]
        public JsonResult GetStatistics()
        {
            try
            {
                var now = DateTime.Now;
                var stats = new
                {
                    Total = db.Coupons.Count(),
                    Active = db.Coupons.Count(c => c.IsActive && c.ExpiryDate > now),
                    Expired = db.Coupons.Count(c => c.ExpiryDate <= now),
                    Inactive = db.Coupons.Count(c => !c.IsActive && c.ExpiryDate > now)
                };

                return Json(new { success = true, data = stats }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Create new coupon
        public ActionResult Create()
        {
            ViewBag.Title = "Tạo Khuyến Mãi Mới";
            var model = new Coupon
            {
                IsActive = true,
                ExpiryDate = DateTime.Now.AddDays(30) 
            };
            return View("CreateEdit", model);
        }

        // POST: Create new promotion
        [HttpPost]
        public JsonResult Create(Coupon model)
        {
            try
            {
                // Remove validation for fields that might cause issues
                ModelState.Remove("CreatedDate");
                ModelState.Remove("UsedCount");

                if (ModelState.IsValid)
                {
                    // Check if coupon code already exists
                    if (db.Coupons.Any(c => c.CouponCode == model.CouponCode))
                    {
                        return Json(new { success = false, message = "Mã khuyến mãi đã tồn tại!" });
                    }

                    model.CreatedDate = DateTime.Now;
                    model.UsedCount = 0;

                    db.Coupons.Add(model);
                    db.SaveChanges();

                    return Json(new { success = true, message = "Tạo khuyến mãi thành công!" });
                }

                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(", ", errors) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // GET: Get promotion details for editing
        [HttpGet]
        public JsonResult GetPromotion(int id)
        {
            try
            {
                var promotion = db.Coupons.Find(id);
                if (promotion == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khuyến mãi!" }, JsonRequestBehavior.AllowGet);
                }

                var result = new
                {
                    CouponId = promotion.CouponId,
                    CouponCode = promotion.CouponCode,
                    DiscountType = (int)promotion.DiscountType,
                    DiscountValue = promotion.DiscountValue,
                    MinimumOrderAmount = promotion.MinimumOrderAmount,
                    UsageLimit = promotion.UsageLimit,
                    ExpiryDate = promotion.ExpiryDate.ToString("yyyy-MM-ddTHH:mm"),
                    IsActive = promotion.IsActive
                };

                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Edit existing coupon
        public ActionResult Edit(int id)
        {
            try
            {
                var coupon = db.Coupons.Find(id);
                if (coupon == null)
                {
                    TempData["Error"] = "Không tìm thấy khuyến mãi!";
                    return RedirectToAction("Index");
                }

                ViewBag.Title = "Chỉnh Sửa Khuyến Mãi";
                return View("CreateEdit", coupon);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return RedirectToAction("Index");
            }
        }


        // POST: Update promotion
        [HttpPost]
        public JsonResult Update(Coupon model)
        {
            try
            {
                ModelState.Remove("CreatedDate");
                ModelState.Remove("UsedCount");

                if (ModelState.IsValid)
                {
                    var existingPromotion = db.Coupons.Find(model.CouponId);
                    if (existingPromotion == null)
                    {
                        return Json(new { success = false, message = "Không tìm thấy khuyến mãi!" });
                    }

                    // Check if coupon code already exists (excluding current one)
                    if (db.Coupons.Any(c => c.CouponCode == model.CouponCode && c.CouponId != model.CouponId))
                    {
                        return Json(new { success = false, message = "Mã khuyến mãi đã tồn tại!" });
                    }

                    existingPromotion.CouponCode = model.CouponCode;
                    existingPromotion.DiscountType = model.DiscountType;
                    existingPromotion.DiscountValue = model.DiscountValue;
                    existingPromotion.MinimumOrderAmount = model.MinimumOrderAmount;
                    existingPromotion.UsageLimit = model.UsageLimit;
                    existingPromotion.ExpiryDate = model.ExpiryDate;
                    existingPromotion.IsActive = model.IsActive;

                    db.SaveChanges();

                    return Json(new { success = true, message = "Cập nhật khuyến mãi thành công!" });
                }

                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = string.Join(", ", errors) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // POST: Delete promotion
        [HttpPost]
        public JsonResult Delete(int id)
        {
            try
            {
                var promotion = db.Coupons.Find(id);
                if (promotion == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khuyến mãi!" });
                }

                // Check if promotion is being used in orders
                if (db.Orders.Any(o => o.CouponId == id))
                {
                    return Json(new { success = false, message = "Không thể xóa khuyến mãi đang được sử dụng!" });
                }

                db.Coupons.Remove(promotion);
                db.SaveChanges();

                return Json(new { success = true, message = "Xóa khuyến mãi thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // POST: Save coupon (both create and update)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Save(Coupon model)
        {
            try
            {
                // Remove validation for auto-generated fields
                ModelState.Remove("CreatedDate");
                ModelState.Remove("UsedCount");

                // Additional validation
                if (model.ExpiryDate <= DateTime.Now)
                {
                    ModelState.AddModelError("ExpiryDate", "Ngày hết hạn phải sau thời điểm hiện tại.");
                }

                if (model.DiscountType == TechShop_Website.Models.Entities.DiscountType.Percentage && model.DiscountValue > 100)
                {
                    ModelState.AddModelError("DiscountValue", "Giá trị phần trăm không được vượt quá 100.");
                }

                if (model.DiscountType == TechShop_Website.Models.Entities.DiscountType.Percentage && model.DiscountValue <= 0)
                {
                    ModelState.AddModelError("DiscountValue", "Giá trị giảm giá phải lớn hơn 0.");
                }

                if (ModelState.IsValid)
                {
                    bool isEdit = model.CouponId > 0;

                    if (isEdit)
                    {
                        // Update existing coupon
                        var existingCoupon = db.Coupons.Find(model.CouponId);
                        if (existingCoupon == null)
                        {
                            TempData["Error"] = "Không tìm thấy khuyến mãi!";
                            return View("CreateEdit", model);
                        }

                        // Check if coupon code already exists (excluding current one)
                        if (db.Coupons.Any(c => c.CouponCode == model.CouponCode && c.CouponId != model.CouponId))
                        {
                            ModelState.AddModelError("CouponCode", "Mã khuyến mãi đã tồn tại!");
                            return View("CreateEdit", model);
                        }

                        // Update properties
                        existingCoupon.CouponCode = model.CouponCode;
                        existingCoupon.DiscountType = model.DiscountType;
                        existingCoupon.DiscountValue = model.DiscountValue;
                        existingCoupon.MinimumOrderAmount = model.MinimumOrderAmount;
                        existingCoupon.UsageLimit = model.UsageLimit;
                        existingCoupon.ExpiryDate = model.ExpiryDate;
                        existingCoupon.IsActive = model.IsActive;

                        db.SaveChanges();
                        TempData["Success"] = "Cập nhật khuyến mãi thành công!";
                    }
                    else
                    {
                        // Create new coupon
                        if (db.Coupons.Any(c => c.CouponCode == model.CouponCode))
                        {
                            ModelState.AddModelError("CouponCode", "Mã khuyến mãi đã tồn tại!");
                            return View("CreateEdit", model);
                        }

                        model.CreatedDate = DateTime.Now;
                        model.UsedCount = 0;

                        db.Coupons.Add(model);
                        db.SaveChanges();
                        TempData["Success"] = "Tạo khuyến mãi thành công!";
                    }

                    return RedirectToAction("Index");
                }

                return View("CreateEdit", model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                return View("CreateEdit", model);
            }
        }

        // POST: Toggle promotion status
        [HttpPost]
        public JsonResult ToggleStatus(int id)
        {
            try
            {
                var promotion = db.Coupons.Find(id);
                if (promotion == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khuyến mãi!" });
                }

                promotion.IsActive = !promotion.IsActive;
                db.SaveChanges();

                string status = promotion.IsActive ? "kích hoạt" : "tạm dừng";
                return Json(new { success = true, message = $"Đã {status} khuyến mãi thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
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