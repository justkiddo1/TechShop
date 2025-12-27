using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace TechShop_Website.Helper
{
    public static class EmailHelper
    {
        public static void SendOtpEmail(string toEmail, string otp)
        {
            var fromEmail = ConfigurationManager.AppSettings["EmailUsername"];
            var fromPassword = ConfigurationManager.AppSettings["EmailPassword"];

            MailMessage mail = new MailMessage();
            mail.From = new MailAddress(fromEmail);
            mail.To.Add(toEmail);
            mail.Subject = "Your OTP Code";
            mail.Body = $"Your OTP code is : {otp}";

            SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };

            smtp.Send(mail);
        }
    }
}