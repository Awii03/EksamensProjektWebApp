using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages
{
    public class OpretBrugerModel : PageModel
    {
        private readonly AppDbContext _context;

        public OpretBrugerModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Bruger Bruger { get; set; }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            if (_context.Brugere.Any(b => b.Email == Bruger.Email))
            {
                ModelState.AddModelError("", "Email findes allerede");
                return Page();
            }

            _context.Brugere.Add(Bruger);
            _context.SaveChanges();

            return RedirectToPage("/Login");
        }
    }
}
