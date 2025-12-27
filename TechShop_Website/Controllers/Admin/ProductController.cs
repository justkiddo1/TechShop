using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models.ViewModels;
using System.Data.Entity.Validation;

namespace TechShop_Website.Controllers.Admin
{
    //[Authorize(Roles = "Admin,Employee")]
    public class ProductController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Product
        public ActionResult Index(int page = 1, int pageSize = 10, string search = "", int? brandFilter = null)
        {
            try
            {
                var productsQuery = db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Include(p => p.ProductImages)
                    .AsQueryable();

                // Áp dụng filter
                if (!string.IsNullOrEmpty(search))
                {
                    productsQuery = productsQuery.Where(p =>
                        p.ProductName.Contains(search) ||
                        p.Description.Contains(search));
                }

                if (brandFilter.HasValue)
                {
                    productsQuery = productsQuery.Where(p => p.BrandId == brandFilter.Value);
                }

                // Tính toán phân trang
                var totalProducts = productsQuery.Count();
                var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

                // Load products với phân trang
                var products = productsQuery
                    .OrderBy(p => p.ProductId)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                var viewModel = new ProductViewModel
                {
                    Products = products,
                    Brands = db.Brands.ToList(),
                    Categories = new List<Category>(),
                    Form = new ProductFormModel { Quantity = 0 } // Set default quantity to 0
                };

                // Thông tin phân trang và filter
                ViewBag.CurrentPage = page;
                ViewBag.TotalPages = totalPages;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = totalProducts;
                ViewBag.Search = search;
                ViewBag.BrandFilter = brandFilter;

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                var safeModel = new ProductViewModel
                {
                    Products = new List<Product>(),
                    Brands = new List<Brand>(),
                    Categories = new List<Category>(),
                    Form = new ProductFormModel { Quantity = 0 }
                };
                ViewBag.CurrentPage = 1;
                ViewBag.TotalPages = 1;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalItems = 0;
                ViewBag.Search = "";
                ViewBag.BrandFilter = null;
                return View(safeModel);
            }
        }

        // GET: /Product/Edit/{id}
        public ActionResult Edit(int id)
        {
            var product = db.Products
                .Include(p => p.ProductImages)
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
            {
                TempData["Error"] = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index");
            }

            // Load tất cả products cho table (page 1)
            var allProducts = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .OrderBy(p => p.ProductId)
                .Take(10)
                .ToList();

            var viewModel = new ProductViewModel
            {
                Products = allProducts,
                Brands = db.Brands.ToList(),
                // FIX: Thêm điều kiện IsActive và kiểm tra BrandId
                Categories = product.BrandId.HasValue
                    ? db.Categories.Where(c => c.BrandId == product.BrandId.Value && c.IsActive).ToList()
                    : new List<Category>(),
                Form = new ProductFormModel
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Price = product.Price,
                    Quantity = product.Quantity,
                    CategoryId = product.CategoryId,
                    BrandId = product.BrandId,
                    Description = product.Description,
                    ExistingImages = product.ProductImages?.ToList() ?? new List<ProductImages>()
                }
            };

            // Debug: Log thông tin để kiểm tra
            System.Diagnostics.Debug.WriteLine($"Product BrandId: {product.BrandId}");
            System.Diagnostics.Debug.WriteLine($"Categories count: {viewModel.Categories.Count}");
            foreach (var cat in viewModel.Categories)
            {
                System.Diagnostics.Debug.WriteLine($"Category: {cat.CategoryName} (ID: {cat.CategoryId}, Active: {cat.IsActive})");
            }

            // Thông tin phân trang mặc định
            ViewBag.CurrentPage = 1;
            ViewBag.TotalPages = (int)Math.Ceiling((double)db.Products.Count() / 10);
            ViewBag.PageSize = 10;
            ViewBag.TotalItems = db.Products.Count();
            ViewBag.Search = "";
            ViewBag.BrandFilter = null;
            ViewBag.IsEditMode = true;

            return View("Index", viewModel);
        }

        // POST: /Product/AddOrUpdate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddOrUpdate(ProductViewModel model)
        {
            var form = model.Form;

            if (ModelState.IsValid)
            {
                try
                {
                    Product product;
                    bool isNewProduct = form.ProductId == 0;

                    if (isNewProduct)
                    {
                        product = new Product
                        {
                            ProductName = form.ProductName,
                            Price = form.Price,
                            Quantity = form.Quantity, // Now this can be set from form
                            CategoryId = form.CategoryId.GetValueOrDefault(),
                            BrandId = form.BrandId,
                            Description = form.Description,
                        };
                        db.Products.Add(product);
                        db.SaveChanges();
                    }
                    else
                    {
                        product = db.Products.Find(form.ProductId);
                        if (product == null)
                        {
                            TempData["Error"] = "Không tìm thấy sản phẩm.";
                            return RedirectToAction("Index");
                        }

                        product.ProductName = form.ProductName;
                        product.Price = form.Price;
                        product.Quantity = form.Quantity;
                        product.CategoryId = form.CategoryId.GetValueOrDefault();
                        product.BrandId = form.BrandId;
                        product.Description = form.Description;
                        product.LastModifiedAt = DateTime.Now;

                        db.Entry(product).State = EntityState.Modified;
                        db.SaveChanges();
                    }

                    // Xử lý ảnh nếu có upload
                    var imageFiles = Request.Files;
                    if (imageFiles != null && imageFiles.Count > 0)
                    {
                        var hasValidFiles = false;
                        for (int i = 0; i < imageFiles.Count; i++)
                        {
                            if (imageFiles[i] != null && imageFiles[i].ContentLength > 0)
                            {
                                hasValidFiles = true;
                                break;
                            }
                        }
                        if (hasValidFiles)
                        {
                            ProcessProductImages(product.ProductId, imageFiles);
                        }
                    }

                    TempData["Success"] = isNewProduct ? "Thêm sản phẩm thành công." : "Cập nhật sản phẩm thành công.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                }
            }

            // Nếu model không hợp lệ -> trả về Index với dữ liệu hiện tại
            model.Products = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages)
                .OrderBy(p => p.ProductId)
                .Take(10)
                .ToList();
            model.Brands = db.Brands.ToList();
            model.Categories = form.BrandId.HasValue
                ? db.Categories.Where(c => c.BrandId == form.BrandId.Value).ToList()
                : new List<Category>();

            ViewBag.CurrentPage = 1;
            ViewBag.TotalPages = (int)Math.Ceiling((double)db.Products.Count() / 10);
            ViewBag.PageSize = 10;
            ViewBag.TotalItems = db.Products.Count();
            ViewBag.Search = "";
            ViewBag.BrandFilter = null;

            return View("Index", model);
        }

        // Phương thức riêng để xử lý ảnh
        private void ProcessProductImages(int productId, HttpFileCollectionBase imageFiles)
        {
            var imageFolder = Server.MapPath("~/Images/Products/");
            if (!Directory.Exists(imageFolder))
            {
                Directory.CreateDirectory(imageFolder);
            }

            // Chỉ xóa ảnh cũ nếu có ảnh mới được upload
            var existingImages = db.ProductImages.Where(pi => pi.ProductId == productId).ToList();

            // Kiểm tra xem có file nào hợp lệ không
            bool hasValidFiles = false;
            foreach (string fileName in imageFiles)
            {
                var file = imageFiles[fileName];
                if (file != null && file.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                    var extension = Path.GetExtension(file.FileName)?.ToLower();
                    if (allowedExtensions.Contains(extension))
                    {
                        hasValidFiles = true;
                        break;
                    }
                }
            }

            if (hasValidFiles)
            {
                // Xóa ảnh cũ
                foreach (var image in existingImages)
                {
                    var physicalPath = Server.MapPath(image.ImageUrl);
                    if (!string.IsNullOrEmpty(image.ImageUrl) && System.IO.File.Exists(physicalPath))
                    {
                        System.IO.File.Delete(physicalPath);
                    }
                    db.ProductImages.Remove(image);
                }

                // Thêm ảnh mới
                bool isFirstImage = true;
                foreach (string fileName in imageFiles)
                {
                    var file = imageFiles[fileName];
                    if (file != null && file.ContentLength > 0)
                    {
                        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };
                        var extension = Path.GetExtension(file.FileName)?.ToLower();

                        if (!allowedExtensions.Contains(extension))
                        {
                            continue;
                        }

                        var uniqueFileName = Guid.NewGuid().ToString() + extension;
                        var path = Path.Combine(imageFolder, uniqueFileName);

                        file.SaveAs(path);

                        db.ProductImages.Add(new ProductImages
                        {
                            ImageUrl = "~/Images/Products/" + uniqueFileName,
                            ProductId = productId,
                            DefaultImage = isFirstImage
                        });

                        isFirstImage = false;
                    }
                }

                db.SaveChanges();
            }
        }

        // POST: /Product/Delete/{id} - AJAX Delete - Improved
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                // Log the request
                System.Diagnostics.Debug.WriteLine($"Delete request for product ID: {id}");

                var product = db.Products
                    .Include(p => p.ProductImages)
                    .Include(p => p.Carts)
                    .Include(p => p.OrderDetails)
                    .Include(p => p.ReviewProducts)
                    .Include(p => p.Warehouses)
                    .FirstOrDefault(p => p.ProductId == id);

                if (product == null)
                {
                    System.Diagnostics.Debug.WriteLine($"Product not found: {id}");
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm." });
                }

                System.Diagnostics.Debug.WriteLine($"Found product: {product.ProductName}");

                // Kiểm tra ràng buộc trước khi xóa
                if (product.Carts != null && product.Carts.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Product has cart items: {product.Carts.Count}");
                    return Json(new { success = false, message = "Không thể xóa sản phẩm vì đang có trong giỏ hàng của khách hàng." });
                }

                if (product.OrderDetails != null && product.OrderDetails.Any())
                {
                    System.Diagnostics.Debug.WriteLine($"Product has order details: {product.OrderDetails.Count}");
                    return Json(new { success = false, message = "Không thể xóa sản phẩm vì đã có đơn hàng liên quan." });
                }

                using (var transaction = db.Database.BeginTransaction())
                {
                    try
                    {
                        // Xóa các thực thể phụ thuộc trước
                        if (product.ReviewProducts != null)
                        {
                            foreach (var review in product.ReviewProducts.ToList())
                            {
                                db.ReviewProducts.Remove(review);
                            }
                            System.Diagnostics.Debug.WriteLine($"Removed {product.ReviewProducts.Count} reviews");
                        }

                        if (product.Warehouses != null)
                        {
                            foreach (var warehouse in product.Warehouses.ToList())
                            {
                                db.Warehouses.Remove(warehouse);
                            }
                            System.Diagnostics.Debug.WriteLine($"Removed {product.Warehouses.Count} warehouse entries");
                        }

                        // Xóa ảnh vật lý và records
                        if (product.ProductImages != null)
                        {
                            var images = product.ProductImages.ToList();
                            foreach (var image in images)
                            {
                                try
                                {
                                    var physicalPath = Server.MapPath(image.ImageUrl);
                                    if (!string.IsNullOrEmpty(image.ImageUrl) && System.IO.File.Exists(physicalPath))
                                    {
                                        System.IO.File.Delete(physicalPath);
                                        System.Diagnostics.Debug.WriteLine($"Deleted image file: {physicalPath}");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Error deleting image file: {ex.Message}");
                                    // Continue with deletion even if file delete fails
                                }
                                db.ProductImages.Remove(image);
                            }
                            System.Diagnostics.Debug.WriteLine($"Removed {images.Count} product images");
                        }

                        // Xóa sản phẩm
                        db.Products.Remove(product);
                        System.Diagnostics.Debug.WriteLine($"Removing product: {product.ProductName}");

                        // Save changes
                        db.SaveChanges();
                        transaction.Commit();

                        System.Diagnostics.Debug.WriteLine($"Successfully deleted product: {product.ProductName}");
                        return Json(new { success = true, message = $"Xóa sản phẩm '{product.ProductName}' thành công." });
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        System.Diagnostics.Debug.WriteLine($"Transaction rollback due to error: {ex.Message}");
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Delete error: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");

                string errorMessage = "Có lỗi xảy ra khi xóa sản phẩm: " + ex.Message;

                if (ex is System.Data.Entity.Infrastructure.DbUpdateException)
                {
                    errorMessage = "Không thể xóa sản phẩm do có dữ liệu liên quan. Vui lòng kiểm tra lại.";
                }
                else if (ex is System.Data.SqlClient.SqlException sqlEx)
                {
                    if (sqlEx.Number == 547) // Foreign key constraint
                    {
                        errorMessage = "Không thể xóa sản phẩm do có dữ liệu liên quan trong hệ thống.";
                    }
                }

                return Json(new { success = false, message = errorMessage });
            }
        }

        // API để load categories theo brand
        [HttpGet]
        public ActionResult GetCategoriesByBrand(int brandId)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"GetCategoriesByBrand called with brandId: {brandId}");

                var categories = db.Categories
                    .Where(c => c.BrandId == brandId && c.IsActive)
                    .Select(c => new
                    {
                        CategoryId = c.CategoryId,
                        CategoryName = c.CategoryName
                    })
                    .OrderBy(c => c.CategoryName)
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Found {categories.Count} categories");
                foreach (var cat in categories)
                {
                    System.Diagnostics.Debug.WriteLine($"Category: {cat.CategoryName} (ID: {cat.CategoryId})");
                }

                return Json(categories, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in GetCategoriesByBrand: {ex.Message}");
                return Json(new { error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API để lấy quantity của sản phẩm sau khi cập nhật tồn kho
        [HttpGet]
        public ActionResult GetProductQuantity(int id)
        {
            try
            {
                var product = db.Products.Find(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm." }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, quantity = product.Quantity }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message }, JsonRequestBehavior.AllowGet);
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