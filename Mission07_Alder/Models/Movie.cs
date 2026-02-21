using System.ComponentModel.DataAnnotations;

namespace Mission07_Alder.Models
{
    // Represents a single movie record in Joel Hilton's film collection.
    // Schema updated for Mission07: Category is now a FK, CopiedToPlex added.
    public class Movie
    {
        // Primary key for the Movies table.
        [Key]
        public int MovieId { get; set; }

        // Foreign key pointing to the Categories table.
        // Nullable in the DB, so int? here.
        public int? CategoryId { get; set; }

        // Navigation property: gives us access to the full Category object.
        // The ? means it can be null if no category is assigned.
        public Category? Category { get; set; }

        // Movie title -- required per assignment.
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = string.Empty;

        // Release year -- required, must be >= 1888 (first film ever made).
        [Required(ErrorMessage = "Year is required.")]
        [Range(1888, 2100, ErrorMessage = "Enter a valid year (1888 or later).")]
        public int Year { get; set; }

        // Director name -- nullable in new schema (some entries may be unknown).
        public string? Director { get; set; }

        // MPAA rating -- nullable in new schema.
        public string? Rating { get; set; }

        // Whether this is an edited/clean version -- required per assignment.
        [Required]
        public bool Edited { get; set; }

        // Who the movie is currently lent to (optional).
        [Display(Name = "Lent To")]
        public string? LentTo { get; set; }

        // Whether the movie has been copied to Plex -- new required field.
        [Required]
        [Display(Name = "Copied to Plex")]
        public bool CopiedToPlex { get; set; }

        // Optional notes, limited to 25 characters.
        [StringLength(25, ErrorMessage = "Notes must be 25 characters or fewer.")]
        public string? Notes { get; set; }
    }
}
