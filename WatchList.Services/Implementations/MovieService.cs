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

        public async Task<IEnumerable<MovieAllViewModel>> GetAllAsync()
        {
            return await dbContext.Movies
                .AsNoTracking()
                .OrderBy(m => m.Title)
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
        }
    }
}