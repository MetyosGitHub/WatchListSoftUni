namespace WatchList.Web.ViewModels.Profile
{
    public class ProfileViewModel
    {
        public string UserId { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public int ReviewsCount { get; set; }

        public int WatchedMoviesCount { get; set; }

        public string? FavoriteGenre { get; set; }

        public IEnumerable<ProfileReviewViewModel> Reviews { get; set; }
            = new List<ProfileReviewViewModel>();
    }
}