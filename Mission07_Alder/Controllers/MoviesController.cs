using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission07_Alder.Data;
using Mission07_Alder.Models;

namespace Mission07_Alder.Controllers
{
    // Handles all movie CRUD operations:
    //   GET  /Movies         -> list of all movies
    //   GET  /Movies/Add     -> add form
    //   POST /Movies/Add     -> save new movie
    //   GET  /Movies/Edit/5  -> edit form pre-filled
    //   POST /Movies/Edit/5  -> save changes
    //   POST /Movies/Delete/5 -> remove movie
    public class MoviesController : Controller
    {
        private readonly MovieCollectionContext _context;

        public MoviesController(MovieCollectionContext context)
        {
            _context = context;
        }

        // ---------------------------------------------------------------
        // INDEX -- Show all movies in a Bootstrap table
        // ---------------------------------------------------------------
        [HttpGet]
        public IActionResult Index()
        {
            // .Include(m => m.Category) tells EF Core to also load the related
            // Category row so we can display CategoryName in the table.
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // ---------------------------------------------------------------
        // ADD -- Show the form
        // ---------------------------------------------------------------
        [HttpGet]
        public IActionResult Add()
        {
            // Load categories into a SelectList so the view can render a dropdown.
            // ViewBag is a dynamic bag that passes data from controller -> view.
            LoadCategoryDropdown(selectedId: null);
            return View(new Movie());
        }

        // ADD -- Save the new movie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                // Re-populate dropdown before returning the form with errors.
                LoadCategoryDropdown(movie.CategoryId);
                return View(movie);
            }

            _context.Movies.Add(movie);
            _context.SaveChanges();

            return View("Confirmation", movie);
        }

        // ---------------------------------------------------------------
        // EDIT -- Show the pre-filled form
        // ---------------------------------------------------------------
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Find the movie by its primary key.
            var movie = _context.Movies.Find(id);

            if (movie == null)
            {
                // Return a 404 if the ID doesn't exist (e.g., someone typed a bad URL).
                return NotFound();
            }

            // Pre-select the movie's current category in the dropdown.
            LoadCategoryDropdown(movie.CategoryId);
            return View(movie);
        }

        // EDIT -- Save the changes
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Movie movie)
        {
            if (!ModelState.IsValid)
            {
                LoadCategoryDropdown(movie.CategoryId);
                return View(movie);
            }

            // .Update() marks ALL fields on the entity as modified so EF saves them all.
            _context.Movies.Update(movie);
            _context.SaveChanges();

            // After a successful edit, send the user back to the full list.
            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------------
        // DELETE -- Remove a movie (POST only to prevent accidental GETs)
        // ---------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);

            if (movie != null)
            {
                _context.Movies.Remove(movie);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------------
        // HELPER -- builds the category dropdown and puts it in ViewBag
        // ---------------------------------------------------------------
        private void LoadCategoryDropdown(int? selectedId)
        {
            // SelectList(items, valueField, textField, selectedValue)
            // This creates the <option> list for the Category <select> element.
            ViewBag.Categories = new SelectList(
                _context.Categories.OrderBy(c => c.CategoryName),
                "CategoryId",
                "CategoryName",
                selectedId
            );
        }
    }
}
