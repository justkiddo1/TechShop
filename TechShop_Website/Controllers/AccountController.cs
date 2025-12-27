using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using TechShop_Website.Data;
using TechShop_Website.Helper;
using TechShop_Website.Models.Entities;
using TechShop_Website.Models.ViewModels;
using System.Configuration;
using BCrypt.Net; 

namespace TechShop_Website.Controllers
{
    public class AccountController : Controller
    {
        private readonly TechShopDbContext db = new TechShopDbContext();

        // --- REGISTER ---
        public ActionResult Register()
        {
            var model = new UserRegisterViewModel
            {
                RoleId = UserRole.User
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(UserRegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                if (db.Users.Any(u => u.UserName == model.UserName))
                {
                    ModelState.AddModelError("UserName", "Username already exists");
                    return View(model);
                }
                if (db.Users.Any(u => u.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "Email is already registered.");
                    return View(model);
                }

                string imagePath = null;
                if (model.ImageFile != null && model.ImageFile.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(model.ImageFile.FileName).ToLower();
                    if (!allowedExtensions.Contains(extension))
                    {
                        ModelState.AddModelError("ImageFile", "Only .jpg, .jpeg, or .png files are allowed.");
                        return View(model);
                    }

                    string fileName = Guid.NewGuid().ToString() + extension;
                    imagePath = "/Uploads/UserImages/" + fileName;
                    string fullPath = Server.MapPath(imagePath);
                    model.ImageFile.SaveAs(fullPath);
                }

                string otp = new Random().Next(100000, 999999).ToString();

                Session["RegisterOTP"] = otp;
                Session["PendingUser"] = new Models.Entities.User
                {
                    Name = model.Name,
                    UserName = model.UserName,
                    Mobile = model.Mobile,
                    Email = model.Email,
                    Address = model.Address,
                    PostCode = model.PostCode,
                    Password = BCrypt.Net.BCrypt.HashPassword(model.Password), 
                    RoleId = UserRole.User,
                    CreatedDate = DateTime.Now,
                    IsActive = true,
                    IsEmailVerified = false // chưa xác thực OTP
                };

                try
                {
                    EmailHelper.SendOtpEmail(model.Email, otp);
                    return RedirectToAction("VerifyOtp");
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Unable to send OTP email. Please try again later.");
                    return View(model);
                }
            }
            return View(model);
        }

        // --- OTP VERIFY ---
        public ActionResult VerifyOtp()
        {
            return View();
        }

        [HttpPost]
        public ActionResult VerifyOtp(string otpInput)
        {
            string sessionOtp = Session["RegisterOTP"] as string;
            if (otpInput == sessionOtp && Session["PendingUser"] is Models.Entities.User user)
            {
                user.IsEmailVerified = true; // sau khi OTP thành công thì xác thực email
                db.Users.Add(user);
                db.SaveChanges();

                Session.Remove("RegisterOTP");
                Session.Remove("PendingUser");

                TempData["SuccessMessage"] = "Registration successful.";
                return RedirectToAction("Login", "Account");
            }

            ModelState.AddModelError("", "Invalid OTP.");
            return View();
        }

        // --- LOGIN ---
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string UserName, string Password)
        {
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            {
                ModelState.AddModelError("", "Username and Password are required");
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.UserName == UserName && u.IsActive);
            if (user == null || !BCrypt.Net.BCrypt.Verify(Password, user.Password))
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View();
            }

            if (!user.IsEmailVerified)
            {
                ModelState.AddModelError("", "Your email is not verified yet.");
                return View();
            }

            user.LastLoginDate = DateTime.Now;
            db.SaveChanges();

            Session["LoggedInUser"] = user;
            FormsAuthentication.SetAuthCookie(user.UserName, false);

            if (user.RoleId == UserRole.Admin)
            {
                return RedirectToAction("Admin_Index", "Admin");
            }
            else if (user.RoleId == UserRole.Employee)
            {
                return RedirectToAction("Admin_Index", "Admin"); 
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        // --- FORGOT PASSWORD ---
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Please enter your email.");
                return View();
            }

            var user = db.Users.FirstOrDefault(u => u.Email == email);
            if (user == null)
            {
                ModelState.AddModelError("", "This email is not registered.");
                return View();
            }

            string token = Guid.NewGuid().ToString();
            user.PasswordResetToken = token;
            user.ResetTokenExpiry = DateTime.Now.AddMinutes(30);
            db.SaveChanges();

            var resetLink = Url.Action("ResetPassword", "Account", new { email = user.Email, token = token }, Request.Url.Scheme);

            try
            {
                var emailUsername = ConfigurationManager.AppSettings["EmailUsername"];
                var emailPassword = ConfigurationManager.AppSettings["EmailPassword"];

                MailMessage mail = new MailMessage(emailUsername, user.Email);
                mail.Subject = "Reset Password";
                mail.Body = $"Click the link to reset your password: {resetLink}";

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(emailUsername, emailPassword),
                    EnableSsl = true
                };
                smtp.Send(mail);

                ViewBag.Message = "Password reset link has been sent to your email.";
            }
            catch
            {
                ModelState.AddModelError("", "Unable to send email.");
            }

            return View();
        }

        // --- RESET PASSWORD ---
        [HttpGet]
        public ActionResult ResetPassword(string email, string token)
        {
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordResetToken == token && u.ResetTokenExpiry > DateTime.Now);
            if (user == null)
            {
                return HttpNotFound("Invalid or expired token");
            }

            var model = new ResetPasswordViewModel
            {
                Email = email,
                Token = token
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid || model.NewPassword != model.ConfirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match");
                return View(model);
            }

            var user = db.Users.FirstOrDefault(u => u.Email == model.Email && u.PasswordResetToken == model.Token && u.ResetTokenExpiry > DateTime.Now);
            if (user == null)
            {
                return HttpNotFound("Invalid or expired token");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(model.NewPassword); // hash lại pass
            user.PasswordResetToken = null;
            user.ResetTokenExpiry = null;

            db.SaveChanges();

            TempData["SuccessMessage"] = "Password reset successful";
            return RedirectToAction("Login");
        }
    }
}
