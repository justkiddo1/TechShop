using System.Web;
using System.Collections.Generic;
using TechShop_Website.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace TechShop_Website.Models.ViewModels
{
    public class ProductViewModel
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
        public List<Brand> Brands { get; set; }
        public ProductFormModel Form { get; set; }

        public ProductViewModel()
        {
            Products = new List<Product>();
            Categories = new List<Category>();
            Brands = new List<Brand>();
            Form = new ProductFormModel();
        }
    }

    public class ProductFormModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(255, ErrorMessage = "Tên sản phẩm không được vượt quá 255 ký tự")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm không được để trống")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn 0")]
        [Display(Name = "Giá (VND)")]
        public decimal Price { get; set; }

        [Display(Name = "Số lượng tồn kho")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Danh mục không được để trống")]
        [Display(Name = "Danh mục")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Thương hiệu không được để trống")]
        [Display(Name = "Thương hiệu")]
        public int? BrandId { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự")]
        [Display(Name = "Mô tả sản phẩm")]
        public string Description { get; set; }

        [Display(Name = "Hình ảnh sản phẩm")]
        public IEnumerable<HttpPostedFileBase> ImageFiles { get; set; }

        public List<ProductImages> ExistingImages { get; set; }

        public ProductFormModel()
        {
            ExistingImages = new List<ProductImages>();
            Quantity = 0;
        }
    }
}