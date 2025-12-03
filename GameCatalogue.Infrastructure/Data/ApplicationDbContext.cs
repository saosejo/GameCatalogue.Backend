using GameCatalogue.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameCatalogue.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<VideoGame> VideoGames { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<VideoGame>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Publisher).HasMaxLength(100);
                entity.Property(e => e.Genre).HasMaxLength(50);
                entity.Property(e => e.Platform).HasMaxLength(50);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Rating).HasPrecision(3, 1);
                entity.Property(e => e.Price).HasPrecision(10, 2);

                entity.HasIndex(e => e.Title);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VideoGame>().HasData(
                new VideoGame
                {
                    Id = 1,
                    Title = "The Legend of Zelda: Breath of the Wild",
                    Publisher = "Nintendo",
                    ReleaseDate = new DateTime(2017, 3, 3),
                    Genre = "Action-Adventure",
                    Rating = 9.7m,
                    Description = "An open-world action-adventure game set in the kingdom of Hyrule.",
                    Platform = "Nintendo Switch",
                    Price = 59.99m,
                    CreatedAt = new DateTime(2025, 12, 02),
                    IsActive = true
                },
                new VideoGame
                {
                    Id = 2,
                    Title = "God of War",
                    Publisher = "Sony Interactive Entertainment",
                    ReleaseDate = new DateTime(2018, 4, 20),
                    Genre = "Action-Adventure",
                    Rating = 9.5m,
                    Description = "Kratos and his son Atreus embark on a journey through Norse mythology.",
                    Platform = "PlayStation 4",
                    Price = 49.99m,
                    CreatedAt = new DateTime(2025, 12, 02),
                    IsActive = true
                },
                new VideoGame
                {
                    Id = 3,
                    Title = "Elden Ring",
                    Publisher = "Bandai Namco",
                    ReleaseDate = new DateTime(2022, 2, 25),
                    Genre = "Action RPG",
                    Rating = 9.3m,
                    Description = "An action RPG set in a vast open world created by Hidetaka Miyazaki and George R.R. Martin.",
                    Platform = "Multi-platform",
                    Price = 59.99m,
                    CreatedAt = new DateTime(2025, 12, 02),
                    IsActive = true
                }
            );
        }
    }
}
