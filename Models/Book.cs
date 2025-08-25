using System.ComponentModel.DataAnnotations;

namespace BookLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Title { get; set; }

        [Required, StringLength(100)]
        public string Author { get; set; }

        [Required, RegularExpression(@"\d{3}-\d{10}", ErrorMessage = "ISBN must be in format 978-XXXXXXXXXX")]
        public string ISBN { get; set; }

        [Range(1800, 2025)]
        public int PublicationYear { get; set; }
    }
}

