using Microsoft.AspNetCore.Mvc;
using Mission07_Alder.Data;
using Mission07_Alder.Models;

namespace Mission07_Alder.Controllers
{
    // Handles creating new Movie records.
    // GET: /Movies/Add shows the form
    // POST: /Movies/Add validates input and saves to SQLite
    public class MoviesController : Controller
    {
        private readonly MovieCollectionContext _context;

        public MoviesController(MovieCollectionContext context)
        {
            _context = context;
        }

        // Shows the "Add Movie" form.
        [HttpGet]
        public IActionResult Add()
        {
            return View(new Movie());
        }

        // Accepts the form submission and saves the movie to the database.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Movie movie)
        {
            // Server-side validation using DataAnnotations in the Movie model.
            if (!ModelState.IsValid)
            {
                // If validation fails, re-display the form with validation messages.
                return View(movie);
            }

            // Add to the database and persist the change.
            _context.Movies.Add(movie);
            _context.SaveChanges();

            // Show a simple confirmation page.
            return View("Confirmation", movie);
        }
    }
}