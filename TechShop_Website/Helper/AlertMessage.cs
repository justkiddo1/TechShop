using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TechShop_Website.Helper
{
    public class AlertMessage
    {
        public string Type { get; set; } // success, danger, warning , info
        public string Text { get; set; }
    }
}