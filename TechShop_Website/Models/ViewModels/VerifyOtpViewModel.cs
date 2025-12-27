using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace TechShop_Website.Models.ViewModels
{
    public class VerifyOtpViewModel
    {
        [Required(ErrorMessage ="OTP code is required")]
        public string OtpCode { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}