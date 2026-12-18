using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using WatchList.Data.Models;
using WatchList.Services.Implementations;
using WatchList.Tests.Infrastructure;
using WatchList.Web.ViewModels.Review;

namespace WatchList.Tests.Services
{
    [TestFixture]
    public class ReviewServiceTests : TestBase
    {
        private ReviewService reviewService = null!;

        private const string UserId = "user-1";
        private const string OtherUserId = "user-2";

        [SetUp]
        public async Task SetUpService()
        {
            reviewService = new ReviewService(dbContext);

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
        public async Task GetByMovieIdAsync_ShouldReturnEmptyWithoutReviews()
        {
            var reviews = await reviewService.GetByMovieIdAsync(1);

            Assert.That(reviews, Is.Empty);
        }

        [Test]
        public async Task GetByMovieIdAsync_ShouldReturnMovieReviews()
        {
            await CreateReviewAsync();

            var reviews = await reviewService.GetByMovieIdAsync(1);

            Assert.That(reviews.Count(), Is.EqualTo(1));
            Assert.That(reviews.Single().Rating, Is.EqualTo(9));
            Assert.That(reviews.Single().UserName,
                Is.EqualTo("TestUser1"));
        }

        [Test]
        public async Task GetByMovieIdAsync_ShouldNotReturnOtherMovieReviews()
        {
            await CreateReviewAsync();

            var reviews = await reviewService.GetByMovieIdAsync(2);

            Assert.That(reviews, Is.Empty);
        }

        [Test]
        public async Task GetAddFormAsync_ShouldReturnExistingMovie()
        {
            var model = await reviewService.GetAddFormAsync(1);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.MovieId, Is.EqualTo(1));
            Assert.That(model.MovieTitle, Is.EqualTo("Interstellar"));
        }

        [Test]
        public async Task GetAddFormAsync_ShouldReturnNullForMissingMovie()
        {
            var model = await reviewService.GetAddFormAsync(99999);

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task AddAsync_ShouldAddReview()
        {
            var model = CreateForm();

            bool result = await reviewService.AddAsync(UserId, model);

            Assert.That(result, Is.True);

            var review = await dbContext.Reviews.SingleAsync();

            Assert.That(review.MovieId, Is.EqualTo(1));
            Assert.That(review.UserId, Is.EqualTo(UserId));
            Assert.That(review.Rating, Is.EqualTo(9));
            Assert.That(review.Content, Is.EqualTo(model.Content));
            Assert.That(review.ContainsSpoilers, Is.False);
        }

        [Test]
        public async Task AddAsync_ShouldRejectMissingMovie()
        {
            var model = CreateForm();
            model.MovieId = 99999;

            bool result = await reviewService.AddAsync(UserId, model);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddAsync_ShouldRejectDuplicateReview()
        {
            await CreateReviewAsync();

            bool result = await reviewService.AddAsync(
                UserId, CreateForm());

            Assert.That(result, Is.False);
            Assert.That(await dbContext.Reviews.CountAsync(),
                Is.EqualTo(1));
        }

        [Test]
        public async Task AddAsync_ShouldAllowDifferentUsersToReviewSameMovie()
        {
            await CreateReviewAsync();

            bool result = await reviewService.AddAsync(
                OtherUserId, CreateForm());

            Assert.That(result, Is.True);
            Assert.That(await dbContext.Reviews.CountAsync(),
                Is.EqualTo(2));
        }

        [Test]
        public async Task AddAsync_ShouldSaveSpoilerFlag()
        {
            var model = CreateForm();
            model.ContainsSpoilers = true;

            await reviewService.AddAsync(UserId, model);

            var review = await dbContext.Reviews.SingleAsync();

            Assert.That(review.ContainsSpoilers, Is.True);
        }

        [Test]
        public async Task GetEditFormAsync_ShouldReturnOwnersReview()
        {
            int reviewId = await CreateReviewAsync();

            var model = await reviewService.GetEditFormAsync(
                reviewId, UserId);

            Assert.That(model, Is.Not.Null);
            Assert.That(model!.Rating, Is.EqualTo(9));
            Assert.That(model.MovieId, Is.EqualTo(1));
        }

        [Test]
        public async Task GetEditFormAsync_ShouldRejectOtherUser()
        {
            int reviewId = await CreateReviewAsync();

            var model = await reviewService.GetEditFormAsync(
                reviewId, OtherUserId);

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task GetEditFormAsync_ShouldReturnNullForMissingReview()
        {
            var model = await reviewService.GetEditFormAsync(
                99999, UserId);

            Assert.That(model, Is.Null);
        }

        [Test]
        public async Task EditAsync_ShouldUpdateReview()
        {
            int reviewId = await CreateReviewAsync();

            var model = CreateForm();
            model.Content = "This is my updated movie review.";
            model.Rating = 7;
            model.ContainsSpoilers = true;

            bool result = await reviewService.EditAsync(
                reviewId, UserId, model);

            Assert.That(result, Is.True);

            var review = await dbContext.Reviews.SingleAsync();

            Assert.That(review.Content, Is.EqualTo(model.Content));
            Assert.That(review.Rating, Is.EqualTo(7));
            Assert.That(review.ContainsSpoilers, Is.True);
        }

        [Test]
        public async Task EditAsync_ShouldRejectOtherUser()
        {
            int reviewId = await CreateReviewAsync();

            var model = CreateForm();
            model.Rating = 1;

            bool result = await reviewService.EditAsync(
                reviewId, OtherUserId, model);

            Assert.That(result, Is.False);

            var review = await dbContext.Reviews.SingleAsync();

            Assert.That(review.Rating, Is.EqualTo(9));
        }

        [Test]
        public async Task EditAsync_ShouldReturnFalseForMissingReview()
        {
            bool result = await reviewService.EditAsync(
                99999, UserId, CreateForm());

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_ShouldDeleteOwnersReview()
        {
            int reviewId = await CreateReviewAsync();

            bool result = await reviewService.DeleteAsync(
                reviewId, UserId);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task DeleteAsync_ShouldRejectOtherUser()
        {
            int reviewId = await CreateReviewAsync();

            bool result = await reviewService.DeleteAsync(
                reviewId, OtherUserId);

            Assert.That(result, Is.False);
            Assert.That(await dbContext.Reviews.CountAsync(),
                Is.EqualTo(1));
        }

        [Test]
        public async Task DeleteAsync_ShouldAllowAdministratorToDeleteReview()
        {
            int reviewId = await CreateReviewAsync();

            bool result = await reviewService.DeleteAsync(
                reviewId, OtherUserId, true);

            Assert.That(result, Is.True);
            Assert.That(await dbContext.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task DeleteAsync_ShouldReturnFalseForMissingReview()
        {
            bool result = await reviewService.DeleteAsync(
                99999, UserId);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task HasReviewedAsync_ShouldReturnTrueForExistingReview()
        {
            await CreateReviewAsync();

            bool result = await reviewService.HasReviewedAsync(
                UserId, 1);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task HasReviewedAsync_ShouldReturnFalseWithoutReview()
        {
            bool result = await reviewService.HasReviewedAsync(
                UserId, 1);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task HasReviewedAsync_ShouldNotCheckOtherUsersReviews()
        {
            await CreateReviewAsync();

            bool result = await reviewService.HasReviewedAsync(
                OtherUserId, 1);

            Assert.That(result, Is.False);
        }

        private ReviewFormViewModel CreateForm()
        {
            return new ReviewFormViewModel
            {
                MovieId = 1,
                MovieTitle = "Interstellar",
                Content = "This is an excellent science fiction movie.",
                Rating = 9,
                ContainsSpoilers = false
            };
        }

        private async Task<int> CreateReviewAsync()
        {
            await reviewService.AddAsync(UserId, CreateForm());

            var review = await dbContext.Reviews.SingleAsync();

            return review.Id;
        }
    }
}