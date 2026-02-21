using Microsoft.EntityFrameworkCore;
using Mission07_Alder.Models;

namespace Mission07_Alder.Data
{
    // EF Core DbContext for Joel Hilton's movie collection.
    // Connected to JoelHiltonMovieCollection.sqlite (420 real movies, 8 categories).
    // No seed data -- the provided DB already has data.
    public class MovieCollectionContext : DbContext
    {
        public MovieCollectionContext(DbContextOptions<MovieCollectionContext> options)
            : base(options)
        {
        }

        // Represents the Movies table.
        public DbSet<Movie> Movies => Set<Movie>();

        // Represents the Categories table (new in Mission07).
        public DbSet<Category> Categories => Set<Category>();
    }
}
