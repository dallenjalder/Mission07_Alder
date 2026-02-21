using System.ComponentModel.DataAnnotations;

namespace Mission07_Alder.Models
{
    // Represents a single movie record in Joel Hilton's film collection.
    // Required fields: Category, Title, Year, Director, Rating.
    // Optional fields: Edited, LentTo, Notes (Notes limited to 25 characters).
    public class Movie
    {
        // Primary key for the Movies table.
        [Key]
        public int MovieId { get; set; }

        // Movie genre/category (required).
        [Required(ErrorMessage = "Category is required.")]
        public string Category { get; set; } = string.Empty;

        // Movie title (required).
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        // Release year (required). 1888 is commonly used as the earliest film year.
        [Required(ErrorMessage = "Year is required.")]
        [Range(1888, 2100, ErrorMessage = "Enter a valid year.")]
        public int Year { get; set; }

        // Director name (required).
        [Required(ErrorMessage = "Director is required.")]
        public string Director { get; set; } = string.Empty;

        // Rating (required). The form enforces G, PG, PG-13, R via dropdown.
        [Required(ErrorMessage = "Rating is required.")]
        public string Rating { get; set; } = string.Empty;

        // Whether this is an edited version.
        // Rubric: not required, so no [Required] attribute.
        public bool Edited { get; set; }

        // Who the movie is lent to (optional).
        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        // Notes (optional), limited to 25 characters by rubric requirement.
        [StringLength(25, ErrorMessage = "Notes must be 25 characters or fewer.")]
        public string? Notes { get; set; }
    }
}