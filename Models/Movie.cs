using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MovieSphere.Models
{
    public class Movie
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Director { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [Display(Name = "Release Date")]
        public DateTime ReleaseDate { get; set; }

        [StringLength(100)]
        public string? Country { get; set; }

        [Required, Range(1, 300)]
        public int DurationMinutes { get; set; }

        [Required, StringLength(50)]
        public string Genre { get; set; } = string.Empty;  // simple string, could be separate table

        [Required, Range(0, 10)]
        [DisplayFormat(DataFormatString = "{0:F1}")]
        public double Rating { get; set; } = 0.0;

        [Required]
        public string Description { get; set; } = string.Empty;

        //[NotMapped]
        //public double AverageRating => Ratings?.Any() == true ? Ratings.Average(r => r.Score) : Rating; // fallback to admin rating

        public string? ImagePath { get; set; }

        public bool IsPublished { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }





        // Navigation properties
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();

        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();

        //public ICollection<Rating> Ratings { get; set; } = new List<Rating>();






    }
}