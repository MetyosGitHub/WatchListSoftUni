namespace WatchList.Web.ViewModels.Watchlist
{
    public class WatchlistItemViewModel
    {
        public int MovieId { get; set; }

        public string Title { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;

        public int ReleaseYear { get; set; }

        public DateTime AddedOn { get; set; }

        public bool IsWatched { get; set; }

        public double? AverageRating { get; set; }
    }
}