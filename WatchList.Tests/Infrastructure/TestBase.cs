using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using WatchList.Data;

namespace WatchList.Tests.Infrastructure
{
    public abstract class TestBase
    {
        protected WatchListDbContext dbContext = null!;

        [SetUp]
        public async Task SetUp()
        {
            var options = new DbContextOptionsBuilder<WatchListDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            dbContext = new WatchListDbContext(options);

            await dbContext.Database.EnsureCreatedAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await dbContext.Database.EnsureDeletedAsync();
            await dbContext.DisposeAsync();
        }
    }
}