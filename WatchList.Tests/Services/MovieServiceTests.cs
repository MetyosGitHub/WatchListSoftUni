using NUnit.Framework;
using WatchList.Data.Models;
using WatchList.Services.Implementations;
using WatchList.Tests.Infrastructure;

namespace WatchList.Tests.Services
{
    [TestFixture]
    public class MovieServiceTests : TestBase
    {
        private MovieService movieService = null!;

        [SetUp]
        public void SetUpService()
        {
            movieService = new MovieService(dbContext);
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnMovies()
        {
            var result = await movieService.GetAllAsync(
                moviesPerPage: 20);

            Assert.That(result.TotalMovies, Is.EqualTo(15));
            Assert.That(result.Movies.Count(), Is.EqualTo(15));
        }

        [Test]
        public async Task GetAllAsync_ShouldFilterBySearchTerm()
        {
            var result = await movieService.GetAllAsync(
                searchTerm: "Interstellar");

            Assert.That(result.TotalMovies, Is.EqualTo(1));
            Assert.That(result.Movies.Single().Title,
                Is.EqualTo("Interstellar"));
        }

        [Test]
        public async Task GetAllAsync_ShouldTrimSearchTerm()
        {
            var result = await movieService.GetAllAsync(
                searchTerm: "  Interstellar  ");

            Assert.That(result.TotalMovies, Is.EqualTo(1));
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmptyWhenNoMatch()
        {
            var result = await movieService.GetAllAsync(
                searchTerm: "NonExistingMovie");

            Assert.That(result.TotalMovies, Is.Zero);
            Assert.That(result.Movies, Is.Empty);
        }

        [Test]
        public async Task GetAllAsync_ShouldFilterByGenre()
        {
            var result = await movieService.GetAllAsync(
                genreId: 5,
                moviesPerPage: 20);

            Assert.That(result.Movies, Is.Not.Empty);

            Assert.That(result.Movies.All(
                m => m.Genres.Contains("Sci-Fi")), Is.True);
        }

        [Test]
        public async Task GetAllAsync_ShouldSortByTitle()
        {
            var result = await movieService.GetAllAsync(
                sorting: "Title",
                moviesPerPage: 20);

            var titles = result.Movies.Select(m => m.Title);

            Assert.That(titles, Is.Ordered);
        }

        [Test]
        public async Task GetAllAsync_ShouldSortByNewest()
        {
            var result = await movieService.GetAllAsync(
                sorting: "Newest",
                moviesPerPage: 20);

            Assert.That(
                result.Movies.Select(m => m.ReleaseYear),
                Is.Ordered.Descending);
        }

        [Test]
        public async Task GetAllAsync_ShouldSortByOldest()
        {
            var result = await movieService.GetAllAsync(
                sorting: "Oldest",
                moviesPerPage: 20);

            Assert.That(
                result.Movies.Select(m => m.ReleaseYear),
                Is.Ordered);
        }

        [Test]
        public async Task GetAllAsync_ShouldSortByRating()
        {
            await AddTestReviewsAsync();

            var result = await movieService.GetAllAsync(
                sorting: "Rating");

            Assert.That(result.Movies.First().Id,
                Is.EqualTo(1));

            Assert.That(result.Movies.First().AverageRating,
                Is.EqualTo(9.0));
        }

        [Test]
        public async Task GetAllAsync_ShouldPaginateMovies()
        {
            var firstPage = await movieService.GetAllAsync(
                currentPage: 1,
                moviesPerPage: 12);

            var secondPage = await movieService.GetAllAsync(
                currentPage: 2,
                moviesPerPage: 12);

            Assert.That(firstPage.Movies.Count(), Is.EqualTo(12));
            Assert.That(secondPage.Movies.Count(), Is.EqualTo(3));

            Assert.That(firstPage.TotalMovies, Is.EqualTo(15));
            Assert.That(secondPage.TotalMovies, Is.EqualTo(15));

            var firstPageIds = firstPage.Movies.Select(m => m.Id);
            var secondPageIds = secondPage.Movies.Select(m => m.Id);

            Assert.That(
                firstPageIds.Intersect(secondPageIds),
                Is.Empty);
        }

        [Test]
        public async Task GetAllAsync_ShouldHandleInvalidPage()
        {
            var result = await movieService.GetAllAsync(
                currentPage: -1);

            Assert.That(result.Movies.Count(), Is.EqualTo(12));
        }

        [Test]
        public async Task GetAllAsync_ShouldHandlePageAboveLimit()
        {
            var result = await movieService.GetAllAsync(
                currentPage: 999);

            Assert.That(result.Movies.Count(), Is.EqualTo(3));
        }

        [Test]
        public async Task GetDetailsAsync_ShouldReturnExistingMovie()
        {
            var movie = await movieService.GetDetailsAsync(1);

            Assert.That(movie, Is.Not.Null);
            Assert.That(movie!.Title, Is.EqualTo("Interstellar"));
            Assert.That(movie.ReleaseYear, Is.EqualTo(2014));
            Assert.That(movie.Director, Is.EqualTo("Christopher Nolan"));
            Assert.That(movie.Genres, Does.Contain("Sci-Fi"));
        }

        [Test]
        public async Task GetDetailsAsync_ShouldReturnNullForMissingMovie()
        {
            var movie = await movieService.GetDetailsAsync(99999);

            Assert.That(movie, Is.Null);
        }

        [Test]
        public async Task GetDetailsAsync_ShouldCalculateAverageRating()
        {
            await AddTestReviewsAsync();

            var movie = await movieService.GetDetailsAsync(1);

            Assert.That(movie, Is.Not.Null);
            Assert.That(movie!.AverageRating, Is.EqualTo(9.0));
            Assert.That(movie.ReviewsCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetGenresAsync_ShouldReturnAllGenres()
        {
            var genres = await movieService.GetGenresAsync();

            Assert.That(genres.Count(), Is.EqualTo(9));
            Assert.That(genres.Select(g => g.Name), Is.Ordered);
        }

        [Test]
        public async Task GetTopMoviesAsync_ShouldReturnEmptyWithoutReviews()
        {
            var movies = await movieService.GetTopMoviesAsync();

            Assert.That(movies, Is.Empty);
        }

        [Test]
        public async Task GetTopMoviesAsync_ShouldReturnOnlyRatedMovies()
        {
            await AddTestReviewsAsync();

            var movies = (await movieService.GetTopMoviesAsync())
                .ToList();

            Assert.That(movies.Count, Is.EqualTo(2));
            Assert.That(movies[0].Id, Is.EqualTo(1));
            Assert.That(movies[1].Id, Is.EqualTo(2));
            Assert.That(movies[0].AverageRating, Is.EqualTo(9.0));
            Assert.That(movies[1].AverageRating, Is.EqualTo(7.0));
        }

        private async Task AddTestReviewsAsync()
        {
            dbContext.Users.AddRange(
                new ApplicationUser
                {
                    Id = "user-1",
                    UserName = "testuser1",
                    DisplayName = "TestUser1"
                },
                new ApplicationUser
                {
                    Id = "user-2",
                    UserName = "testuser2",
                    DisplayName = "TestUser2"
                });

            dbContext.Reviews.AddRange(
                new Review
                {
                    Id = 1,
                    MovieId = 1,
                    UserId = "user-1",
                    Rating = 10,
                    Content = "This is an excellent movie.",
                    CreatedOn = DateTime.UtcNow
                },
                new Review
                {
                    Id = 2,
                    MovieId = 1,
                    UserId = "user-2",
                    Rating = 8,
                    Content = "This is a very good movie.",
                    CreatedOn = DateTime.UtcNow
                },
                new Review
                {
                    Id = 3,
                    MovieId = 2,
                    UserId = "user-1",
                    Rating = 7,
                    Content = "This is an interesting movie.",
                    CreatedOn = DateTime.UtcNow
                });

            await dbContext.SaveChangesAsync();
        }
    }
}