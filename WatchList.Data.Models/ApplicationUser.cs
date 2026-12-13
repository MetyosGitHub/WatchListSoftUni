using Microsoft.AspNetCore.Identity;

namespace WatchList.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public ICollection<WatchlistItem> WatchlistItems { get; set; }
            = new List<WatchlistItem>();
    }
}