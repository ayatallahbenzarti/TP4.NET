using AspCoreFirstApp.Models;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.ViewModels;
using AspCoreFirstApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly ReviewService _reviewService;
        private readonly RentalService _rentalService;
        private readonly RentalDbContext _rentalDb;

        public MovieController(
            ApplicationDbContext db,
            ReviewService reviewService,
            RentalService rentalService,
            RentalDbContext rentalDb)
        {
            _db = db;
            _reviewService = reviewService;
            _rentalService = rentalService;
            _rentalDb = rentalDb;
        }

        // GET: MovieController
        [HttpGet("/Movie")]
        [HttpGet("/Movie/Index")]
        public async Task<IActionResult> Index(
    string? sortOrder, int page = 1, int pageSize = 5)
        {
            // On affiche 5 films par défaut et on limite la taille de page à 1–50.
            //math.Clamp() est une méthode qui limite une valeur à un intervalle donné. Ici, on s'assure que pageSize est compris entre 1 et 50.
            pageSize = Math.Clamp(pageSize, 1, 50);

            // On prépare la requête avec le genre de chaque film pour l'affichage.
            var query = _db.Movies
                .Include(movie => movie.Genre)
                .AsNoTracking();

            // On calcule le nombre de pages avant de récupérer les films de la page.
            // Par exemple, 12 films à raison de 5 par page donnent 3 pages.
            // On garde au moins une page, même si la liste est vide.
            var totalMovies = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling((double)totalMovies / pageSize));
            page = Math.Clamp(page, 1, totalPages);

            // On trie de Z à A avec "name_desc", et de A à Z par défaut.
            // L'ID départage les films qui ont le même nom.
    
            var sortedMovies = sortOrder == "name_desc"
                ? query.OrderByDescending(movie => movie.Name).ThenBy(movie => movie.Id)
                : query.OrderBy(movie => movie.Name).ThenBy(movie => movie.Id);

            // Pour la page 2 de 5 films, on saute les 5 premiers et on prend les 5 suivants.
            var movies = await sortedMovies
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Les liens Précédent et Suivant conservent le tri actuel.
            // Le lien Nom utilise le tri inverse au prochain clic.
            ViewBag.CurrentSort = sortOrder;
            ViewBag.NextNameSort = sortOrder == "name_desc" ? "name_asc" : "name_desc";

            // La vue utilise ces valeurs pour afficher la page et construire les liens.
            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = totalPages;

            return View(movies);
        }
        //	Ya9ra les genres, les trie par nom et construit la liste déroulante dans ViewBag.Genres. Par exemple, tu vois Action dans le menu, et le formulaire envoie son ID. Le paramètre genreId sert à présélectionner le genre dans Edit.
        private async Task ChargerGenresAsync(int? genreId = null)
        {
            var genres = await _db.Genres
                .AsNoTracking()
                .OrderBy(genre => genre.Name)
                .ToListAsync();

            ViewBag.Genres = new SelectList(
                genres, nameof(Genre.Id), nameof(Genre.Name), genreId);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await ChargerGenresAsync();
            return View(new Movie());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (string.IsNullOrWhiteSpace(movie.Name))
            {
                ModelState.AddModelError(nameof(Movie.Name), "Saisis le nom du film.");
            }

            if (!await _db.Genres.AnyAsync(genre => genre.Id == movie.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Choisis un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                await ChargerGenresAsync(movie.GenreId);
                return View(movie);
            }

            movie.Name = movie.Name?.Trim();
            movie.IsAvailable = true;
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("/Movie/Edit/{id:int}")]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie is null)
            {
                return NotFound();
            }

            await ChargerGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost("/Movie/Edit/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, [Bind("Name,GenreId")] Movie saisie)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie is null)
            {
                return NotFound();
            }

            if (!await _db.Genres.AnyAsync(genre => genre.Id == saisie.GenreId))
            {
                ModelState.AddModelError(nameof(Movie.GenreId), "Choisis un genre valide.");
            }

            if (!ModelState.IsValid)
            {
                saisie.Id = id;
                await ChargerGenresAsync(saisie.GenreId);
                return View(saisie);
            }

            movie.Name = saisie.Name;
            movie.GenreId = saisie.GenreId;
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        [HttpGet("/Movie/released/{year:int:length(4)}/{month:int:range(1,12)?}")]
        public IActionResult ByRelease(int year, int? month)
        {
            return Content($"Année = {year}, mois = {month?.ToString() ?? "non précisé"}");
        }

        private static List<Customer> GetAllCustomers()
        {
            return new List<Customer>
    {
        new Customer { Id = 1, Name = "Ahmed" },
        new Customer { Id = 2, Name = "Sarra" }
    };
        }

        public async Task<IActionResult> Details(int id)
        {
            var movie = await _db.Movies.Include(movie=>movie.Genre).AsNoTracking().FirstOrDefaultAsync(movie => movie.Id == id);

            if (movie is null)
            {
                return NotFound();
            }
            var reviews = await _reviewService.GetByMovieIdAsync(movie.Id);
            return View(new MovieCustomerViewModel
            {
                Movie = movie,
                Customers = await _rentalDb.Customers
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .ToListAsync(),
                Reviews = reviews,
                AverageRating = _reviewService.GetAverageRating(reviews)
            });
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rent(int movieId, int customerId)
        {
            var (success, error) = await _rentalService.RentAsync(movieId, customerId);

            if (!success)
            {
                TempData["RentalError"] = error ?? "La location a échoué.";
            }

            return RedirectToAction(nameof(Details), new { id = movieId });
        }
        public IActionResult CustomerDetails(int id)
        {
            var customer = GetAllCustomers().FirstOrDefault(customer => customer.Id == id);

            return Content(customer?.Name ?? "Client introuvable");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddReview(
    int movieId, int rating, string? comment)
        {
            bool movieExists = await _db.Movies.AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                return NotFound();
            }

            if (!ModelState.IsValid || rating < 1 || rating > 5)
            {
                TempData["ReviewError"] = "Choisis une note entre 1 et 5.";
                return RedirectToAction(nameof(Details), new { id = movieId });
            }

            var review = new MovieReview
            {
                MovieId = movieId,
                Rating = rating,
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim()
            };

            await _reviewService.AddAsync(review);

            return RedirectToAction(nameof(Details), new { id = movieId });
        }   
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _db.Movies
                .Include(movie => movie.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(movie => movie.Id == id);

            if (movie is null)
            {
                return NotFound();
            }

            return View(movie);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);

            if (movie is null)
            {
                return NotFound();
            }

            _db.Movies.Remove(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
