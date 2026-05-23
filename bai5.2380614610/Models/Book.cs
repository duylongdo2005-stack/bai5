namespace bai5._2380614610.Models
{
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    public class Book
    {
        public int BookId { get; set; }

        [Required(ErrorMessage = "Tên sách không được để trống")]
        [StringLength(200, ErrorMessage = "Tên sách không quá 200 ký tự")]
        [Display(Name = "Tên sách")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Tên tác giả không được để trống")]
        [StringLength(100, ErrorMessage = "Tác giả không quá 100 ký tự")]
        [Display(Name = "Tác giả")]
        public string Author { get; set; } = null!;

        [Required(ErrorMessage = "Giá bán không được để trống")]
        [Range(0, 10000000, ErrorMessage = "Giá bán phải từ 0 đến 10,000,000")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá bán")]
        public decimal Price { get; set; }

        [Display(Name = "Mô tả")]
        public string? Description { get; set; }

        [Display(Name = "Ảnh bìa")]
        public string? ImageCover { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chủ đề")]
        [Display(Name = "Chủ đề")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [Display(Name = "Chủ đề")]
        public Category? Category { get; set; }
    }
}
