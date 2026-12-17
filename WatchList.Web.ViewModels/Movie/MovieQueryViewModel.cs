namespace WatchList.Web.ViewModels.Movie
{
    public class MovieQueryViewModel
    {
        public string? SearchTerm { get; set; }

        public int? GenreId { get; set; }

        public string Sorting { get; set; } = "Title";

        public IEnumerable<GenreViewModel> Genres { get; set; }
            = new List<GenreViewModel>();

        public IEnumerable<MovieAllViewModel> Movies { get; set; }
            = new List<MovieAllViewModel>();
    }
}