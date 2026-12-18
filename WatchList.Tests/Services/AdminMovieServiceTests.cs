using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using WatchList.Services.Implementations;
using WatchList.Tests.Infrastructure;
using WatchList.Web.ViewModels.Admin.Movie;

namespace WatchList.Tests.Services
{
    [TestFixture]
    public class AdminMovieServiceTests : TestBase
    {
        private AdminMovieService adminMovieService = null!;

        [SetUp]
        public void SetUpService()
        {
            adminMovieService = new AdminMovieService(dbContext);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnAllMovies()
        {
            var movies = await adminMovieService.GetAllAsync();

            Assert.That(movies.Count(), Is.EqualTo(15));
        }

        [Test]
        public async Task GetAllAsync_ShouldSortMoviesByTitle()
        {
            var movies = await adminMovieService.GetAllAsync();

            Assert.That(movies.Select(m => m.Title), Is.Ordered);
        }

        [Test]
        public async Task GetAddFormAsync_ShouldPopulateDirectorsAndGenres()
        {
            var model = await adminMovieService.GetAddFormAsync();

            Assert.That(model.Directors.Count(), Is.EqualTo(8));
            Assert.That(model.Genres.Count(), Is.EqualTo(9));
        }

        [Test]
        public async Task GetEditFormAsync_ShouldReturnExistingMovie()
        {
            var model = await adminMovieService.GetEditFormAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Title, Is.EqualTo("Interstellar"));
            Assert.That(model.DirectorId, Is.EqualTo(1));
            Assert.That(model.GenreIds, Does.Contain(5));
            Assert.That(model.Directors.Count(), Is.EqualTo(8));
            Assert.That(model.Genres.Count(), Is.EqualTo(9));
        }

        [Test]
        public async Task GetEditFormAsync_ShouldReturnNullForMissingMovie()
        {
            var model = await adminMovieService.GetEditFormAsync(99999);

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task AddAsync_ShouldAddValidMovie()
        {
            var model = CreateValidForm();

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.Movies.CountAsync(),
                Is.EqualTo(16));

            var movie = await dbContext.Movies
                .Include(m => m.MovieGenres)
                .SingleAsync(m => m.Title == "Test Movie");

            Assert.That(movie.DirectorId, Is.EqualTo(1));
            Assert.That(movie.Duration, Is.EqualTo(120));

            Assert.That(
                movie.MovieGenres.Select(mg => mg.GenreId),
                Is.EquivalentTo(new[] { 1, 5 }));
        }

        [Test]
        public async Task AddAsync_ShouldTrimTextFields()
        {
            var model = CreateValidForm();

            model.Title = "  Test Movie  ";
            model.Description = "  This is a valid test movie description.  ";
            model.ImageUrl = "  /images/movies/interstellar.jpg  ";

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.True);

            var movie = await dbContext.Movies
                .SingleAsync(m => m.Title == "Test Movie");

            Assert.That(movie.Title, Is.EqualTo("Test Movie"));

            Assert.That(movie.Description,
                Is.EqualTo("This is a valid test movie description."));

            Assert.That(movie.ImageUrl,
                Is.EqualTo("/images/movies/interstellar.jpg"));
        }

        [Test]
        public async Task AddAsync_ShouldRejectEmptyTitle()
        {
            var model = CreateValidForm();
            model.Title = string.Empty;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectShortDescription()
        {
            var model = CreateValidForm();
            model.Description = "Short";

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [TestCase(0)]
        [TestCase(-1)]
        [TestCase(1001)]
        public async Task AddAsync_ShouldRejectInvalidDuration(int duration)
        {
            var model = CreateValidForm();
            model.Duration = duration;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [TestCase(1887)]
        [TestCase(2101)]
        public async Task AddAsync_ShouldRejectInvalidReleaseYear(int year)
        {
            var model = CreateValidForm();
            model.ReleaseYear = year;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectMissingDirector()
        {
            var model = CreateValidForm();
            model.DirectorId = 99999;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectEmptyGenres()
        {
            var model = CreateValidForm();
            model.GenreIds.Clear();

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectMissingGenre()
        {
            var model = CreateValidForm();
            model.GenreIds = new List<int> { 1, 99999 };

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldIgnoreDuplicateGenres()
        {
            var model = CreateValidForm();
            model.GenreIds = new List<int> { 1, 1, 5, 5 };

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.True);

            var movie = await dbContext.Movies
                .Include(m => m.MovieGenres)
                .SingleAsync(m => m.Title == "Test Movie");

            Assert.That(movie.MovieGenres.Count, Is.EqualTo(2));
        }

        [TestCase("https://example.com/poster.jpg")]
        [TestCase("http://example.com/poster.jpg")]
        [TestCase("/images/movies/interstellar.jpg")]
        public async Task AddAsync_ShouldAcceptValidImageUrl(string imageUrl)
        {
            var model = CreateValidForm();
            model.ImageUrl = imageUrl;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.True);
        }

        [TestCase("javascript:alert(1)")]
        [TestCase("ftp://example.com/poster.jpg")]
        [TestCase("/images/movies/../secret.jpg")]
        [TestCase("/images/movies/\\secret.jpg")]
        [TestCase("invalid-image-url")]
        public async Task AddAsync_ShouldRejectInvalidImageUrl(string imageUrl)
        {
            var model = CreateValidForm();
            model.ImageUrl = imageUrl;

            bool result = await adminMovieService.AddAsync(model);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task EditAsync_ShouldUpdateMovie()
        {
            var model = CreateValidForm();

            model.Title = "Updated Movie";
            model.ReleaseYear = 2025;
            model.Duration = 150;
            model.DirectorId = 6;

            bool result = await adminMovieService.EditAsync(1, model);

            Assert.That(result, Is.True);

            var movie = await dbContext.Movies.FindAsync(1);

            Assert.That(movie, Is.Not.Null);
            Assert.That(movie!.Title, Is.EqualTo("Updated Movie"));
            Assert.That(movie.ReleaseYear, Is.EqualTo(2025));
            Assert.That(movie.Duration, Is.EqualTo(150));
            Assert.That(movie.DirectorId, Is.EqualTo(6));
        }

        [Test]
        public async Task EditAsync_ShouldUpdateMovieGenres()
        {
            var model = CreateValidForm();
            model.GenreIds = new List<int> { 1, 5 };

            bool result = await adminMovieService.EditAsync(1, model);

            Assert.That(result, Is.True);

            var genreIds = await dbContext.MovieGenres
                .Where(mg => mg.MovieId == 1)
                .Select(mg => mg.GenreId)
                .ToListAsync();

            Assert.That(genreIds,
                Is.EquivalentTo(new[] { 1, 5 }));
        }

        [Test]
        public async Task EditAsync_ShouldRejectMissingMovie()
        {
            bool result = await adminMovieService.EditAsync(
                99999, CreateValidForm());

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task EditAsync_ShouldRejectInvalidMovieData()
        {
            var model = CreateValidForm();
            model.Duration = -10;

            bool result = await adminMovieService.EditAsync(1, model);

            Assert.That(result, Is.False);

            var movie = await dbContext.Movies.FindAsync(1);

            Assert.That(movie!.Title, Is.EqualTo("Interstellar"));
            Assert.That(movie.Duration, Is.EqualTo(169));
        }

        [Test]
        public async Task DeleteAsync_ShouldDeleteExistingMovie()
        {
            bool result = await adminMovieService.DeleteAsync(1);

            Assert.That(result, Is.True);

            Assert.That(await dbContext.Movies.FindAsync(1),
                Is.Null);

            Assert.That(await dbContext.Movies.CountAsync(),
                Is.EqualTo(14));
        }

        [Test]
        public async Task DeleteAsync_ShouldRejectMissingMovie()
        {
            bool result = await adminMovieService.DeleteAsync(99999);

            Assert.That(result, Is.False);

            Assert.That(await dbContext.Movies.CountAsync(),
                Is.EqualTo(15));
        }

        private MovieFormViewModel CreateValidForm()
        {
            return new MovieFormViewModel
            {
                Title = "Test Movie",
                Description = "This is a valid test movie description.",
                ImageUrl = "/images/movies/interstellar.jpg",
                ReleaseYear = 2026,
                Duration = 120,
                DirectorId = 1,
                GenreIds = new List<int> { 1, 5 }
            };
        }
    }
}