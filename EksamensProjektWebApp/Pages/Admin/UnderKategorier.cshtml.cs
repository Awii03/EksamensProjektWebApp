using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages.Admin
{
    public class UnderKategorierModel : PageModel
    {
        private readonly AppDbContext _context;

        public UnderKategorierModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public UnderKategori NyUnderKategori { get; set; } = new();

        public List<UnderKategori> UnderKategorier { get; set; } = new();
        public List<SelectListItem> KategoriListe { get; set; } = new();

        public IActionResult OnGet()
        {
            if (HttpContext.Session.GetString("ErAdmin") != "True")
                return RedirectToPage("/Login");

            LoadData();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                LoadData();
                return Page();
            }

            _context.UnderKategorier.Add(NyUnderKategori);
            _context.SaveChanges();

            return RedirectToPage();
        }

        private void LoadData()
        {
            UnderKategorier = _context.UnderKategorier
                .OrderBy(u => u.KategoriId)
                .ToList();

            KategoriListe = _context.Kategorier
                .Select(k => new SelectListItem
                {
                    Value = k.Id.ToString(),
                    Text = k.Navn
                }).ToList();
        }
    }
}
