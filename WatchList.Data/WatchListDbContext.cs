using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WatchList.Data.Models;
using MovieConstants = WatchList.Common.EntityValidationConstants.Movie;
using ReviewConstants = WatchList.Common.EntityValidationConstants.Review;

namespace WatchList.Data
{
    public class WatchListDbContext : IdentityDbContext<ApplicationUser>
    {
        public WatchListDbContext(
            DbContextOptions<WatchListDbContext> options)
            : base(options)
        {
        }

        public DbSet<Movie> Movies { get; set; } = null!;

        public DbSet<Genre> Genres { get; set; } = null!;

        public DbSet<Director> Directors { get; set; } = null!;

        public DbSet<MovieGenre> MovieGenres { get; set; } = null!;

        public DbSet<Review> Reviews { get; set; } = null!;

        public DbSet<WatchlistItem> WatchlistItems { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.Property(t => t.Name).HasMaxLength(450);
                entity.Property(t => t.LoginProvider).HasMaxLength(450);
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.Property(l => l.ProviderKey).HasMaxLength(450);
                entity.Property(l => l.LoginProvider).HasMaxLength(450);
            });

            modelBuilder.Entity<MovieGenre>()
                .HasKey(mg => new { mg.MovieId, mg.GenreId });

            modelBuilder.Entity<WatchlistItem>()
                .HasKey(w => new { w.UserId, w.MovieId });

            modelBuilder.Entity<Review>()
                .HasIndex(r => new { r.UserId, r.MovieId })
                .IsUnique();

            modelBuilder.Entity<Movie>()
                .HasOne(m => m.Director)
                .WithMany(d => d.Movies)
                .HasForeignKey(m => m.DirectorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ApplicationUser>()
                .HasIndex(u => u.DisplayName)
                .IsUnique()
                .HasFilter("[DisplayName] IS NOT NULL");
            modelBuilder.Entity<Models.Movie>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Movies_Duration",
                         $"[Duration] BETWEEN {MovieConstants.DurationMinValue} AND {MovieConstants.DurationMaxValue}");

                     t.HasCheckConstraint(
                         "CK_Movies_ReleaseYear",
                         "[ReleaseYear] BETWEEN 1888 AND 2100");
                });

            modelBuilder.Entity<Models.Review>()
                .ToTable(t =>
                {
                    t.HasCheckConstraint(
                        "CK_Reviews_Rating",
                        $"[Rating] BETWEEN {ReviewConstants.RatingMinValue} AND {ReviewConstants.RatingMaxValue}");
                });
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(WatchListDbContext).Assembly);
        }
    }
}