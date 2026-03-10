using System.ComponentModel.DataAnnotations;

namespace webbansach.Models
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }


        [Required(ErrorMessage = "Tên chủ đề không được để trống")]
        [StringLength(100)]
        [Display(Name = "Tên chủ đề")]
        public string CategoryName { get; set; }

        // Navigation property
        public ICollection<Book> Books { get; set; }
    }
}
