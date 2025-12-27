using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Security.Cryptography;
using System.Text;
using System.IO;

namespace TechShop_Website.Helper
{
    public static class Utils
    {
        public static bool IsValidImageExtension(string fileName)
        {
            string extension = Path.GetExtension(fileName).ToLower();
            return extension == ".jpg" || extension == ".png" || extension == ".jpeg";
        }

        public static string GetUniqueId()
        {
            return Guid.NewGuid().ToString("N");
        }

        public static string GetImageUrl(string imagePath)
        {
            return string.IsNullOrEmpty(imagePath) ? "/Images/no_image.png" : "/" + imagePath.Replace("\\", "/");
        }
    }
}