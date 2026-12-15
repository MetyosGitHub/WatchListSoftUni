using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchList.Data.Models;

namespace WatchList.Data.Configurations
{
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.HasData(
                new Movie
                {
                    Id = 1,
                    Title = "Interstellar",
                    Description = "A team of explorers travels through a wormhole in search of a new home for humanity.",
                    ReleaseYear = 2014,
                    Duration = 169,
                    DirectorId = 1,
                    ImageUrl = "/images/movies/interstellar.jpg"
                },
                new Movie
                {
                    Id = 2,
                    Title = "Inception",
                    Description = "A skilled thief enters people's dreams to steal secrets and plant an idea.",
                    ReleaseYear = 2010,
                    Duration = 148,
                    DirectorId = 1,
                    ImageUrl = "/images/movies/inception.jpg"
                },
                new Movie
                {
                    Id = 3,
                    Title = "The Dark Knight",
                    Description = "Batman faces the Joker, a criminal mastermind who brings chaos to Gotham City.",
                    ReleaseYear = 2008,
                    Duration = 152,
                    DirectorId = 1,
                    ImageUrl = "/images/movies/the-dark-knight.jpg"
                },
                new Movie
                {
                    Id = 4,
                    Title = "Oppenheimer",
                    Description = "The story of the physicist who led the development of the first atomic bomb.",
                    ReleaseYear = 2023,
                    Duration = 180,
                    DirectorId = 1,
                    ImageUrl = "/images/movies/oppenheimer.jpg"
                },
                new Movie
                {
                    Id = 5,
                    Title = "Pulp Fiction",
                    Description = "The lives of several criminals intertwine through a series of unexpected events.",
                    ReleaseYear = 1994,
                    Duration = 154,
                    DirectorId = 2,
                    ImageUrl = "/images/movies/pulp-fiction.jpg"
                },
                new Movie
                {
                    Id = 6,
                    Title = "Django Unchained",
                    Description = "A freed slave joins a bounty hunter on a mission to rescue his wife.",
                    ReleaseYear = 2012,
                    Duration = 165,
                    DirectorId = 2,
                    ImageUrl = "/images/movies/django-unchained.jpg"
                },
                new Movie
                {
                    Id = 7,
                    Title = "Shutter Island",
                    Description = "A detective investigates a disappearance at an isolated psychiatric hospital.",
                    ReleaseYear = 2010,
                    Duration = 138,
                    DirectorId = 3,
                    ImageUrl = "/images/movies/shutter-island.jpg"
                },
                new Movie
                {
                    Id = 8,
                    Title = "The Wolf of Wall Street",
                    Description = "An ambitious stockbroker builds an empire driven by wealth, excess and corruption.",
                    ReleaseYear = 2013,
                    Duration = 180,
                    DirectorId = 3,
                    ImageUrl = "/images/movies/the-wolf-of-wall-street.jpg"
                },
                new Movie
                {
                    Id = 9,
                    Title = "Jurassic Park",
                    Description = "Visitors to a revolutionary theme park struggle to survive when dinosaurs escape.",
                    ReleaseYear = 1993,
                    Duration = 127,
                    DirectorId = 4,
                    ImageUrl = "/images/movies/jurassic-park.jpg"
                },
                new Movie
                {
                    Id = 10,
                    Title = "Fight Club",
                    Description = "An unhappy office worker forms an underground fight club with a mysterious stranger.",
                    ReleaseYear = 1999,
                    Duration = 139,
                    DirectorId = 5,
                    ImageUrl = "/images/movies/fight-club.jpg"
                },
                new Movie
                {
                    Id = 11,
                    Title = "Avatar",
                    Description = "A former marine becomes involved in the struggle for the future of an alien world.",
                    ReleaseYear = 2009,
                    Duration = 162,
                    DirectorId = 6,
                    ImageUrl = "/images/movies/avatar.jpg"
                },
                new Movie
                {
                    Id = 12,
                    Title = "Titanic",
                    Description = "Two passengers from different social classes fall in love aboard the Titanic.",
                    ReleaseYear = 1997,
                    Duration = 194,
                    DirectorId = 6,
                    ImageUrl = "/images/movies/titanic.jpg"
                },
                new Movie
                {
                    Id = 13,
                    Title = "The Lord of the Rings: The Fellowship of the Ring",
                    Description = "A young hobbit begins a dangerous journey to destroy a powerful ancient ring.",
                    ReleaseYear = 2001,
                    Duration = 178,
                    DirectorId = 7,
                    ImageUrl = "/images/movies/the-fellowship-of-the-ring.jpg"
                },
                new Movie
                {
                    Id = 14,
                    Title = "Gladiator",
                    Description = "A betrayed Roman general becomes a gladiator and seeks revenge against the emperor.",
                    ReleaseYear = 2000,
                    Duration = 155,
                    DirectorId = 8,
                    ImageUrl = "/images/movies/gladiator.jpg"
                },
                new Movie
                {
                    Id = 15,
                    Title = "Alien",
                    Description = "The crew of a commercial spaceship encounters a deadly extraterrestrial creature.",
                    ReleaseYear = 1979,
                    Duration = 117,
                    DirectorId = 8,
                    ImageUrl = "/images/movies/alien.jpg"
                }
            );
        }
    }
}