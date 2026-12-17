namespace WatchList.Web.ViewModels.Profile
{
    public class ProfileReviewViewModel
    {
        public int MovieId { get; set; }

        public string MovieTitle { get; set; } = null!;

        public string ImageUrl { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int Rating { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool ContainsSpoilers { get; set; }
    }
}