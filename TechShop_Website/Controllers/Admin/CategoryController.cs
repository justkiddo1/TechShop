using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models;
using TechShop_Website.Helper;
using TechShop_Website.Models.ViewModels;
using TechShop_Website.Models.Entities;
using System.Collections.Generic;

namespace TechShop_Website.Controllers
{
    public class CategoryController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        public ActionResult Category(int page = 1, int pageSize = 10)
        {
            try
            {
                var model = new CategoryFormModel();
                model.Form = new Category();

                // Lấy tổng số categories
                var totalCategories = db.Categories.Count();
                var totalPages = (int)Math.Ceiling((double)totalCategories / pageSize);

                // Lấy categories với phân trang
                var categories = db.Categories
                    .Include("Brand")
                    .OrderBy(c => c.CategoryId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList() ?? new List<Category>();

                model.List = categories;
                model.Brands = db.Brands?.ToList() ?? new List<Brand>();

                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalCategories;

                return View("~/Views/Admin/Category/Category.cshtml", model);
            }
            catch (Exception)
            {
                var safeModel = new CategoryFormModel();
                safeModel.Form = new Category();
                safeModel.List = new List<Category>();
                safeModel.Brands = new List<Brand>();
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 1;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = 0;
                return View("~/Views/Admin/Category/Category.cshtml", safeModel);
            }
        }

        // Action để lấy danh sách categories với phân trang (AJAX)
        [HttpGet]
        public ActionResult GetCategoryList(int page = 1, int pageSize = 10)
        {
            try
            {
                var totalCategories = db.Categories.Count();
                var totalPages = (int)Math.Ceiling((double)totalCategories / pageSize);

                var categories = db.Categories
                    .Include("Brand")
                    .OrderBy(c => c.CategoryId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var result = new
                {
                    categories = categories.Select(c => new {
                        id = c.CategoryId,
                        name = c.CategoryName,
                        brand = c.Brand?.Name ?? "N/A",
                        brandId = c.BrandId,
                        image = c.CategoryImageUrl ?? "",
                        status = c.IsActive,
                        createdDate = c.CreateDate.ToString("dd/MM/yyyy")
                    }).ToList(),
                    currentPage = page,
                    totalPages = totalPages,
                    totalItems = totalCategories,
                    pageSize = pageSize
                };

                return Json(result, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Không thể tải danh sách" }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddOrUpdate(CategoryFormModel model)
        {
            if (model?.Form == null)
            {
                return Json(new { success = false, message = "Dữ liệu không hợp lệ." });
            }

            var category = model.Form;

            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(category.CategoryName))
                {
                    return Json(new { success = false, message = "Tên danh mục không được để trống." });
                }

                if (category.BrandId == 0)
                {
                    return Json(new { success = false, message = "Vui lòng chọn thương hiệu." });
                }

                // Check duplicate name
                var existingCategory = db.Categories.FirstOrDefault(c =>
                    c.CategoryName.ToLower() == category.CategoryName.ToLower() &&
                    c.BrandId == category.BrandId &&
                    c.CategoryId != category.CategoryId);

                if (existingCategory != null)
                {
                    return Json(new { success = false, message = "Tên danh mục đã tồn tại trong thương hiệu này." });
                }

                string newImageUrl = null;

                // Process image upload
                if (category.ImageFile != null && category.ImageFile.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                    var fileExtension = Path.GetExtension(category.ImageFile.FileName)?.ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return Json(new { success = false, message = "Chỉ chấp nhận file ảnh (jpg, jpeg, png, gif)" });
                    }

                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string folderPath = Server.MapPath("~/Uploads/Categories/");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    string fullPath = Path.Combine(folderPath, fileName);
                    category.ImageFile.SaveAs(fullPath);
                    newImageUrl = "/Uploads/Categories/" + fileName;
                }

                bool isUpdate = category.CategoryId > 0;
                string successMessage;

                if (isUpdate)
                {
                    var existing = db.Categories.Find(category.CategoryId);
                    if (existing == null)
                    {
                        return Json(new { success = false, message = "Danh mục không tồn tại." });
                    }

                    existing.CategoryName = category.CategoryName;
                    existing.IsActive = category.IsActive;
                    existing.BrandId = category.BrandId;

                    if (!string.IsNullOrEmpty(newImageUrl))
                    {
                        // Delete old image if exists
                        if (!string.IsNullOrEmpty(existing.CategoryImageUrl))
                        {
                            string oldImagePath = Server.MapPath("~" + existing.CategoryImageUrl);
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }
                        existing.CategoryImageUrl = newImageUrl;
                    }

                    successMessage = "Cập nhật thành công!";
                }
                else
                {
                    category.CreateDate = DateTime.Now;
                    category.CategoryImageUrl = newImageUrl;
                    db.Categories.Add(category);
                    successMessage = "Thêm mới thành công!";
                }

                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = successMessage,
                    isUpdate = isUpdate,
                    reload = true // Để reload lại trang
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            try
            {
                var category = db.Categories.Find(id);
                if (category == null)
                    return Json(new { success = false, message = "Danh mục không tồn tại." });

                return Json(new
                {
                    success = true,
                    category = new
                    {
                        categoryId = category.CategoryId,
                        categoryName = category.CategoryName,
                        brandId = category.BrandId,
                        isActive = category.IsActive,
                        categoryImageUrl = category.CategoryImageUrl
                    }
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Không thể tải dữ liệu." }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var category = db.Categories.Find(id);
                if (category == null)
                {
                    return Json(new { success = false, message = "Danh mục không tồn tại." });
                }

                // Check if category has products
                if (db.Products.Any(p => p.CategoryId == id))
                {
                    return Json(new { success = false, message = "Không thể xóa vì có sản phẩm đang sử dụng." });
                }

                // Delete image if exists
                if (!string.IsNullOrEmpty(category.CategoryImageUrl))
                {
                    string imagePath = Server.MapPath("~" + category.CategoryImageUrl);
                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                db.Categories.Remove(category);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    message = "Xóa thành công!",
                    reload = true
                });
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra khi xóa." });
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}