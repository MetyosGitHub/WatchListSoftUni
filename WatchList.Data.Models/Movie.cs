using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static WatchList.Common.EntityValidationConstants.Movie;

namespace WatchList.Data.Models
{
    public class Movie
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(TitleMaxLength)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(DescriptionMaxLength)]
        public string Description { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public int Duration { get; set; }

        [Required]
        [MaxLength(ImageUrlMaxLength)]
        public string ImageUrl { get; set; } = null!;

        public int DirectorId { get; set; }

        [ForeignKey(nameof(DirectorId))]
        public Director Director { get; set; } = null!;

        public ICollection<MovieGenre> MovieGenres { get; set; }
            = new List<MovieGenre>();
        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public ICollection<WatchlistItem> WatchlistItems { get; set; }
            = new List<WatchlistItem>();

    }
}