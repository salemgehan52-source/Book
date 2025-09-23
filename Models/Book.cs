using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم الكتاب مطلوب")]
        [StringLength(200)]
        public string Title { get; set; }

        [Required(ErrorMessage = "اسم المؤلف مطلوب")]
        [StringLength(100)]
        public string Author { get; set; }

        [Range(1, 2100, ErrorMessage = "السنة غير صالحة")]
        public int Year { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}
