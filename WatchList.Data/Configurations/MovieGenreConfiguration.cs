using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchList.Data.Models;

namespace WatchList.Data.Configurations
{
    public class MovieGenreConfiguration : IEntityTypeConfiguration<MovieGenre>
    {
        public void Configure(EntityTypeBuilder<MovieGenre> builder)
        {
            builder.HasData(
                // Interstellar
                new MovieGenre { MovieId = 1, GenreId = 2 },
                new MovieGenre { MovieId = 1, GenreId = 4 },
                new MovieGenre { MovieId = 1, GenreId = 5 },

                // Inception
                new MovieGenre { MovieId = 2, GenreId = 1 },
                new MovieGenre { MovieId = 2, GenreId = 5 },
                new MovieGenre { MovieId = 2, GenreId = 6 },

                // The Dark Knight
                new MovieGenre { MovieId = 3, GenreId = 1 },
                new MovieGenre { MovieId = 3, GenreId = 4 },
                new MovieGenre { MovieId = 3, GenreId = 6 },

                // Oppenheimer
                new MovieGenre { MovieId = 4, GenreId = 4 },

                // Pulp Fiction
                new MovieGenre { MovieId = 5, GenreId = 4 },
                new MovieGenre { MovieId = 5, GenreId = 6 },

                // Django Unchained
                new MovieGenre { MovieId = 6, GenreId = 4 },

                // Shutter Island
                new MovieGenre { MovieId = 7, GenreId = 4 },
                new MovieGenre { MovieId = 7, GenreId = 6 },

                // The Wolf of Wall Street
                new MovieGenre { MovieId = 8, GenreId = 3 },
                new MovieGenre { MovieId = 8, GenreId = 4 },

                // Jurassic Park
                new MovieGenre { MovieId = 9, GenreId = 2 },
                new MovieGenre { MovieId = 9, GenreId = 5 },
                new MovieGenre { MovieId = 9, GenreId = 6 },

                // Fight Club
                new MovieGenre { MovieId = 10, GenreId = 4 },

                // Avatar
                new MovieGenre { MovieId = 11, GenreId = 1 },
                new MovieGenre { MovieId = 11, GenreId = 2 },
                new MovieGenre { MovieId = 11, GenreId = 5 },
                new MovieGenre { MovieId = 11, GenreId = 8 },

                // Titanic
                new MovieGenre { MovieId = 12, GenreId = 4 },
                new MovieGenre { MovieId = 12, GenreId = 9 },

                // The Fellowship of the Ring
                new MovieGenre { MovieId = 13, GenreId = 2 },
                new MovieGenre { MovieId = 13, GenreId = 8 },
                new MovieGenre { MovieId = 13, GenreId = 1 },

                // Gladiator
                new MovieGenre { MovieId = 14, GenreId = 1 },
                new MovieGenre { MovieId = 14, GenreId = 2 },
                new MovieGenre { MovieId = 14, GenreId = 4 },

                // Alien
                new MovieGenre { MovieId = 15, GenreId = 5 },
                new MovieGenre { MovieId = 15, GenreId = 7 }
            );
        }
    }
}