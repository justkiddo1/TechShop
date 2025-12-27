using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("Brand")]
    public class Brand
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Brand_Id { get; set; }

        [Required]
        [StringLength(255)]
        [Display(Name = "Tên thương hiệu")]
        public string Name { get; set; }

        [StringLength(500)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [StringLength(100)]
        [Display(Name = "Xuất xứ")]
        public string CountryOfOrigin { get; set; }

        [StringLength(500)]
        [Display(Name = "Website")]
        [Url(ErrorMessage = "URL không hợp lệ")]
        public string Website { get; set; }

        public virtual ICollection<Product> Products { get; set; }

        public Brand()
        {
            Products = new HashSet<Product>();
        }

    }
}