using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages.Admin
{
    public class BrugereModel : PageModel
    {
        private readonly AppDbContext _context;

        public BrugereModel(AppDbContext context)
        {
            _context = context;
        }

        public List<Bruger> Brugere { get; set; }

        public IActionResult OnGet()
        {
            // 🔐 ADMIN-TJEK
            if (HttpContext.Session.GetString("ErAdmin") != "True")
            {
                return RedirectToPage("/Login");
            }

            Brugere = _context.Brugere.ToList();
            return Page();
        }

        public IActionResult OnPostDelete(int id)
        {
            if (HttpContext.Session.GetString("ErAdmin") != "True")
            {
                return RedirectToPage("/Login");
            }

            var bruger = _context.Brugere.FirstOrDefault(b => b.Id == id);

            if (bruger != null)
            {
                _context.Brugere.Remove(bruger);
                _context.SaveChanges();
            }

            return RedirectToPage();
        }
    }
}
