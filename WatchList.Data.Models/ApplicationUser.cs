using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using static WatchList.Common.EntityValidationConstants.ApplicationUser;

namespace WatchList.Data.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public ICollection<WatchlistItem> WatchlistItems { get; set; }
            = new List<WatchlistItem>();

        [MaxLength(DisplayNameMaxLength)]
        public string? DisplayName { get; set; }
    }
}