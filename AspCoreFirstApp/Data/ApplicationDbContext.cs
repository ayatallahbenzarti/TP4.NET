using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace AspCoreFirstApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        { }  
        public DbSet<Movie> Movies => Set<Movie>();
        public DbSet<Genre> Genres => Set<Genre>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
            var genres = JsonSerializer.Deserialize<List<Genre>>(
                File.ReadAllText(path),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidOperationException("Le fichier genres.json doit contenir une liste de genres.");

            modelBuilder.Entity<Genre>().HasData(genres);
            modelBuilder.Entity<Movie>().HasData(
    new Movie { Id = 7, Name = "Gladiator", GenreId = 1, IsAvailable = true },
    new Movie { Id = 8, Name = "Inception", GenreId = 6, IsAvailable = true },
    new Movie { Id = 9, Name = "Interstellar", GenreId = 6, IsAvailable = true }
);
        }

    }
}
