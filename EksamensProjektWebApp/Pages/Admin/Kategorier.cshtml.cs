using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages.Admin
{
    public class KategorierModel : PageModel
    {
        private readonly AppDbContext _context;

        public KategorierModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Kategori NyKategori { get; set; } = new();

        public List<Kategori> Kategorier { get; set; } = new();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("ErAdmin") != "True")
                return RedirectToPage("/Login");

            Kategorier = _context.Kategorier.ToList();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
                return Page();

            _context.Kategorier.Add(NyKategori);
            _context.SaveChanges();

            return RedirectToPage();
        }
    }
}
