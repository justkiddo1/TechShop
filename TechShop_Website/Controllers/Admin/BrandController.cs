using System;
using System.Linq;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models.ViewModels;
using TechShop_Website.Helper;

namespace TechShop_Website.Controllers.Admin
{
    public class BrandController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Brand (renamed from Brand to Index for consistency)
        public ActionResult Index()
        {
            var model = new BrandFormModel
            {
                Form = new Brand(),
                List = db.Brands.ToList()
            };
            return View("~/Views/Admin/Brand/Brand.cshtml", model);
        }

        // Keep Brand action for backward compatibility
        public ActionResult Brand()
        {
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddOrUpdate(BrandFormModel model)
        {
            var brand = model.Form;
            if (!ModelState.IsValid)
            {
                model.List = db.Brands.ToList();
                TempData["Message"] = new AlertMessage { Type = "error", Text = "Dữ liệu không hợp lệ." };
                return View("~/Views/Admin/Brand/Brand.cshtml", model);
            }

            try
            {
                if (brand.Brand_Id > 0)
                {
                    // Update existing brand
                    var existing = db.Brands.Find(brand.Brand_Id);
                    if (existing == null)
                    {
                        TempData["Message"] = new AlertMessage { Type = "error", Text = "Không tìm thấy thương hiệu." };
                        return RedirectToAction("Index");
                    }

                    existing.Name = brand.Name;
                    existing.Description = brand.Description;
                    existing.CountryOfOrigin = brand.CountryOfOrigin;
                    existing.Website = brand.Website;
                    db.SaveChanges();
                    TempData["Message"] = new AlertMessage { Type = "success", Text = "Cập nhật thương hiệu thành công!" };
                }
                else
                {
                    // Add new brand
                    db.Brands.Add(brand);
                    db.SaveChanges();
                    TempData["Message"] = new AlertMessage { Type = "success", Text = "Thêm thương hiệu thành công!" };
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Database error: " + ex.Message);
                model.List = db.Brands.ToList();
                TempData["Message"] = new AlertMessage { Type = "error", Text = "Có lỗi khi lưu dữ liệu: " + ex.Message };
                return View("~/Views/Admin/Brand/Brand.cshtml", model);
            }
        }

        // GET: Edit brand
        public ActionResult Edit(int id)
        {
            try
            {
                var brand = db.Brands.Find(id);
                if (brand == null)
                {
                    TempData["Message"] = new AlertMessage { Type = "error", Text = "Không tìm thấy thương hiệu." };
                    return RedirectToAction("Index");
                }

                var model = new BrandFormModel
                {
                    Form = brand,
                    List = db.Brands.ToList()
                };
                return View("~/Views/Admin/Brand/Brand.cshtml", model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading brand for edit: " + ex.Message);
                TempData["Message"] = new AlertMessage { Type = "error", Text = "Có lỗi khi tải dữ liệu." };
                return RedirectToAction("Index");
            }
        }

        // GET: Delete brand
        public ActionResult Delete(int id)
        {
            try
            {
                var brand = db.Brands.Find(id);
                if (brand == null)
                {
                    TempData["Message"] = new AlertMessage { Type = "error", Text = "Không tìm thấy thương hiệu." };
                    return RedirectToAction("Index");
                }

                db.Brands.Remove(brand);
                db.SaveChanges();
                TempData["Message"] = new AlertMessage { Type = "success", Text = "Xóa thương hiệu thành công!" };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi khi xóa brand: " + ex.Message);
                TempData["Message"] = new AlertMessage { Type = "error", Text = "Không thể xóa thương hiệu. Có thể thương hiệu đang được sử dụng." };
            }
            return RedirectToAction("Index");
        }

        // GET: Clear form
        public ActionResult Clear()
        {
            return RedirectToAction("Index");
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