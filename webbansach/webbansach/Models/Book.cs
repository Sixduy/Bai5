using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webbansach.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sách")]
        [StringLength(150)]
        [Display(Name = "Tên sách")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên tác giả")]
        [StringLength(150)]
        [Display(Name = "Tác giả")]
        public string Author { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá tiền")]
        [Range(1000, double.MaxValue, ErrorMessage = "Giá tiền phải lớn hơn 1000 VNĐ")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }


        [Required(ErrorMessage = "Vui lòng nhập mô tả")]
        [StringLength(400)]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        [StringLength(200)]
        public string? Image { get; set; } // Lưu tên file ảnh

        [NotMapped] // Không lưu cột này vào DB
        [Display(Name = "Ảnh bìa")]
        public IFormFile ImageUpload { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chủ đề")]
        [Display(Name = "Chủ đề")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Category Category { get; set; }
    }
}
