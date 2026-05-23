namespace bai5._2380614610.Models
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Tên chủ đề không được để trống")]
        [StringLength(100, ErrorMessage = "Tên chủ đề không được quá 100 ký tự")]
        [Display(Name = "Chủ đề")]
        public string CategoryName { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
