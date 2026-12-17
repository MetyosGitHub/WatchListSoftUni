using WatchList.Web.ViewModels.Review;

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
        public IEnumerable<ReviewViewModel> Reviews { get; set; }
            = new List<ReviewViewModel>();

        public bool HasReviewed { get; set; }
    }
}