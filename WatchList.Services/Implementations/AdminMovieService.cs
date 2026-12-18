using Microsoft.EntityFrameworkCore;
using WatchList.Data;
using WatchList.Data.Models;
using WatchList.Services.Interfaces;
using WatchList.Web.ViewModels.Admin.Movie;
using WatchList.Web.ViewModels.Movie;
using System.ComponentModel.DataAnnotations;

namespace WatchList.Services.Implementations
{
    public class AdminMovieService : IAdminMovieService
    {
        private readonly WatchListDbContext dbContext;

        public AdminMovieService(WatchListDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<AdminMovieViewModel>> GetAllAsync()
        {
            return await dbContext.Movies
                .AsNoTracking()
                .OrderBy(m => m.Title)
                .Select(m => new AdminMovieViewModel
                {
                    Id = m.Id,
                    Title = m.Title,
                    ReleaseYear = m.ReleaseYear,
                    Director = m.Director.Name,
                    ImageUrl = m.ImageUrl,
                    ReviewsCount = m.Reviews.Count(),
                    WatchlistCount = m.WatchlistItems.Count()
                })
                .ToListAsync();
        }

        public async Task<MovieFormViewModel> GetAddFormAsync()
        {
            var model = new MovieFormViewModel();

            await PopulateFormAsync(model);

            return model;
        }

        public async Task<MovieFormViewModel?> GetEditFormAsync(int id)
        {
            var model = await dbContext.Movies
                .AsNoTracking()
                .Where(m => m.Id == id)
                .Select(m => new MovieFormViewModel
                {
                    Title = m.Title,
                    Description = m.Description,
                    ImageUrl = m.ImageUrl,
                    ReleaseYear = m.ReleaseYear,
                    Duration = m.Duration,
                    DirectorId = m.DirectorId,
                    GenreIds = m.MovieGenres
                        .Select(mg => mg.GenreId)
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (model == null)
            {
                return null;
            }

            await PopulateFormAsync(model);

            return model;
        }
        public async Task<bool> AddAsync(MovieFormViewModel model)
        {
            if (!await IsValidMovieAsync(model))
            {
                return false;
            }

            var movie = new Movie
            {
                Title = model.Title.Trim(),
                Description = model.Description.Trim(),
                ImageUrl = model.ImageUrl.Trim(),
                ReleaseYear = model.ReleaseYear,
                Duration = model.Duration,
                DirectorId = model.DirectorId
            };

            foreach (int genreId in model.GenreIds.Distinct())
            {
                movie.MovieGenres.Add(new MovieGenre
                {
                    GenreId = genreId
                });
            }

            await dbContext.Movies.AddAsync(movie);
            await dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> EditAsync(int id, MovieFormViewModel model)
        {
            var movie = await dbContext.Movies
                .Include(m => m.MovieGenres)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null || !await IsValidMovieAsync(model))
            {
                return false;
            }

            movie.Title = model.Title.Trim();
            movie.Description = model.Description.Trim();
            movie.ImageUrl = model.ImageUrl.Trim();
            movie.ReleaseYear = model.ReleaseYear;
            movie.Duration = model.Duration;
            movie.DirectorId = model.DirectorId;

            var selectedGenreIds = model.GenreIds
                .Distinct()
                .ToHashSet();

            var genresToRemove = movie.MovieGenres
                .Where(mg => !selectedGenreIds.Contains(mg.GenreId))
                .ToList();

            dbContext.MovieGenres.RemoveRange(genresToRemove);

            var existingGenreIds = movie.MovieGenres
                .Select(mg => mg.GenreId)
                .ToHashSet();

            foreach (int genreId in selectedGenreIds)
            {
                if (!existingGenreIds.Contains(genreId))
                {
                    movie.MovieGenres.Add(new MovieGenre
                    {
                        MovieId = movie.Id,
                        GenreId = genreId
                    });
                }
            }

            await dbContext.SaveChangesAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await dbContext.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return false;
            }

            dbContext.Movies.Remove(movie);
            await dbContext.SaveChangesAsync();

            return true;
        }
        private async Task PopulateFormAsync(MovieFormViewModel model)
        {
            model.Directors = await dbContext.Directors
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .Select(d => new DirectorSelectViewModel
                {
                    Id = d.Id,
                    Name = d.Name
                })
                .ToListAsync();

            model.Genres = await dbContext.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new GenreViewModel
                {
                    Id = g.Id,
                    Name = g.Name
                })
                .ToListAsync();
        }
        private async Task<bool> IsValidMovieAsync(MovieFormViewModel model)
        {
            var validationContext = new ValidationContext(model);

            if (!Validator.TryValidateObject(
                model, validationContext, null, true))
            {
                return false;
            }

            bool directorExists = await dbContext.Directors
                .AnyAsync(d => d.Id == model.DirectorId);

            if (!directorExists)
            {
                return false;
            }

            var genreIds = model.GenreIds.Distinct().ToList();

            int existingGenresCount = await dbContext.Genres
                .CountAsync(g => genreIds.Contains(g.Id));

            if (genreIds.Count == 0 ||
                existingGenresCount != genreIds.Count)
            {
                return false;
            }

            string imageUrl = model.ImageUrl.Trim();

            bool isLocalImage = imageUrl.StartsWith("/images/movies/")
                && !imageUrl.Contains("..")
                && !imageUrl.Contains('\\');

            bool isExternalImage =
                Uri.TryCreate(imageUrl, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttps ||
                    uri.Scheme == Uri.UriSchemeHttp);

            return isLocalImage || isExternalImage;
        }
    }
}