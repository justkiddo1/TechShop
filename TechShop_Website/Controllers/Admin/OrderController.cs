using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TechShop_Website.Data;
using TechShop_Website.Models.ViewModels;
using TechShop_Website.Models.Entities;
using System.Data.Entity;
using System.Web.DynamicData;
using System.Text;

namespace TechShop_Website.Controllers.Admin
{
    public class OrderController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Order
        public ActionResult Index()
        {
            // Lọc chỉ lấy đơn hàng từ User có Role = User (UserRole.User = 2)
            var userOrders = db.Orders
                .Include(o => o.User)
                .Where(o => o.User.RoleId == UserRole.User);

            var viewModel = new OrderDashboardViewModel()
            {
                TotalOrders = userOrders.Count(),
                PendingOrders = userOrders.Count(o => o.Status.ToLower() == "pending" || o.Status.ToLower() == "chờ xử lý"),
                ProcessingOrders = userOrders.Count(o => o.Status.ToLower() == "processing" || o.Status.ToLower() == "đang xử lý"),

                // CẬP NHẬT: Thống nhất logic đếm trạng thái shipping
                ShippingOrders = userOrders.Count(o => !o.IsCancel &&
                    (o.Status.ToLower() == "shipping" ||
                     o.Status.ToLower() == "shipped" ||
                     o.Status.ToLower() == "đang giao")),

                CompletedOrders = userOrders.Count(o => o.Status.ToLower() == "completed" ||
                    o.Status.ToLower() == "delivered" ||
                    o.Status.ToLower() == "hoàn thành" ||
                    o.Status.ToLower() == "đã giao"),

                CancelledOrders = userOrders.Count(o => o.IsCancel == true),

                // Tính doanh thu chỉ từ đơn hàng của User
                TotalRevenue = userOrders.SelectMany(o => o.OrderDetails).Sum(od => od.Total) ?? 0,

                RecentOrders = userOrders
                .Include(o => o.User)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .OrderByDescending(o => o.OrderDate)
                .Take(5)
                .Select(o => new OrderSummaryViewModel
                {
                    OrderId = o.OrderId,
                    OrderNo = o.OrderNo,
                    CustomerName = o.User.Name,
                    OrderDate = o.OrderDate,
                    Status = o.Status,
                    TotalAmount = o.OrderDetails.Sum(od => od.Total) ?? 0,
                    ProductCount = o.OrderDetails.Count()
                }).ToList()
            };
            return View(viewModel);
        }

        // GET : Order List
        public ActionResult List(string search = "", string status = "all", int page = 1, int pageSize = 10)
        {
            // Lọc chỉ lấy đơn hàng từ User có Role = User
            var ordersQuery = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .Include(o => o.Payment)
                .Include(o => o.Coupon)
                .Where(o => o.User.RoleId == UserRole.User) // Thêm điều kiện lọc User role
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                ordersQuery = ordersQuery.Where(o => o.OrderNo.Contains(search) || o.User.Name.Contains(search) || o.User.Email.Contains(search));
            }

            // Lọc theo trạng thái 
            if (status != "all")
            {
                switch (status.ToLower())
                {
                    case "pending":
                        ordersQuery = ordersQuery.Where(o => (o.Status.ToLower() == "pending" || o.Status.ToLower() == "chờ xử lý") && o.IsCancel == false);
                        break;
                    case "processing":
                        ordersQuery = ordersQuery.Where(o => (o.Status.ToLower() == "processing" || o.Status.ToLower() == "đang xử lý") && o.IsCancel == false);
                        break;
                    case "shipping":
                        ordersQuery = ordersQuery.Where(o => (o.Status.ToLower() == "shipping" || o.Status.ToLower() == "shipped" || o.Status.ToLower() == "đang giao") && o.IsCancel == false);
                        break;
                    case "completed":
                        ordersQuery = ordersQuery.Where(o => (o.Status.ToLower() == "completed" || o.Status.ToLower() == "delivered" || o.Status.ToLower() == "hoàn thành" || o.Status.ToLower() == "đã giao") && o.IsCancel == false);
                        break;
                    case "cancelled":
                        ordersQuery = ordersQuery.Where(o => o.IsCancel == true);
                        break;
                    default:
                        ordersQuery = ordersQuery.Where(o => o.Status.ToLower() == status.ToLower() && o.IsCancel == false);
                        break;
                }
            }

            var totalOrders = ordersQuery.Count();
            var orders = ordersQuery.OrderByDescending(o => o.OrderDate).Skip((page - 1) * pageSize).Take(pageSize).Select(o => new OrderListViewModel
            {
                OrderId = o.OrderId,
                OrderNo = o.OrderNo,
                CustomerName = o.User.Name,
                CustomerEmail = o.User.Email,
                CustomerPhone = o.User.Mobile,
                OrderDate = o.OrderDate,
                Status = o.IsCancel ? "Cancelled" : o.Status,
                PaymentMethod = o.Payment != null ? o.Payment.PaymentMode : "N/A",
                TotalAmount = o.OrderDetails.Sum(od => od.Total) ?? 0,
                ProductCount = o.OrderDetails.Count(),
                IsCancel = o.IsCancel,
                CouponCode = o.Coupon != null ? o.Coupon.CouponCode : null
            }).ToList();

            ViewBag.Search = search;
            ViewBag.Status = status;
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalOrders / pageSize);
            ViewBag.TotalOrders = totalOrders;

            // Cập nhật ViewBag counts chỉ cho User orders
            var userOrders = db.Orders.Include(o => o.User).Where(o => o.User.RoleId == UserRole.User);
            ViewBag.TotalOrders = userOrders.Count();
            ViewBag.PendingOrders = userOrders.Count(o => o.Status.ToLower() == "pending");
            ViewBag.ProcessingOrders = userOrders.Count(o => o.Status.ToLower() == "processing");
            ViewBag.ShippingOrders = userOrders.Count(o => o.Status.ToLower() == "shipping");
            ViewBag.CompletedOrders = userOrders.Count(o => o.Status.ToLower() == "completed");
            ViewBag.CancelledOrders = userOrders.Count(o => o.IsCancel == true);

            return View(orders);
        }

        public ActionResult Details(int id)
        {
            var order = db.Orders
                .Include(o => o.User)
                .Include(o => o.OrderDetails.Select(od => od.Product.ProductImages))
                .Include(o => o.Payment)
                .Include(o => o.Coupon)
                .Where(o => o.User.RoleId == UserRole.User) // Đảm bảo chỉ xem chi tiết order của User
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            var viewModel = new OrderDetailViewModel
            {
                OrderId = order.OrderId,
                OrderNo = order.OrderNo,
                OrderDate = order.OrderDate,
                Status = order.IsCancel ? "Cancelled" : order.Status,
                IsCancel = order.IsCancel,

                Customer = new CustomerViewModel
                {
                    UserId = order.User.User_id,
                    Name = order.User.Name,
                    Email = order.User.Email,
                    Phone = order.User.Mobile,
                    Address = order.User.Address
                },

                Payment = order.Payment != null ? new PaymentViewModel
                {
                    PaymentMode = order.Payment.PaymentMode,
                    CardNo = order.Payment.CardNo,
                    Name = order.Payment.Name,
                    Address = order.Payment.Address
                } : null,

                Coupon = order.Coupon != null ? new CouponViewModel
                {
                    CouponCode = order.Coupon.CouponCode,
                    DiscountType = order.Coupon.DiscountType.ToString(),
                    DiscountValue = order.Coupon.DiscountValue
                } : null,

                // Tính toán lại Order Items với logic đúng
                OrderItems = order.OrderDetails.Select(od => {
                    var itemTotal = od.Product.Price * (od.Quantity ?? 0);
                    var itemDiscount = od.Discount ?? 0;
                    var finalItemTotal = itemTotal - itemDiscount;

                    // Cập nhật lại database nếu Total hiện tại khác với tính toán
                    if (od.Total != finalItemTotal)
                    {
                        od.Total = finalItemTotal;
                        // Lưu thay đổi vào database
                        try
                        {
                            db.SaveChanges();
                        }
                        catch (Exception ex)
                        {
                            // Log error but continue
                            System.Diagnostics.Debug.WriteLine($"Error updating OrderDetail Total: {ex.Message}");
                        }
                    }

                    return new OrderItemViewModel
                    {
                        ProductId = od.Product.ProductId,
                        ProductName = od.Product.ProductName,
                        ProductImage = od.Product.ProductImages.FirstOrDefault(pi => pi.DefaultImage == true)?.ImageUrl
                        ?? od.Product.ProductImages.FirstOrDefault()?.ImageUrl
                        ?? "/Admin_Template/assets/images/no_image.png",
                        Price = od.Product.Price,
                        Quantity = od.Quantity ?? 0,
                        Discount = itemDiscount,
                        Total = finalItemTotal // Sử dụng giá trị đã tính toán
                    };
                }).ToList()
            };

            // Tính SubTotal từ các item đã được tính toán lại
            viewModel.SubTotal = viewModel.OrderItems.Sum(item => item.Total);

            // Tính discount amount từ coupon
            if (viewModel.Coupon != null)
            {
                if (viewModel.Coupon.DiscountType == "Percentage")
                {
                    viewModel.DiscountAmount = viewModel.SubTotal * (viewModel.Coupon.DiscountValue / 100);
                }
                else
                {
                    viewModel.DiscountAmount = viewModel.Coupon.DiscountValue;
                }
            }

            viewModel.FinalTotal = viewModel.SubTotal - viewModel.DiscountAmount;
            return View(viewModel);
        }

        // POST: Update Order Status
        [HttpPost]
        public ActionResult UpdateStatus(int orderId, string newStatus)
        {
            try
            {
                // Đảm bảo chỉ cập nhật order của User
                var order = db.Orders
                    .Include(o => o.User)
                    .Where(o => o.User.RoleId == UserRole.User)
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng !" });
                }
                if (order.IsCancel)
                {
                    return Json(new { success = false, message = "Không thể cập nhật đơn hàng đã bị hủy" });
                }

                order.Status = newStatus;
                db.SaveChanges();

                return Json(new { success = true, message = "Cập nhật trạng thái đơn hàng thành công " });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra:" + ex.Message });
            }
        }

        //POST : Cancel Order
        [HttpPost]
        public ActionResult Cancel(int orderId)
        {
            try
            {
                // Đảm bảo chỉ hủy order của User
                var order = db.Orders
                    .Include(o => o.User)
                    .Where(o => o.User.RoleId == UserRole.User)
                    .FirstOrDefault(o => o.OrderId == orderId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng" });
                }

                if (order.Status == "Completed" || order.Status == "Shipping")
                {
                    return Json(new { success = false, message = "Không thể hủy đơn hàng đã đặt hàng hoặc đang giao" });
                }
                order.IsCancel = true;
                order.Status = "Cancelled";
                db.SaveChanges();

                return Json(new { success = true, message = "Hủy đơn hàng thành công" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Có lỗi xảy ra:" + ex.Message });
            }
        }

        [HttpGet]
        public ActionResult GetDashboardData()
        {
            try
            {
                // Lọc chỉ lấy đơn hàng từ User có Role = User
                var userOrders = db.Orders
                    .Include(o => o.User)
                    .Where(o => o.User.RoleId == UserRole.User);

                var dashboardData = new
                {
                    TotalOrders = userOrders.Count(),
                    PendingOrders = userOrders.Count(o => o.Status.ToLower() == "pending" || o.Status.ToLower() == "chờ xử lý"),
                    ProcessingOrders = userOrders.Count(o => o.Status.ToLower() == "processing" || o.Status.ToLower() == "đang xử lý"),

                    // CẬP NHẬT: Thống nhất logic đếm trạng thái shipping
                    ShippingOrders = userOrders.Count(o => !o.IsCancel &&
                        (o.Status.ToLower() == "shipping" ||
                         o.Status.ToLower() == "shipped" ||
                         o.Status.ToLower() == "đang giao")),

                    CompletedOrders = userOrders.Count(o => o.Status.ToLower() == "completed" ||
                        o.Status.ToLower() == "delivered" ||
                        o.Status.ToLower() == "hoàn thành" ||
                        o.Status.ToLower() == "đã giao"),

                    CancelledOrders = userOrders.Count(o => o.IsCancel == true),

                    // Tính doanh thu chỉ từ đơn hàng của User
                    TotalRevenue = userOrders.SelectMany(o => o.OrderDetails).Sum(od => od.Total) ?? 0
                };

                return Json(dashboardData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        //GET: ExportExcel
        public ActionResult ExportExcel(string status = "all", string search = "")
        {
            return RedirectToAction("List", new { status, search });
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