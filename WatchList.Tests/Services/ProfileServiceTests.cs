using NUnit.Framework;
using WatchList.Data.Models;
using WatchList.Services.Implementations;
using WatchList.Tests.Infrastructure;

namespace WatchList.Tests.Services
{
    [TestFixture]
    public class ProfileServiceTests : TestBase
    {
        private ProfileService profileService = null!;

        private const string UserId = "user-1";
        private const string OtherUserId = "user-2";

        [SetUp]
        public async Task SetUpService()
        {
            profileService = new ProfileService(dbContext);

            dbContext.Users.AddRange(
                new ApplicationUser
                {
                    Id = UserId,
                    UserName = "testuser1",
                    DisplayName = "TestUser1"
                },
                new ApplicationUser
                {
                    Id = OtherUserId,
                    UserName = "testuser2",
                    DisplayName = "TestUser2"
                });

            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task GetProfileAsync_ShouldReturnExistingUser()
        {
            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.UserId, Is.EqualTo(UserId));
            Assert.That(profile.UserName, Is.EqualTo("TestUser1"));
        }

        [Test]
        public async Task GetProfileAsync_ShouldReturnNullForMissingUser()
        {
            var profile = await profileService.GetProfileAsync(
                "missing-user");

            Assert.That(profile, Is.Null);
        }

        [Test]
        public async Task GetProfileAsync_ShouldReturnEmptyStatistics()
        {
            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.ReviewsCount, Is.Zero);
            Assert.That(profile.WatchedMoviesCount, Is.Zero);
            Assert.That(profile.FavoriteGenre, Is.Null);
            Assert.That(profile.Reviews, Is.Empty);
        }

        [Test]
        public async Task GetProfileAsync_ShouldUseFallbackDisplayName()
        {
            dbContext.Users.Add(new ApplicationUser
            {
                Id = "legacy-user",
                UserName = "legacyuser",
                DisplayName = null
            });

            await dbContext.SaveChangesAsync();

            var profile = await profileService.GetProfileAsync(
                "legacy-user");

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.UserName, Is.EqualTo("Member"));
        }

        [Test]
        public async Task GetProfileAsync_ShouldCountUserReviews()
        {
            await AddReviewAsync(UserId, 1, 9);
            await AddReviewAsync(UserId, 2, 8);
            await AddReviewAsync(OtherUserId, 3, 10);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.ReviewsCount, Is.EqualTo(2));
            Assert.That(profile.Reviews.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetProfileAsync_ShouldReturnReviewDetails()
        {
            await AddReviewAsync(UserId, 1, 9);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);

            var review = profile!.Reviews.Single();

            Assert.That(review.MovieId, Is.EqualTo(1));
            Assert.That(review.MovieTitle, Is.EqualTo("Interstellar"));
            Assert.That(review.Rating, Is.EqualTo(9));
            Assert.That(review.Content,
                Is.EqualTo("This is a test movie review."));
        }

        [Test]
        public async Task GetProfileAsync_ShouldCountOnlyWatchedMovies()
        {
            await AddWatchlistItemAsync(UserId, 1, true);
            await AddWatchlistItemAsync(UserId, 2, true);
            await AddWatchlistItemAsync(UserId, 3, false);
            await AddWatchlistItemAsync(OtherUserId, 4, true);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.WatchedMoviesCount, Is.EqualTo(2));
        }

        [Test]
        public async Task GetProfileAsync_ShouldCalculateFavoriteGenre()
        {
            await AddWatchlistItemAsync(UserId, 1, true);
            await AddWatchlistItemAsync(UserId, 2, true);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.FavoriteGenre, Is.EqualTo("Sci-Fi"));
        }

        [Test]
        public async Task GetProfileAsync_ShouldIgnoreUnwatchedMovies()
        {
            await AddWatchlistItemAsync(UserId, 1, false);
            await AddWatchlistItemAsync(UserId, 2, false);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.WatchedMoviesCount, Is.Zero);
            Assert.That(profile.FavoriteGenre, Is.Null);
        }

        [Test]
        public async Task GetProfileAsync_ShouldIgnoreOtherUsersWatchlist()
        {
            await AddWatchlistItemAsync(OtherUserId, 1, true);
            await AddWatchlistItemAsync(OtherUserId, 2, true);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);
            Assert.That(profile!.WatchedMoviesCount, Is.Zero);
            Assert.That(profile.FavoriteGenre, Is.Null);
        }

        [Test]
        public async Task GetProfileAsync_ShouldSortReviewsByNewest()
        {
            await AddReviewAsync(
                UserId, 1, 9, DateTime.UtcNow.AddDays(-2));

            await AddReviewAsync(
                UserId, 2, 8, DateTime.UtcNow);

            var profile = await profileService.GetProfileAsync(UserId);

            Assert.That(profile, Is.Not.Null);

            Assert.That(
                profile!.Reviews.Select(r => r.CreatedOn),
                Is.Ordered.Descending);

            Assert.That(profile.Reviews.First().MovieId,
                Is.EqualTo(2));
        }

        private async Task AddReviewAsync(
            string userId,
            int movieId,
            int rating,
            DateTime? createdOn = null)
        {
            dbContext.Reviews.Add(new Review
            {
                UserId = userId,
                MovieId = movieId,
                Rating = rating,
                Content = "This is a test movie review.",
                CreatedOn = createdOn ?? DateTime.UtcNow,
                ContainsSpoilers = false
            });

            await dbContext.SaveChangesAsync();
        }

        private async Task AddWatchlistItemAsync(
            string userId,
            int movieId,
            bool isWatched)
        {
            dbContext.WatchlistItems.Add(new WatchlistItem
            {
                UserId = userId,
                MovieId = movieId,
                IsWatched = isWatched,
                AddedOn = DateTime.UtcNow
            });

            await dbContext.SaveChangesAsync();
        }
    }
}