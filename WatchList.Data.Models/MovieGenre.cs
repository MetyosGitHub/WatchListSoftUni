using System.ComponentModel.DataAnnotations.Schema;

namespace WatchList.Data.Models
{
    public class MovieGenre
    {
        public int MovieId { get; set; }

        [ForeignKey(nameof(MovieId))]
        public Movie Movie { get; set; } = null!;

        public int GenreId { get; set; }

        [ForeignKey(nameof(GenreId))]
        public Genre Genre { get; set; } = null!;
    }
}