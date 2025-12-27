using System;
using System.ComponentModel.DataAnnotations;
using System.Web;
using TechShop_Website.Models.Entities;

namespace TechShop_Website.Models.ViewModels
{
    public class UserRegisterViewModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Tên đầy đủ")]
        public string Name { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; }

        [Required, StringLength(11)]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ!")]
        [Display(Name = "Số điện thoại")]
        public string Mobile { get; set; }

        [Required, StringLength(100)]
        [EmailAddress(ErrorMessage = "Đại chỉ email không hợp lệ")]
        public string Email { get; set; }

        [StringLength(500)]
        [Display(Name = "Đại chỉ")]
        public string Address { get; set; }

        [StringLength(20)]
        [Display(Name = "Mã bưu điện")]
        public string PostCode { get; set; }

        [Required, DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string Password { get; set; }

        [Required, DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Mật khẩu không khớp")]
        [Display(Name = "Xác nhận mật khẩu")]
        public string ConfirmPassword { get; set; }

        // Không Required, mặc định User khi đăng ký
        [Display(Name = "Vai trò")]
        public UserRole RoleId { get; set; } = UserRole.User;

        [Display(Name = "Hình đại diện")]
        public HttpPostedFileBase ImageFile { get; set; }
    }
}
