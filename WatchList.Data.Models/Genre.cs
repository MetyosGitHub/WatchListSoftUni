using System.ComponentModel.DataAnnotations;
using static WatchList.Common.EntityValidationConstants.Genre;

namespace WatchList.Data.Models
{
    public class Genre
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        public ICollection<MovieGenre> MovieGenres { get; set; }
            = new List<MovieGenre>();
    }
}