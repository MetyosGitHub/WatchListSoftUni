using System.ComponentModel.DataAnnotations;
using WatchList.Web.ViewModels.Movie;
using static WatchList.Common.EntityValidationConstants.Movie;

namespace WatchList.Web.ViewModels.Admin.Movie
{
    public class MovieFormViewModel
    {
        [Required]
        [StringLength(TitleMaxLength,
            MinimumLength = TitleMinLength)]
        public string Title { get; set; } = null!;

        [Required]
        [StringLength(DescriptionMaxLength,
            MinimumLength = DescriptionMinLength)]
        public string Description { get; set; } = null!;

        [Required]
        [StringLength(ImageUrlMaxLength)]
        [Display(Name = "Image URL")]
        public string ImageUrl { get; set; } = null!;

        [Range(1888, 2100)]
        [Display(Name = "Release Year")]
        public int ReleaseYear { get; set; }

        [Range(DurationMinValue, DurationMaxValue)]
        [Display(Name = "Duration (minutes)")]
        public int Duration { get; set; }

        [Range(1, int.MaxValue)]
        [Display(Name = "Director")]
        public int DirectorId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "Select at least one genre.")]
        [Display(Name = "Genres")]
        public List<int> GenreIds { get; set; } = new();

        public IEnumerable<DirectorSelectViewModel> Directors
        { get; set; } = new List<DirectorSelectViewModel>();

        public IEnumerable<GenreViewModel> Genres
        { get; set; } = new List<GenreViewModel>();
    }
}