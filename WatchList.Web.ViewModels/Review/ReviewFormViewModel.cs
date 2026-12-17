using System.ComponentModel.DataAnnotations;
using static WatchList.Common.EntityValidationConstants.Review;

namespace WatchList.Web.ViewModels.Review
{
    public class ReviewFormViewModel
    {
        public int MovieId { get; set; }

        public string? MovieTitle { get; set; }

        [Required]
        [StringLength(ContentMaxLength,
            MinimumLength = ContentMinLength)]
        [Display(Name = "Review")]
        public string Content { get; set; } = null!;

        [Required]
        [Range(RatingMinValue, RatingMaxValue)]
        public int Rating { get; set; }

        [Display(Name = "Contains spoilers")]
        public bool ContainsSpoilers { get; set; }
    }
}