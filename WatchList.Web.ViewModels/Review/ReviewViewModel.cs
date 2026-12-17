namespace WatchList.Web.ViewModels.Review
{
    public class ReviewViewModel
    {
        public int Id { get; set; }

        public int MovieId { get; set; }

        public string UserId { get; set; } = null!;

        public string UserName { get; set; } = null!;

        public string Content { get; set; } = null!;

        public int Rating { get; set; }

        public DateTime CreatedOn { get; set; }

        public bool ContainsSpoilers { get; set; }
    }
}