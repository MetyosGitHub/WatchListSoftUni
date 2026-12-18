namespace WatchList.Web.ViewModels.Admin.Movie
{
    public class AdminMovieViewModel
    {
        public int Id { get; set; }

        public string Title { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public string Director { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;

        public int ReviewsCount { get; set; }

        public int WatchlistCount { get; set; }
    }
}