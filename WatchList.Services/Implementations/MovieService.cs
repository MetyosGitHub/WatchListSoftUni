using Microsoft.EntityFrameworkCore;
using WatchList.Data;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Movie;

namespace WatchList.Services.Implementations
{
    public class MovieService : IMovieService
    {
        private readonly WatchListDbContext dbContext;

        public MovieService(WatchListDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<(IEnumerable<MovieAllViewModel> Movies, int TotalMovies)>
             GetAllAsync(
                string? searchTerm = null,
                int? genreId = null,
                string sorting = "Title",
                int currentPage = 1,
                int moviesPerPage = 12)
        {
            var query = dbContext.Movies
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(m =>
                    m.Title.Contains(searchTerm));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m =>
                    m.MovieGenres.Any(mg => mg.GenreId == genreId.Value));
            }

            query = sorting switch
            {
                "Newest" => query
                    .OrderByDescending(m => m.ReleaseYear)
                    .ThenBy(m => m.Title),

                "Oldest" => query
                    .OrderBy(m => m.ReleaseYear)
                    .ThenBy(m => m.Title),

                "Rating" => query
                    .OrderByDescending(m =>
                        m.Reviews.Average(r => (double?)r.Rating))
                    .ThenBy(m => m.Title),

                _ => query.OrderBy(m => m.Title)
            };

            int totalMovies = await query.CountAsync();

            int totalPages = (int)Math.Ceiling(
                (double)totalMovies / moviesPerPage);

            currentPage = Math.Clamp(
                currentPage, 1, Math.Max(1, totalPages));

            var movies = await query
                .Skip((currentPage - 1) * moviesPerPage)
                .Take(moviesPerPage)
                .Select(m => new MovieAllViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseYear = m.ReleaseYear,
                    Duration = m.Duration,
                    ImageUrl = m.ImageUrl,
                    Director = m.Director.Name,
                    Genres = m.MovieGenres
                        .Select(mg => mg.Genre.Name)
                        .ToList(),
                    AverageRating = m.Reviews
                        .Average(r => (double?)r.Rating),
                    ReviewsCount = m.Reviews.Count()
                })
                .ToListAsync();
            return (movies, totalMovies);
        }
        public async Task<MovieDetailsViewModel?> GetDetailsAsync(int id)
        {
            return await dbContext.Movies
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MovieDetailsViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    Description = m.Description,
                    ReleaseYear = m.ReleaseYear,
                    Duration = m.Duration,
                    ImageUrl = m.ImageUrl,
                    Director = m.Director.Name,
                    Genres = m.MovieGenres
                        .Select(mg => mg.Genre.Name)
                        .ToList(),
                    AverageRating = m.Reviews
                        .Average(r => (double?)r.Rating),
                    ReviewsCount = m.Reviews.Count()
                })
                .FirstOrDefaultAsync();
        }
        public async Task<IEnumerable<GenreViewModel>> GetGenresAsync()
        {
            return await dbContext.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new GenreViewModel
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<MovieAllViewModel>> GetTopMoviesAsync()
        {
            return await dbContext.Movies
                .AsNoTracking()
                .Where(m => m.Reviews.Any())
                .OrderByDescending(m => m.Reviews.Average(r => (double)r.Rating))
                .ThenByDescending(m => m.Reviews.Count())
                .ThenBy(m => m.Title)
                .Take(10)
                .Select(m => new MovieAllViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseYear = m.ReleaseYear,
                    Duration = m.Duration,
                    ImageUrl = m.ImageUrl,
                    Director = m.Director.Name,
                    Genres = m.MovieGenres
                        .Select(mg => mg.Genre.Name)
                        .ToList(),
                    AverageRating = m.Reviews.Average(r => (double?)r.Rating),
                    ReviewsCount = m.Reviews.Count()
                })
                .ToListAsync();
        }
    }
}