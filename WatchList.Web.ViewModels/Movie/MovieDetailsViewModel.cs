namespace WatchList.Web.ViewModels.Movie
{
    public class MovieDetailsViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public string Description { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public int Duration { get; set; }

        public string ImageUrl { get; set; } = null!;

        public string Director { get; set; } = null!;

        public IEnumerable<string> Genres { get; set; }
            = new List<string>();

        public double? AverageRating { get; set; }

        public int ReviewsCount { get; set; }

        public bool IsInWatchlist { get; set; }
    }
}