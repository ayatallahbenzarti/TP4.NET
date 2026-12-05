using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.ViewModels
{
    public class MovieCustomerViewModel
    {
        // init le faites 5tart movie wl costumer fl creation d'objet maadch tnajam tbaddalhom
        public required Movie Movie { get; init; }
       
        public required List<Customer> Customers { get; init; }
        public List<MovieReview> Reviews { get; set; } = new();
        public double? AverageRating { get; set; }
    }
}
