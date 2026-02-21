using System.ComponentModel.DataAnnotations;

namespace Mission07_Alder.Models
{
    // Represents a row in the Categories table.
    // Each movie belongs to one category (e.g., Drama, Comedy, Action/Adventure).
    public class Category
    {
        // Primary key for the Categories table.
        [Key]
        public int CategoryId { get; set; }

        // The name of the category (e.g., "Drama", "Comedy").
        [Required]
        public string CategoryName { get; set; } = string.Empty;

        // Navigation property: one category can have many movies.
        // EF Core uses this to wire up the foreign key relationship.
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
