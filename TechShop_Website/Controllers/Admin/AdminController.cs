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
using TechShop_Website.Filters;

namespace TechShop_Website.Controllers
{
    [AdminAuthorize]
    public class AdminController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // GET: Admin
        public ActionResult Admin_Index()
        {
            return View();
        }

        // GET: /Admin/CreateUser
        public ActionResult CreateUser()
        {
            LoadRolesDropDown();
            return View();
        }

        // POST: /Admin/CreateUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CreateUser(UserRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra UserName
                if (db.Users.Any(u => u.UserName == model.UserName))
                {
                    ModelState.AddModelError("UserName", "UserName already exists.");
                    LoadRolesDropDown(model.RoleId);
                    return View(model);
                }

                // Kiểm tra Email
                if (db.Users.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    LoadRolesDropDown(model.RoleId);
                    return View(model);
                }

                // Upload ảnh nếu có
                string imagePath = null;
                if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();

                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only .jpg, .jpeg, or .png files are allowed.");
                        LoadRolesDropDown(model.RoleId);
                        return View(model);
                    }

                    string fileName = Guid.NewGuid() + extension;
                    imagePath = "/Uploads/UserImages/" + fileName;
                    string fullPath = Server.MapPath(imagePath);
                    model.ImageFile.SaveAs(fullPath);
                }

                // Xác định Role
                UserRole assignedRole = UserRole.User;
                var currentUser = Session["LoggedInUser"] as Models.Entities.User;
                if (currentUser != null && currentUser.RoleId == UserRole.Admin)
                {
                    assignedRole = model.RoleId;
                }

                // Hash password trước khi lưu
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(model.Password);

                var newUser = new Models.Entities.User
                {
                    Name = model.Name,
                    UserName = model.UserName,
                    Mobile = model.Mobile,
                    Email = model.Email,
                    Address = model.Address,
                    PostCode = model.PostCode,
                    Password = hashedPassword,
                    ImageUrl = imagePath,
                    RoleId = assignedRole,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                try
                {
                    db.Users.Add(newUser);
                    db.SaveChanges();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    foreach (var eve in ex.EntityValidationErrors)
                    {
                        foreach (var ve in eve.ValidationErrors)
                        {
                            ModelState.AddModelError(ve.PropertyName, ve.ErrorMessage);
                        }
                    }
                    LoadRolesDropDown(model.RoleId);
                    return View(model);
                }

                TempData["SuccessMessage"] = "User account created successfully";
                return RedirectToAction("Authorization");
            }

            LoadRolesDropDown(model.RoleId);
            return View(model);
        }

        /// <summary>
        /// Helper để load dropdown Role
        /// </summary>
        private void LoadRolesDropDown(UserRole? selected = null)
        {
            // Chỉ lấy Admin và Employee
            var roles = Enum.GetValues(typeof(UserRole))
                .Cast<UserRole>()
                .Where(r => r == UserRole.Admin || r == UserRole.Employee)
                .Select(r => new { ID = r, Name = r.ToString() });

            ViewBag.RoleId = new SelectList(roles, "ID", "Name", selected);
        }


        // GET: /Admin/UserList
        public ActionResult Authorization()
        {
            var currentUser = Session["LoggedInUser"] as Models.Entities.User;
            if (currentUser != null && currentUser.RoleId == UserRole.Employee)
            {
                TempData["ErrorMessage"] = "Bạn không có quyền truy cập chức năng này.";
                return RedirectToAction("Admin_Index");
            }
            // Lấy Role là Admin và Employee
            var users = db.Users.Include("Role")
                .Where(u => u.RoleId == UserRole.Admin || u.RoleId == UserRole.Employee)
                .ToList();
            return View(users);
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        // POST: /Admin/UpdateUserRole
        [HttpPost]
        public ActionResult UpdateUserRole(int User_id, UserRole RoleId)
        {
            var currentUser = Session["LoggedInUser"] as Models.Entities.User;

            // Kiểm tra nếu người dùng đang cập nhật chính là người dùng admin gốc
            if (currentUser != null && currentUser.User_id == User_id && currentUser.RoleId == UserRole.Admin)
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi quyền của chính mình.";
                return RedirectToAction("Authorization");
            }

            var user = db.Users.Find(User_id);
            if (user != null)
            {
                user.RoleId = RoleId;
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Cập nhật quyền người dùng " + user.UserName + " thành công.";
            }
            return RedirectToAction("Authorization");
        }

        // Action cho phép cập nhật hàng loạt người dùng (nếu bạn muốn sử dụng)
        [HttpPost]
        public ActionResult BulkUpdateUserRole(List<int> selectedUserIds, UserRole roleId)
        {
            if (selectedUserIds == null || !selectedUserIds.Any())
            {
                TempData["ErrorMessage"] = "Vui lòng chọn ít nhất một người dùng để cập nhật.";
                return RedirectToAction("Authorization");
            }

            var currentUser = Session["LoggedInUser"] as Models.Entities.User;
            var usersToUpdate = db.Users.Where(u => selectedUserIds.Contains(u.User_id)).ToList();

            if (currentUser != null && usersToUpdate.Any(u => u.User_id == currentUser.User_id && u.RoleId == UserRole.Admin))
            {
                TempData["ErrorMessage"] = "Bạn không thể thay đổi quyền của chính mình trong cập nhật hàng loạt.";
                return RedirectToAction("Authorization");
            }

            foreach (var userId in selectedUserIds)
            {
                var user = usersToUpdate.FirstOrDefault(u => u.User_id == userId);
                if (user != null)
                {
                    user.RoleId = roleId;
                }
            }

            db.SaveChanges();
            TempData["SuccessMessage"] = $"Cập nhật quyền cho {selectedUserIds.Count} người dùng thành công.";

            return RedirectToAction("Authorization");
        }

        public ActionResult UpdateRoleView(int userId)
        {
            var user = db.Users.Include("Role").FirstOrDefault(u => u.User_id == userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Người dùng không tồn tại.";
                return RedirectToAction("Authorization");
            }

            var allUsers = db.Users.Include("Role").ToList();
            var viewModel = new UpdateUserRoleViewModel
            {
                UserToUpdate = user,
                // Chỉ lấy role Admin và Employee
                AdminUsers = allUsers.Where(u => u.RoleId == UserRole.Admin).ToList(),
                EmployeeUsers = allUsers.Where(u => u.RoleId == UserRole.Employee).ToList(),
                // Không cần GeneralUsers nữa, hoặc để rỗng
                GeneralUsers = new List<TechShop_Website.Models.Entities.User>(),
                Roles = Enum.GetValues(typeof(UserRole))
                            .Cast<UserRole>()
                            .Where(r => r == UserRole.Admin || r == UserRole.Employee)
                            .ToList()
            };

            if (user.User_id == 1 && user.RoleId == UserRole.Admin)
            {
                ViewBag.IsRootAdmin = true;
            }
            else
            {
                ViewBag.IsRootAdmin = false;
            }

            return View(viewModel);
        }
    }
}