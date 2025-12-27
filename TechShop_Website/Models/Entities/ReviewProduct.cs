using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechShop_Website.Models.Entities
{
    [Table("ReviewProduct")]
    public class ReviewProduct
    {
        [Key]
        [Column("Review_id")]
        public int ReviewId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
        [Column("Rating")]
        [Display(Name = "Đánh giá")]
        public int Rating { get; set; }

        [StringLength(1000)]
        [Column("Comment")]
        [Display(Name = "Bình luận")]
        public string Comment { get; set; }

        [Column("ReviewImage")]
        [Display(Name = "Hình ảnh đánh giá")]
        public string ReviewImage { get; set; }

        [Column("CreatedDate")]
        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        // Khóa ngoại
        [Required]
        [Column("Product_id")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required]
        [Column("User_id")]
        [Display(Name = "Người dùng")]
        public int UserId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [NotMapped]
        [Display(Name = "File hình ảnh")]
        public HttpPostedFileBase ImageFile { get; set; }

        public ReviewProduct()
        {
            CreatedDate = DateTime.Now;
        }
    }
}