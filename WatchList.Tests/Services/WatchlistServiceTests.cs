using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using WatchList.Data.Models;
using WatchList.Services.Implementations;
using WatchList.Tests.Infrastructure;

namespace WatchList.Tests.Services
{
    [TestFixture]
    public class WatchlistServiceTests : TestBase
    {
        private WatchlistService watchlistService = null!;

        private const string UserId = "user-1";
        private const string OtherUserId = "user-2";

        [SetUp]
        public async Task SetUpService()
        {
            watchlistService = new WatchlistService(dbContext);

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
        public async Task GetAllAsync_ShouldReturnEmptyWatchlist()
        {
            var movies = await watchlistService.GetAllAsync(UserId);

            Assert.That(movies, Is.Empty);
        }

        [Test]
        public async Task AddAsync_ShouldAddMovie()
        {
            bool result = await watchlistService.AddAsync(UserId, 1);

            Assert.That(result, Is.True);

            var item = await dbContext.WatchlistItems
                .SingleAsync();

            Assert.That(item.UserId, Is.EqualTo(UserId));
            Assert.That(item.MovieId, Is.EqualTo(1));
            Assert.That(item.IsWatched, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectMissingMovie()
        {
            bool result = await watchlistService.AddAsync(
                UserId, 99999);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.WatchlistItems.CountAsync(),
                Is.Zero);
        }

        [Test]
        public async Task AddAsync_ShouldRejectDuplicateMovie()
        {
            await watchlistService.AddAsync(UserId, 1);

            bool result = await watchlistService.AddAsync(UserId, 1);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.WatchlistItems.CountAsync(),
                Is.EqualTo(1));
        }

        [Test]
        public async Task AddAsync_ShouldAllowDifferentUsersToAddSameMovie()
        {
            bool firstResult = await watchlistService.AddAsync(
                UserId, 1);

            bool secondResult = await watchlistService.AddAsync(
                OtherUserId, 1);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.True);

            Assert.That(await dbContext.WatchlistItems.CountAsync(),
                Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnUserMovies()
        {
            await watchlistService.AddAsync(UserId, 1);
            await watchlistService.AddAsync(UserId, 2);

            var movies = await watchlistService.GetAllAsync(UserId);

            Assert.That(movies.Count(), Is.EqualTo(2));

            Assert.That(movies.Select(m => m.Title),
                Does.Contain("Interstellar"));

            Assert.That(movies.Select(m => m.Title),
                Does.Contain("Inception"));
        }

        [Test]
        public async Task GetAllAsync_ShouldNotReturnOtherUsersMovies()
        {
            await watchlistService.AddAsync(UserId, 1);
            await watchlistService.AddAsync(OtherUserId, 2);

            var movies = await watchlistService.GetAllAsync(UserId);

            Assert.That(movies.Count(), Is.EqualTo(1));
            Assert.That(movies.Single().MovieId, Is.EqualTo(1));
        }

        [Test]
        public async Task RemoveAsync_ShouldRemoveMovie()
        {
            await watchlistService.AddAsync(UserId, 1);

            bool result = await watchlistService.RemoveAsync(
                UserId, 1);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.WatchlistItems.CountAsync(),
                Is.Zero);
        }

        [Test]
        public async Task RemoveAsync_ShouldReturnFalseForMissingItem()
        {
            bool result = await watchlistService.RemoveAsync(
                UserId, 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveAsync_ShouldNotRemoveOtherUsersMovie()
        {
            await watchlistService.AddAsync(OtherUserId, 1);

            bool result = await watchlistService.RemoveAsync(
                UserId, 1);

            Assert.That(result, Is.False);

            Assert.That(await dbContext.WatchlistItems.CountAsync(),
                Is.EqualTo(1));
        }

        [Test]
        public async Task ToggleWatchedAsync_ShouldMarkMovieAsWatched()
        {
            await watchlistService.AddAsync(UserId, 1);

            bool result = await watchlistService.ToggleWatchedAsync(
                UserId, 1);

            Assert.That(result, Is.True);

            var item = await dbContext.WatchlistItems.SingleAsync();

            Assert.That(item.IsWatched, Is.True);
        }

        [Test]
        public async Task ToggleWatchedAsync_ShouldMarkMovieAsUnwatched()
        {
            await watchlistService.AddAsync(UserId, 1);
            await watchlistService.ToggleWatchedAsync(UserId, 1);

            bool result = await watchlistService.ToggleWatchedAsync(
                UserId, 1);

            Assert.That(result, Is.True);

            var item = await dbContext.WatchlistItems.SingleAsync();

            Assert.That(item.IsWatched, Is.False);
        }

        [Test]
        public async Task ToggleWatchedAsync_ShouldReturnFalseForMissingItem()
        {
            bool result = await watchlistService.ToggleWatchedAsync(
                UserId, 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ToggleWatchedAsync_ShouldNotModifyOtherUsersMovie()
        {
            await watchlistService.AddAsync(OtherUserId, 1);

            bool result = await watchlistService.ToggleWatchedAsync(
                UserId, 1);

            Assert.That(result, Is.False);

            var item = await dbContext.WatchlistItems.SingleAsync();

            Assert.That(item.IsWatched, Is.False);
        }

        [Test]
        public async Task IsInWatchlistAsync_ShouldReturnTrueForExistingItem()
        {
            await watchlistService.AddAsync(UserId, 1);

            bool result = await watchlistService.IsInWatchlistAsync(
                UserId, 1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task IsInWatchlistAsync_ShouldReturnFalseForMissingItem()
        {
            bool result = await watchlistService.IsInWatchlistAsync(
                UserId, 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task IsInWatchlistAsync_ShouldNotCheckOtherUsersWatchlist()
        {
            await watchlistService.AddAsync(OtherUserId, 1);

            bool result = await watchlistService.IsInWatchlistAsync(
                UserId, 1);

            Assert.That(result, Is.False);
        }
    }
}