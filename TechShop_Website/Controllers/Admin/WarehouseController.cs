using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models.ViewModels;
using TechShop_Website.Data;
using System.Dynamic;

namespace TechShop_Website.Controllers.Admin
{
    public class WarehouseController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();
        // GET: Warehouse
        public ActionResult Index()
        {
            // Lấy dữ liệu warehouse cho phần "Hoạt động gần đây"
            var warehouseData = db.Warehouses.Include(w => w.Product).Include(w => w.User).OrderByDescending(w => w.UpdateDate).ToList();

            // FIX: Lấy TẤT CẢ sản phẩm từ Product table
            var allProducts = db.Products.ToList();

            // Lấy thông tin cập nhật cuối từ Warehouse (nếu có)
            var lastUpdateDict = db.Warehouses
                .GroupBy(w => w.ProductId)
                .ToList() // Execute query first
                .ToDictionary(
                    g => g.Key,
                    g => g.Max(w => w.UpdateDate)
                );

            // Tạo danh sách tồn kho từ TẤT CẢ sản phẩm
            var productStockData = allProducts.Select(p => {
                dynamic item = new ExpandoObject();
                item.ProductId = p.ProductId;
                item.ProductName = p.ProductName;
                item.TotalStock = p.Quantity; // Lấy từ Product.Quantity
                item.LastUpdate = lastUpdateDict.ContainsKey(p.ProductId) ?
                    (DateTime?)lastUpdateDict[p.ProductId] : null; // Null nếu chưa có hoạt động
                return item;
            }).ToList();

            ViewBag.ProductStock = productStockData;
            ViewBag.TotalProducts = productStockData.Count;
            ViewBag.GoodStockCount = productStockData.Count(p => p.TotalStock > 20);
            ViewBag.LowStockCount = productStockData.Count(p => p.TotalStock <= 10 && p.TotalStock > 0);
            ViewBag.OutOfStockCount = productStockData.Count(p => p.TotalStock <= 0);

            return View(warehouseData);
        }

        // GET: StockAdjustment Form
        public ActionResult StockAdjustment(int? productId)
        {
            var model = new StockAdjustmentViewModel();
            ViewBag.Products = new SelectList(db.Products, "ProductId", "ProductName");

            // Debug current user
            string currentUserName = User.Identity.Name;
            System.Diagnostics.Debug.WriteLine($"Current User: {currentUserName}");

            // Tìm user hiện tại - thử nhiều cách
            var currentUser = db.Users.FirstOrDefault(u =>
                u.UserName.ToLower() == currentUserName.ToLower() ||
                u.Email.ToLower() == currentUserName.ToLower() ||
                u.UserName.Contains(currentUserName) ||
                currentUserName.Contains(u.UserName));

            // Debug users in database
            var allUsers = db.Users.ToList();
            System.Diagnostics.Debug.WriteLine($"Users in DB: {string.Join(", ", allUsers.Select(u => $"{u.User_id}:{u.UserName}"))}");

            if (currentUser != null)
            {
                model.UserId = currentUser.User_id;
                ViewBag.CurrentUser = currentUser;
                ViewBag.CurrentUserName = currentUser.UserName;
                ViewBag.LockUser = true;
                System.Diagnostics.Debug.WriteLine($"Found current user: {currentUser.UserName} (ID: {currentUser.User_id})");
            }
            else
            {
                // Fallback: use first admin user
                currentUser = db.Users.FirstOrDefault(u => u.RoleId == UserRole.Admin);
                if (currentUser != null)
                {
                    model.UserId = currentUser.User_id;
                    ViewBag.CurrentUser = currentUser;
                    ViewBag.CurrentUserName = $"{currentUser.UserName} (Auto-selected)";
                    ViewBag.LockUser = true;
                    System.Diagnostics.Debug.WriteLine($"Using fallback user: {currentUser.UserName}");
                }
                else
                {
                    ViewBag.Users = new SelectList(allUsers, "User_id", "UserName");
                    ViewBag.CurrentUserName = "Please Select User";
                    ViewBag.LockUser = false;
                }
            }

            if (productId.HasValue)
            {
                var product = db.Products.Find(productId.Value);
                if (product != null)
                {
                    model.ProductId = productId.Value;
                    ViewBag.LockProduct = true;
                    ViewBag.Product = product;
                    ViewBag.CurrentStock = product.Quantity;
                }
            }
            else
            {
                ViewBag.LockProduct = false;
                ViewBag.CurrentStock = 0;
            }

            return View(model);
        }

        // POST: StockAdjustment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StockAdjustment(StockAdjustmentViewModel model)
        {
            // Debug log
            System.Diagnostics.Debug.WriteLine($"Received model: ProductId={model.ProductId}, AdjustmentType={model.AdjustmentType}, Quantity={model.Quantity}, UserId={model.UserId}");

            if (ModelState.IsValid)
            {
                try
                {
                    var product = db.Products.Find(model.ProductId);
                    if (product == null)
                    {
                        TempData["Error"] = "Không tìm thấy sản phẩm.";
                        ReloadStockAdjustmentViewData(model);
                        return View(model);
                    }

                    var user = db.Users.Find(model.UserId);
                    if (user == null)
                    {
                        TempData["Error"] = "Không tìm thấy người dùng.";
                        ReloadStockAdjustmentViewData(model);
                        return View(model);
                    }

                    // Kiểm tra số lượng hợp lệ
                    if (model.AdjustmentType == "out" && model.Quantity > product.Quantity)
                    {
                        TempData["Error"] = $"Số lượng xuất ({model.Quantity}) không được lớn hơn số lượng tồn kho hiện có ({product.Quantity}).";
                        ReloadStockAdjustmentViewData(model);
                        return View(model);
                    }

                    using (var transaction = db.Database.BeginTransaction())
                    {
                        try
                        {
                            // DEBUG: Kiểm tra dữ liệu trước khi tạo entity
                            System.Diagnostics.Debug.WriteLine($"Creating warehouse entry: ProductId={model.ProductId}, UserId={model.UserId}");

                            // Tạo record warehouse với validation cẩn thận
                            var warehouseEntry = new Warehouse
                            {
                                ProductId = model.ProductId,
                                UserId = model.UserId,
                                Quantity = model.AdjustmentType == "in" ? model.Quantity : -model.Quantity,
                                Location = string.IsNullOrEmpty(model.Location) ? "Main Warehouse" : model.Location,
                                Notes = string.IsNullOrEmpty(model.Notes)
                                    ? $"{model.AdjustmentType.ToUpper()}: No notes"
                                    : $"{model.AdjustmentType.ToUpper()}: {model.Notes}",
                                UpdateBy = string.IsNullOrEmpty(User.Identity.Name) ? "System" : User.Identity.Name,
                                UpdateDate = DateTime.Now
                            };

                            // Validate entity trước khi add
                            if (warehouseEntry.ProductId <= 0)
                                throw new Exception("ProductId không hợp lệ");
                            if (warehouseEntry.UserId <= 0)
                                throw new Exception("UserId không hợp lệ");
                            if (string.IsNullOrEmpty(warehouseEntry.UpdateBy))
                                warehouseEntry.UpdateBy = "System";

                            db.Warehouses.Add(warehouseEntry);

                            // Cập nhật product quantity
                            int oldQuantity = product.Quantity;
                            int newQuantity = oldQuantity;

                            if (model.AdjustmentType == "in")
                            {
                                newQuantity += model.Quantity;
                            }
                            else
                            {
                                newQuantity = Math.Max(0, newQuantity - model.Quantity);
                            }

                            System.Diagnostics.Debug.WriteLine($"Updating product quantity: {oldQuantity} -> {newQuantity}");

                            product.Quantity = newQuantity;

                            // Chỉ update những field cần thiết
                            if (product.LastModifiedAt.HasValue)
                                product.LastModifiedAt = DateTime.Now;
                            if (!string.IsNullOrEmpty(User.Identity.Name))
                                product.LastModifiedBy = User.Identity.Name;

                            db.Entry(product).State = EntityState.Modified;

                            // Save và handle validation errors
                            try
                            {
                                db.SaveChanges();
                                transaction.Commit();

                                string actionText = model.AdjustmentType == "in" ? "nhập" : "xuất";
                                TempData["Success"] = $"Đã {actionText} {model.Quantity} sản phẩm '{product.ProductName}' thành công. Tồn kho hiện tại: {newQuantity}";

                                return RedirectToAction("Index", "Product", new { area = "Admin" });
                            }
                            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                            {
                                transaction.Rollback();

                                // DEBUG: Log chi tiết validation errors
                                foreach (var validationErrors in ex.EntityValidationErrors)
                                {
                                    System.Diagnostics.Debug.WriteLine($"Entity: {validationErrors.Entry.Entity.GetType().Name}");
                                    foreach (var validationError in validationErrors.ValidationErrors)
                                    {
                                        System.Diagnostics.Debug.WriteLine($"Property: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
                                    }
                                }

                                // Tạo thông báo lỗi chi tiết cho user
                                var errorDetails = ex.EntityValidationErrors
                                    .SelectMany(x => x.ValidationErrors)
                                    .Select(x => $"{x.PropertyName}: {x.ErrorMessage}")
                                    .ToArray();

                                TempData["Error"] = "Lỗi validation: " + string.Join("; ", errorDetails);

                                ReloadStockAdjustmentViewData(model);
                                return View(model);
                            }
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            System.Diagnostics.Debug.WriteLine($"Transaction error: {ex.Message}");
                            throw;
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"General error: {ex.Message}");
                    TempData["Error"] = "Có lỗi xảy ra: " + ex.Message;
                    ReloadStockAdjustmentViewData(model);
                    return View(model);
                }
            }
            else
            {
                // Log validation errors
                System.Diagnostics.Debug.WriteLine("ModelState is invalid:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine("Validation Error: " + error.ErrorMessage);
                }

                TempData["Error"] = "Vui lòng kiểm tra lại thông tin đã nhập.";
            }

            ReloadStockAdjustmentViewData(model);
            return View(model);
        }

        private void ReloadStockAdjustmentViewData(StockAdjustmentViewModel model)
        {
            ViewBag.Products = new SelectList(db.Products, "ProductId", "ProductName");

            string currentUserName = User.Identity.Name;
            var currentUser = db.Users.FirstOrDefault(u => u.UserName.ToLower() == currentUserName.ToLower());

            if (currentUser != null)
            {
                ViewBag.Users = new SelectList(new[] { currentUser }, "User_id", "UserName", currentUser.User_id);
                ViewBag.LockUser = true;
            }
            else
            {
                ViewBag.Users = new SelectList(db.Users.Where(u => u.RoleId == UserRole.Admin || u.RoleId == UserRole.Employee), "User_id", "UserName");
                ViewBag.LockUser = false;
            }

            var product = db.Products.Find(model.ProductId);
            if (product != null)
            {
                ViewBag.Product = product;
                ViewBag.CurrentStock = product.Quantity;
                ViewBag.LockProduct = true;
            }
        }

        public ActionResult StockHistory(int productId)
        {
            var product = db.Products.Find(productId);
            if (product == null)
            {
                return HttpNotFound();
            }

            var history = db.Warehouses.Where(w => w.ProductId == productId)
                                       .Include(w => w.User)
                                       .OrderByDescending(w => w.UpdateDate)
                                       .ToList();

            ViewBag.Product = product;
            ViewBag.CurrentStock = product.Quantity;

            ViewBag.HasHistory = history.Any();
            ViewBag.FirstTransactionDate = history.Any() ?
                history.Min(w => w.CreatedDate) : (DateTime?)null;
            ViewBag.DaysSinceFirstTransaction = history.Any() ?
                (DateTime.Now - history.Min(w => w.CreatedDate)).Days : 0;

            return View(history);
        }

        // API: Lấy tồn kho cho sản phẩm
        [HttpGet]
        public JsonResult GetCurrentStock(int productId)
        {
            var currentStock = db.Warehouses.Where(w => w.ProductId == productId).Sum(w => w.Quantity ?? 0);
            var product = db.Products.Find(productId);

            return Json(new
            {
                success = true,
                currentStock = currentStock,
                productName = product?.ProductName,
                lowStockWarning = currentStock < 10
            }, JsonRequestBehavior.AllowGet);
        }

        // API : Bulk Stock Update
        [HttpPost]
        public JsonResult BulkStockUpdate(List<BulkStockItem> items)
        {
            try
            {
                using (var transaction = db.Database.BeginTransaction())
                {
                    foreach(var item in items)
                    {
                        var warehouseEntry = new Warehouse
                        {
                            ProductId = item.ProductId,
                            UserId = item.UserId,
                            Quantity = item.Quantity,
                            Location = item.Location ?? "Main Warehouse",
                            Notes = "Bulk Update: " + item.Notes,
                            UpdateBy = User.Identity.Name ?? "System",
                            UpdateDate = DateTime.Now
                        };

                        db.Warehouses.Add(warehouseEntry);
                        UpdateProductQuantityFromWarehouse(item.ProductId);
                    }
                    db.SaveChanges();
                    transaction.Commit();

                    return Json(new { success = true, message = "Cập nhật thành công!" });
                }
            }catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        private void UpdateProductQuantityFromWarehouse(int productId)
        {
            var totalQuantity = db.Warehouses.Where(w => w.ProductId == productId).Sum(w => w.Quantity ?? 0);
            var product = db.Products.Find(productId);
            if (product != null)
            {
                product.Quantity = Math.Max(0, totalQuantity);
                product.LastModifiedAt = DateTime.Now;
                product.LastModifiedBy = User.Identity.Name ?? "System";
                db.Entry(product).State = EntityState.Modified;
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

    // Helper Class
    public class BulkStockItem
    {
        public int ProductId { get; set; }
        public int UserId { get; set; }
        public int Quantity { get; set; }
        public string Location { get; set; }
        public string Notes { get; set; }
    }
}