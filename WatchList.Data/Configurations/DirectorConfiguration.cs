using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WatchList.Data.Models;

namespace WatchList.Data.Configurations
{
    public class DirectorConfiguration : IEntityTypeConfiguration<Director>
    {
        public void Configure(EntityTypeBuilder<Director> builder)
        {
            builder.HasData(
                new Director { Id = 1, Name = "Christopher Nolan" },
                new Director { Id = 2, Name = "Quentin Tarantino" },
                new Director { Id = 3, Name = "Martin Scorsese" },
                new Director { Id = 4, Name = "Steven Spielberg" },
                new Director { Id = 5, Name = "David Fincher" },
                new Director { Id = 6, Name = "James Cameron" },
                new Director { Id = 7, Name = "Peter Jackson" },
                new Director { Id = 8, Name = "Ridley Scott" }
            );
        }
    }
}