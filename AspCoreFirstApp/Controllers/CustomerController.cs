using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering; 

namespace AspCoreFirstApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly RentalDbContext _db;
        public CustomerController(RentalDbContext db)
        {
            _db = db;
        }
        // GET: CustomerController
        public async Task<IActionResult> Index()
        {
            var queryInclude = _db.Customers
    .AsNoTracking()
    .Include(c => c.MembershipType)
    .OrderBy(c => c.Name);

            var querySelect = _db.Customers
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    c.Name,
                    c.Email,
                    MembershipName = c.MembershipType!.Name,
                    DiscountPercent = c.MembershipType!.DiscountPercent
                });

            Console.WriteLine("SQL avec Include");
            Console.WriteLine(queryInclude.ToQueryString());

            Console.WriteLine("SQL avec Select");
            Console.WriteLine(querySelect.ToQueryString());

            return View(await queryInclude.ToListAsync());
        }
        public IActionResult Create()
        {
            LoadMemberships();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Customer c)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Errors = ModelState.Values
    .SelectMany(value => value.Errors)
    .Select(error => error.ErrorMessage)
    .ToList();
                ViewBag.Memberships = _db.MembershipTypes.AsNoTracking().Select(m => new SelectListItem
                { Text = m.Name, Value = m.Id.ToString() }).ToList();
                return View(c);
            }
            _db.Customers.Add(c);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        private void LoadMemberships()
        {
            ViewBag.Memberships = _db.MembershipTypes
                .AsNoTracking()
                .Select(m => new SelectListItem { Text = m.Name, Value = m.Id.ToString() })
                .ToList();
        }


    }
}
