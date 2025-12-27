using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int User_id { get; set; }

        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Username must be between 4-50 characters")]
        [Index(IsUnique = true)]
        [Display(Name = "Username")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Mobile number is required")]
        [StringLength(11, ErrorMessage = "Mobile number cannot exceed 11 characters")]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "Mobile number can only contain digits")]
        [DataType(DataType.PhoneNumber)]
        [Display(Name = "Mobile Number")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Email address is required")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [Index(IsUnique = true)]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; }

        [StringLength(20, ErrorMessage = "Post code cannot exceed 20 characters")]
        [Display(Name = "Postal Code")]
        public string PostCode { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$",
            ErrorMessage = "Password must contain at least one uppercase, one lowercase, and one digit")]
        public string Password { get; set; }

        [StringLength(255)]
        [Display(Name = "Profile Image")]
        public string ImageUrl { get; set; }

        [NotMapped]
        [DataType(DataType.Upload)]
        [Display(Name = "Upload Profile Image")]
        public HttpPostedFileBase ImageFile { get; set; }

        // Foreign Key to Role - sử dụng enum
        [Required]
        [Display(Name = "User Role")]
        public UserRole RoleId { get; set; }

        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }

        [Display(Name = "Account Active")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Email Verified")]
        public bool IsEmailVerified { get; set; } = false;

        [DataType(DataType.DateTime)]
        [Display(Name = "Registration Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [DataType(DataType.DateTime)]
        [Display(Name = "Last Login")]
        public DateTime? LastLoginDate { get; set; }

        // For password reset functionality
        [StringLength(255)]
        public string PasswordResetToken { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ResetTokenExpiry { get; set; }

        // For email verification
        [StringLength(255)]
        public string EmailVerificationToken { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? EmailTokenExpiry { get; set; }

        // Navigation properties
        public virtual ICollection<Cart> Carts { get; set; } = new HashSet<Cart>();
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
        public virtual ICollection<ReviewProduct> ReviewProducts { get; set; } = new HashSet<ReviewProduct>();
    }
}