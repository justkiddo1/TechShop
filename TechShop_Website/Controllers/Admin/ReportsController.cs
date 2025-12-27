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
    public class ReportsController : Controller
    {
        private TechShopDbContext db = new TechShopDbContext();

        // GET: Reports Dashboard
        public ActionResult Index()
        {
            ViewBag.Title = "Báo Cáo Doanh Thu & Tồn Kho";
            return View();
        }

        // API: Get revenue statistics
        [HttpGet]
        public JsonResult GetRevenueStats()
        {
            try
            {
                var now = DateTime.Now;
                var today = now.Date;
                var thisWeek = today.AddDays(-(int)today.DayOfWeek);
                var thisMonth = new DateTime(now.Year, now.Month, 1);
                var thisYear = new DateTime(now.Year, 1, 1);

                // Calculate revenue from completed orders
                var completedOrders = db.Orders.Where(o => o.Status == "Completed" && !o.IsCancel)
                                               .Include(o => o.OrderDetails);

                var stats = new
                {
                    TodayRevenue = completedOrders.Where(o => o.OrderDate >= today)
                                                 .SelectMany(o => o.OrderDetails)
                                                 .Sum(od => od.Total ?? 0),

                    WeekRevenue = completedOrders.Where(o => o.OrderDate >= thisWeek)
                                                .SelectMany(o => o.OrderDetails)
                                                .Sum(od => od.Total ?? 0),

                    MonthRevenue = completedOrders.Where(o => o.OrderDate >= thisMonth)
                                                 .SelectMany(o => o.OrderDetails)
                                                 .Sum(od => od.Total ?? 0),

                    YearRevenue = completedOrders.Where(o => o.OrderDate >= thisYear)
                                                .SelectMany(o => o.OrderDetails)
                                                .Sum(od => od.Total ?? 0),

                    TotalOrders = completedOrders.Count(),
                    PendingOrders = db.Orders.Count(o => o.Status == "Pending" && !o.IsCancel),
                    TotalProducts = db.Products.Count(),
                    LowStockProducts = db.Products.Count(p => p.Quantity <= 10)
                };

                return Json(new { success = true, data = stats }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get daily revenue for last 30 days
        [HttpGet]
        public JsonResult GetDailyRevenue()
        {
            try
            {
                var thirtyDaysAgo = DateTime.Now.Date.AddDays(-30);

                var dailyRevenue = db.Orders
                    .Where(o => o.OrderDate >= thirtyDaysAgo && o.Status == "Completed" && !o.IsCancel)
                    .Include(o => o.OrderDetails)
                    .GroupBy(o => DbFunctions.TruncateTime(o.OrderDate))
                    .Select(g => new
                    {
                        Date = g.Key,
                        Revenue = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0),
                        Orders = g.Count()
                    })
                    .OrderBy(x => x.Date)
                    .ToList();

                return Json(new { success = true, data = dailyRevenue }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get monthly revenue for last 12 months
        [HttpGet]
        public JsonResult GetMonthlyRevenue()
        {
            try
            {
                var twelveMonthsAgo = DateTime.Now.AddMonths(-12);

                var monthlyRevenue = db.Orders
                    .Where(o => o.OrderDate >= twelveMonthsAgo && o.Status == "Completed" && !o.IsCancel)
                    .Include(o => o.OrderDetails)
                    .GroupBy(o => new { Year = o.OrderDate.Year, Month = o.OrderDate.Month })
                    .Select(g => new
                    {
                        Year = g.Key.Year,
                        Month = g.Key.Month,
                        Revenue = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0),
                        Orders = g.Count()
                    })
                    .OrderBy(x => x.Year).ThenBy(x => x.Month)
                    .ToList();

                return Json(new { success = true, data = monthlyRevenue }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get inventory status
        [HttpGet]
        public JsonResult GetInventoryStatus()
        {
            try
            {
                var inventory = db.Products
                    .Select(p => new
                    {
                        ProductId = p.ProductId,
                        ProductName = p.ProductName,
                        Quantity = p.Quantity,
                        Price = p.Price,
                        CategoryName = p.Category.CategoryName,
                        BrandName = p.Brand != null ? p.Brand.Name : "No Brand",
                        Value = p.Quantity * p.Price,
                        Status = p.Quantity <= 5 ? "Critical" :
                                p.Quantity <= 10 ? "Low" :
                                p.Quantity <= 50 ? "Normal" : "High"
                    })
                    .OrderBy(p => p.Quantity)
                    .ToList();

                return Json(new { success = true, data = inventory }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get top selling products
        [HttpGet]
        public JsonResult GetTopSellingProducts()
        {
            try
            {
                var topProducts = db.OrderDetails
                    .Where(od => od.Order.Status == "Completed" && !od.Order.IsCancel)
                    .GroupBy(od => new { od.ProductId, od.Product.ProductName })
                    .Select(g => new
                    {
                        ProductId = g.Key.ProductId,
                        ProductName = g.Key.ProductName,
                        TotalSold = g.Sum(od => od.Quantity ?? 0),
                        TotalRevenue = g.Sum(od => od.Total ?? 0)
                    })
                    .OrderByDescending(x => x.TotalSold)
                    .Take(10)
                    .ToList();

                return Json(new { success = true, data = topProducts }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get category performance
        [HttpGet]
        public JsonResult GetCategoryPerformance()
        {
            try
            {
                var categoryPerformance = db.OrderDetails
                    .Where(od => od.Order.Status == "Completed" && !od.Order.IsCancel)
                    .GroupBy(od => od.Product.Category.CategoryName)
                    .Select(g => new
                    {
                        CategoryName = g.Key,
                        TotalSold = g.Sum(od => od.Quantity ?? 0),
                        TotalRevenue = g.Sum(od => od.Total ?? 0),
                        OrderCount = g.Count()
                    })
                    .OrderByDescending(x => x.TotalRevenue)
                    .ToList();

                return Json(new { success = true, data = categoryPerformance }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get customer insights (Data Mining feature)
        [HttpGet]
        public JsonResult GetCustomerInsights()
        {
            try
            {
                var customerInsights = db.Orders
                    .Where(o => o.Status == "Completed" && !o.IsCancel)
                    .Include(o => o.OrderDetails)
                    .Include(o => o.User)
                    .GroupBy(o => new { o.UserId, o.User.Name })
                    .Select(g => new
                    {
                        UserId = g.Key.UserId,
                        CustomerName = g.Key.Name,
                        OrderCount = g.Count(),
                        TotalSpent = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0),
                        AverageOrderValue = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0) / g.Count(),
                        LastOrderDate = g.Max(o => o.OrderDate),
                        CustomerType = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0) > 10000000 ? "VIP" :
                                     g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0) > 5000000 ? "Premium" : "Regular"
                    })
                    .OrderByDescending(x => x.TotalSpent)
                    .Take(20)
                    .ToList();

                return Json(new { success = true, data = customerInsights }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get seasonal trends (Data Mining feature)
        [HttpGet]
        public JsonResult GetSeasonalTrends()
        {
            try
            {
                var seasonalTrends = db.Orders
                    .Where(o => o.Status == "Completed" && !o.IsCancel)
                    .Include(o => o.OrderDetails)
                    .GroupBy(o => o.OrderDate.Month)
                    .Select(g => new
                    {
                        Month = g.Key,
                        MonthName = g.Key == 1 ? "Jan" : g.Key == 2 ? "Feb" : g.Key == 3 ? "Mar" :
                                   g.Key == 4 ? "Apr" : g.Key == 5 ? "May" : g.Key == 6 ? "Jun" :
                                   g.Key == 7 ? "Jul" : g.Key == 8 ? "Aug" : g.Key == 9 ? "Sep" :
                                   g.Key == 10 ? "Oct" : g.Key == 11 ? "Nov" : "Dec",
                        TotalOrders = g.Count(),
                        TotalRevenue = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0),
                        AverageOrderValue = g.SelectMany(o => o.OrderDetails).Sum(od => od.Total ?? 0) / g.Count()
                    })
                    .OrderBy(x => x.Month)
                    .ToList();

                return Json(new { success = true, data = seasonalTrends }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // API: Get product recommendations (Data Mining - Collaborative Filtering basic)
        [HttpGet]
        public JsonResult GetProductRecommendations()
        {
            try
            {
                // Phân tích sản phẩm thường được mua cùng nhau
                var productPairs = db.OrderDetails
                    .Where(od => od.Order.Status == "Completed" && !od.Order.IsCancel)
                    .GroupBy(od => od.OrderId)
                    .Where(g => g.Count() > 1) // Chỉ lấy đơn hàng có nhiều sản phẩm
                    .SelectMany(g => g.SelectMany(od1 => g.Where(od2 => od1.ProductId < od2.ProductId)
                                                          .Select(od2 => new
                                                          {
                                                              Product1Id = od1.ProductId,
                                                              Product1Name = od1.Product.ProductName,
                                                              Product2Id = od2.ProductId,
                                                              Product2Name = od2.Product.ProductName
                                                          })))
                    .GroupBy(pair => new { pair.Product1Id, pair.Product1Name, pair.Product2Id, pair.Product2Name })
                    .Select(g => new
                    {
                        Product1Id = g.Key.Product1Id,
                        Product1Name = g.Key.Product1Name,
                        Product2Id = g.Key.Product2Id,
                        Product2Name = g.Key.Product2Name,
                        Frequency = g.Count(),
                        Confidence = (double)g.Count() / db.OrderDetails.Count(od => od.ProductId == g.Key.Product1Id)
                    })
                    .Where(x => x.Frequency >= 2) // Ít nhất được mua cùng 2 lần
                    .OrderByDescending(x => x.Frequency)
                    .Take(20)
                    .ToList();

                return Json(new { success = true, data = productPairs }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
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