using Microsoft.EntityFrameworkCore;
using Mission07_Alder.Models;

namespace Mission07_Alder.Data
{
    // EF Core DbContext for the movie collection.
    // Uses SQLite and includes seed data for at least 3 movies (rubric requirement).
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
            : base(options)
        {
        }

        // Represents the Movies table.
        public DbSet<Movie> Movies => Set<Movie>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Seed data: 3 starter movies required by the assignment.
            // These are inserted when the migration is applied to a fresh database.
            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    Category = "Action",
                    Title = "The Dark Knight",
                    Year = 2008,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "All-time great"
                },
                new Movie
                {
                    MovieId = 2,
                    Category = "Sci-Fi",
                    Title = "Interstellar",
                    Year = 2014,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = null,
                    Notes = "Space drama"
                },
                new Movie
                {
                    MovieId = 3,
                    Category = "Drama",
                    Title = "Whiplash",
                    Year = 2014,
                    Director = "Damien Chazelle",
                    Rating = "R",
                    Edited = false,
                    LentTo = null,
                    Notes = "Not my tempo"
                }
            );
        }
    }
}
