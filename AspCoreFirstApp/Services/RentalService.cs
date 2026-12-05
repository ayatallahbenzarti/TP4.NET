using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AspCoreFirstApp.Services
{
    public class RentalService
    {
        private readonly ApplicationDbContext _catalogDb;
        private readonly RentalDbContext _rentalDb;

        public RentalService(
            ApplicationDbContext catalogDb,
            RentalDbContext rentalDb)
        {
            _catalogDb = catalogDb;
            _rentalDb = rentalDb;
        }
        
        public async Task<(bool Success, string? Error)> RentAsync(
            int movieId, int customerId)
        {
            bool customerExists = await _rentalDb.Customers
                .AnyAsync(c => c.Id == customerId);

            if (!customerExists)
            {
                return (false, "Ce client n’existe pas.");
            }

            int updatedRows = await _catalogDb.Movies
                .Where(m => m.Id == movieId && m.IsAvailable)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.IsAvailable, false));

            if (updatedRows == 0)
            {
                return (false, "Ce film est introuvable ou déjà loué.");
            }
//transaction importante
            var rental = new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            };

            _rentalDb.Rentals.Add(rental);

            try
            {
                await _rentalDb.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                _rentalDb.Entry(rental).State = EntityState.Detached;

                await _catalogDb.Movies
                    .Where(m => m.Id == movieId && !m.IsAvailable)
                    .ExecuteUpdateAsync(setters => setters
                        .SetProperty(m => m.IsAvailable, true));

                return (false, "La location n'a pas pu être enregistrée.");
            }

            return (true, null);
        }
    }
}
