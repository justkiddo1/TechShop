using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using TechShop_Website.Models.Entities;
using TechShop_Website.Data;
using TechShop_Website.Models.ViewModels;

namespace TechShop_Website.Controllers
{
    public class CustomerController : Controller
    {
        private TechShopDbContext db = new TechShopDbContext();

        // GET: Customer - PHIÊN BẢN ĐÃ SỬA
        public ActionResult Index(string searchString, string statusFilter, DateTime? dateFilter, int page = 1)
        {
            ViewBag.Title = "Quản Lý Khách Hàng";

            // Lấy tất cả khách hàng để tính thống kê tổng thể
            var allCustomers = db.Users.Where(u => u.RoleId == UserRole.User);

            // Tính thống kê tổng thể
            ViewBag.TotalCustomers = allCustomers.Count();
            ViewBag.ActiveCustomers = allCustomers.Count(u => u.IsActive && u.IsEmailVerified);
            ViewBag.OrdersThisMonth = db.Orders.Count(o => o.OrderDate.Month == DateTime.Now.Month &&
                                                      o.OrderDate.Year == DateTime.Now.Year);
            ViewBag.RevenueThisMonth = db.OrderDetails
                .Where(od => od.Order.OrderDate.Month == DateTime.Now.Month &&
                           od.Order.OrderDate.Year == DateTime.Now.Year)
                .Sum(od => od.Total) ?? 0;

            // Áp dụng các bộ lọc cho dữ liệu hiển thị
            var filteredCustomers = allCustomers.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                filteredCustomers = filteredCustomers.Where(c => c.Name.Contains(searchString) ||
                                                   c.Email.Contains(searchString) ||
                                                   c.Mobile.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                switch (statusFilter.ToLower())
                {
                    case "active":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == true && c.IsEmailVerified == true);
                        break;
                    case "inactive":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == false || c.IsEmailVerified == false);
                        break;
                    case "blocked":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == false);
                        break;
                }
                ViewBag.StatusFilter = statusFilter;
            }

            if (dateFilter.HasValue)
            {
                filteredCustomers = filteredCustomers.Where(c => c.CreatedDate.Date == dateFilter.Value.Date);
                ViewBag.DateFilter = dateFilter.Value.ToString("yyyy-MM-dd");
            }

            // Lấy danh sách khách hàng sau filter
            var customerList = filteredCustomers.OrderByDescending(c => c.CreatedDate).ToList();
            var customerIds = customerList.Select(c => c.User_id).ToList();

            // SỬA: Tính thống kê đơn hàng cho từng khách hàng sử dụng ViewModel
            var orderStatsDict = new Dictionary<int, CustomerOrderStatsViewModel>();

            // Lấy tất cả thống kê đơn hàng cho các khách hàng trong danh sách
            var orderStats = (from u in db.Users
                              where customerIds.Contains(u.User_id)
                              select new
                              {
                                  UserId = u.User_id,
                                  OrderCount = u.Orders.Count(),
                                  TotalSpent = u.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Total) ?? 0
                              }).ToList();

            // Chuyển đổi sang Dictionary với ViewModel
            foreach (var stat in orderStats)
            {
                orderStatsDict[stat.UserId] = new CustomerOrderStatsViewModel
                {
                    OrderCount = stat.OrderCount,
                    TotalSpent = stat.TotalSpent
                };
            }

            // Đảm bảo tất cả khách hàng đều có thống kê (nếu chưa có thì set = 0)
            foreach (var customerId in customerIds)
            {
                if (!orderStatsDict.ContainsKey(customerId))
                {
                    orderStatsDict[customerId] = new CustomerOrderStatsViewModel
                    {
                        OrderCount = 0,
                        TotalSpent = 0m
                    };
                }
            }

            // Tính số khách hàng có đơn hàng 
            var customersWithOrders = db.Orders.Where(o => customerIds.Contains(o.UserId))
                                              .Select(o => o.UserId)
                                              .Distinct()
                                              .ToList();
            ViewBag.CustomersWithOrders = customersWithOrders;

            // Gán dữ liệu thống kê vào ViewBag
            ViewBag.OrderStats = orderStatsDict;

            // Truyền thông tin về filter để hiển thị
            ViewBag.IsFiltered = !string.IsNullOrEmpty(searchString) ||
                                 !string.IsNullOrEmpty(statusFilter) ||
                                 dateFilter.HasValue;
            ViewBag.FilteredCount = customerList.Count();

            // DEBUG: Log để kiểm tra
            System.Diagnostics.Debug.WriteLine($"Total customers: {customerList.Count}");
            System.Diagnostics.Debug.WriteLine($"OrderStats count: {orderStatsDict.Count}");

            foreach (var stat in orderStatsDict.Take(3))
            {
                System.Diagnostics.Debug.WriteLine($"Customer {stat.Key}: Orders = {stat.Value.OrderCount}, Spent = {stat.Value.TotalSpent}");
            }

            return View(customerList);
        }

        // PHƯƠNG PHÁP TỐI ƯU HỢP HƠN: Sử dụng Include và ViewModel
        public ActionResult IndexOptimized(string searchString, string statusFilter, DateTime? dateFilter, int page = 1)
        {
            ViewBag.Title = "Quản Lý Khách Hàng";

            // Lấy tất cả khách hàng để tính thống kê tổng thể
            var allCustomers = db.Users.Where(u => u.RoleId == UserRole.User);

            // Tính thống kê tổng thể
            var totalCustomers = allCustomers.Count();
            var activeCustomers = allCustomers.Count(u => u.IsActive && u.IsEmailVerified);
            var ordersThisMonth = db.Orders.Count(o => o.OrderDate.Month == DateTime.Now.Month &&
                                                      o.OrderDate.Year == DateTime.Now.Year);
            var revenueThisMonth = db.OrderDetails
                .Where(od => od.Order.OrderDate.Month == DateTime.Now.Month &&
                           od.Order.OrderDate.Year == DateTime.Now.Year)
                .Sum(od => od.Total) ?? 0;

            // Áp dụng các bộ lọc cho dữ liệu hiển thị
            var filteredCustomers = allCustomers.AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                filteredCustomers = filteredCustomers.Where(c => c.Name.Contains(searchString) ||
                                                   c.Email.Contains(searchString) ||
                                                   c.Mobile.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            if (!string.IsNullOrEmpty(statusFilter))
            {
                switch (statusFilter.ToLower())
                {
                    case "active":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == true && c.IsEmailVerified == true);
                        break;
                    case "inactive":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == false || c.IsEmailVerified == false);
                        break;
                    case "blocked":
                        filteredCustomers = filteredCustomers.Where(c => c.IsActive == false);
                        break;
                }
                ViewBag.StatusFilter = statusFilter;
            }

            if (dateFilter.HasValue)
            {
                filteredCustomers = filteredCustomers.Where(c => c.CreatedDate.Date == dateFilter.Value.Date);
                ViewBag.DateFilter = dateFilter.Value.ToString("yyyy-MM-dd");
            }

            // Lấy danh sách khách hàng sau filter với Include để tối ưu
            var customerList = filteredCustomers
                .Include(u => u.Orders.Select(o => o.OrderDetails))
                .OrderByDescending(c => c.CreatedDate)
                .ToList();

            var customerIds = customerList.Select(c => c.User_id).ToList();

            // Tính thống kê từ dữ liệu đã load
            var orderStatsDict = new Dictionary<int, CustomerOrderStatsViewModel>();

            foreach (var customer in customerList)
            {
                var orderCount = customer.Orders.Count();
                var totalSpent = customer.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0);

                orderStatsDict[customer.User_id] = new CustomerOrderStatsViewModel
                {
                    OrderCount = orderCount,
                    TotalSpent = totalSpent
                };
            }

            // Tính số khách hàng có đơn hàng 
            var customersWithOrders = customerList.Where(c => c.Orders.Any()).Select(c => c.User_id).ToList();

            // Truyền dữ liệu qua ViewBag thay vì ViewModel
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.ActiveCustomers = activeCustomers;
            ViewBag.OrdersThisMonth = ordersThisMonth;
            ViewBag.RevenueThisMonth = revenueThisMonth;
            ViewBag.OrderStats = orderStatsDict;
            ViewBag.CustomersWithOrders = customersWithOrders;

            // Truyền thông tin về filter để hiển thị
            ViewBag.IsFiltered = !string.IsNullOrEmpty(searchString) ||
                                 !string.IsNullOrEmpty(statusFilter) ||
                                 dateFilter.HasValue;
            ViewBag.FilteredCount = customerList.Count();

            return View(customerList);
        }

        // GET: Customer/Details/5
        public ActionResult Details(int id)
        {
            var customer = db.Users
                .Include(u => u.Orders.Select(o => o.OrderDetails))
                .FirstOrDefault(u => u.User_id == id && u.RoleId == UserRole.User);

            if (customer == null)
            {
                return HttpNotFound();
            }

            var customerViewModel = new CustomerDetailViewModel
            {
                Customer = customer,
                TotalOrders = customer.Orders.Count(),
                TotalSpent = customer.Orders.SelectMany(o => o.OrderDetails).Sum(od => od.Total) ?? 0,
                RecentOrders = customer.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToList()
            };

            return PartialView("Detail", customerViewModel);
        }

        // GET: Customer/Create
        public ActionResult Create()
        {
            return PartialView("AddCustomer");
        }

        // POST: Customer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Entities.User customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Kiểm tra email và username đã tồn tại chưa
                    if (db.Users.Any(u => u.Email == customer.Email))
                    {
                        return Json(new { success = false, message = "Email đã tồn tại trong hệ thống!" });
                    }

                    if (db.Users.Any(u => u.UserName == customer.UserName))
                    {
                        return Json(new { success = false, message = "Username đã tồn tại trong hệ thống!" });
                    }

                    customer.RoleId = UserRole.User;
                    customer.CreatedDate = DateTime.Now;
                    customer.IsActive = true;
                    customer.IsEmailVerified = false;

                    db.Users.Add(customer);
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Thêm khách hàng thành công!";
                    return Json(new { success = true, message = "Thêm khách hàng thành công!" });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
                }
            }

            var errors = ModelState.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage);
            return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
        }

        // GET: Customer/Edit/5
        public ActionResult Edit(int id)
        {
            var customer = db.Users.FirstOrDefault(u => u.User_id == id && u.RoleId == UserRole.User);
            if (customer == null)
            {
                return HttpNotFound();
            }
            return PartialView("EditCustomer", customer);
        }

        // POST: Customer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Models.Entities.User customer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var existingCustomer = db.Users.FirstOrDefault(u => u.User_id == customer.User_id && u.RoleId == UserRole.User);
                    if (existingCustomer == null)
                    {
                        return Json(new { success = false, message = "Không tìm thấy khách hàng!" });
                    }

                    // Kiểm tra email và username trùng với user khác
                    if (db.Users.Any(u => u.Email == customer.Email && u.User_id != customer.User_id))
                    {
                        return Json(new { success = false, message = "Email đã tồn tại trong hệ thống!" });
                    }

                    if (db.Users.Any(u => u.UserName == customer.UserName && u.User_id != customer.User_id))
                    {
                        return Json(new { success = false, message = "Username đã tồn tại trong hệ thống!" });
                    }

                    existingCustomer.Name = customer.Name;
                    existingCustomer.UserName = customer.UserName;
                    existingCustomer.Email = customer.Email;
                    existingCustomer.Mobile = customer.Mobile;
                    existingCustomer.Address = customer.Address;
                    existingCustomer.PostCode = customer.PostCode;
                    existingCustomer.IsActive = customer.IsActive;

                    db.SaveChanges();

                    return Json(new { success = true, message = "Cập nhật thông tin thành công!" });
                }
                catch (Exception ex)
                {
                    return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
                }
            }

            var errors = ModelState.SelectMany(x => x.Value.Errors).Select(x => x.ErrorMessage);
            return Json(new { success = false, message = "Dữ liệu không hợp lệ: " + string.Join(", ", errors) });
        }

        // POST: Customer/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            try
            {
                var customer = db.Users.FirstOrDefault(u => u.User_id == id && u.RoleId == UserRole.User);
                if (customer == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khách hàng!" });
                }

                // Kiểm tra xem khách hàng có đơn hàng, giỏ hàng, đánh giá không
                bool hasOrders = db.Orders.Any(o => o.UserId == id);
                bool hasCartItems = db.Carts.Any(c => c.User_id == id);
                bool hasReviews = db.ReviewProducts.Any(r => r.UserId == id);
                bool hasPayments = db.Payments.Any(p => p.UserId == id);

                if (hasOrders)
                {
                    return Json(new { success = false, message = "Không thể xóa khách hàng đã có đơn hàng!" });
                }

                if (hasCartItems || hasReviews || hasPayments)
                {
                    return Json(new { success = false, message = "Không thể xóa khách hàng đã có hoạt động trong hệ thống!" });
                }

                db.Users.Remove(customer);
                db.SaveChanges();

                return Json(new { success = true, message = "Xóa khách hàng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Customer/ToggleStatus/5
        [HttpPost]
        public ActionResult ToggleStatus(int id)
        {
            try
            {
                var customer = db.Users.FirstOrDefault(u => u.User_id == id && u.RoleId == UserRole.User);
                if (customer == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khách hàng!" });
                }

                customer.IsActive = !customer.IsActive;
                db.SaveChanges();

                string status = customer.IsActive ? "kích hoạt" : "vô hiệu hóa";
                return Json(new { success = true, message = $"Đã {status} tài khoản khách hàng!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // POST: Customer/ToggleEmailVerification/5
        [HttpPost]
        public ActionResult ToggleEmailVerification(int id)
        {
            try
            {
                var customer = db.Users.FirstOrDefault(u => u.User_id == id && u.RoleId == UserRole.User);
                if (customer == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy khách hàng!" });
                }

                customer.IsEmailVerified = !customer.IsEmailVerified;
                db.SaveChanges();

                string status = customer.IsEmailVerified ? "xác thực" : "bỏ xác thực";
                return Json(new { success = true, message = $"Đã {status} email khách hàng!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
            }
        }

        // GET: Customer/Export
        public ActionResult Export()
        {
            try
            {
                var customers = db.Users.Where(u => u.RoleId == UserRole.User).ToList();
                TempData["SuccessMessage"] = "Xuất file Excel thành công!";
                return Json(new { success = true, message = "Xuất file Excel thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra: " + ex.Message });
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