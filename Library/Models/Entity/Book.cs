using System.ComponentModel.DataAnnotations;

namespace Library.Models.Entity
{
    public class Book
    {
        [Key]
        public Guid BookId { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Required]
        public string Genre { get; set; }

        [Required]
        public string Cover { get; set; }
        [Required]
        public string Plot { get; set; }

        [Required]
        public DateTime ReleaseYear { get; set; }

        public bool Available { get; set; }



    }
}
