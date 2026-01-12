using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages
{
    public class OpretOpgaveModel : PageModel
    {
        private readonly AppDbContext _context;

        public OpretOpgaveModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Opgave Opgave { get; set; } = new();

        [BindProperty]
        public IFormFile? PdfFil { get; set; }

        public List<SelectListItem> KategoriListe { get; set; } = new();
        public List<SelectListItem> UnderKategoriListe { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            if (HttpContext.Session.GetInt32("BrugerId") == null)
                return RedirectToPage("/Login");

            await LoadDropdowns();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int? brugerId = HttpContext.Session.GetInt32("BrugerId");
            if (brugerId == null)
                return RedirectToPage("/Login");

            await LoadDropdowns();

            if (!ModelState.IsValid)
                return Page();

            Opgave.BrugerId = brugerId.Value;

            // 📄 PDF upload
            if (PdfFil != null && PdfFil.Length > 0)
            {
                var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/pdfs");
                Directory.CreateDirectory(folder);

                var fileName = Guid.NewGuid() + Path.GetExtension(PdfFil.FileName);
                var filePath = Path.Combine(folder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await PdfFil.CopyToAsync(stream);

                Opgave.PdfFilNavn = fileName;
            }

            _context.Opgaver.Add(Opgave);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Forside");
        }

        private async Task LoadDropdowns()
        {
            KategoriListe = await _context.Kategorier
                .Select(k => new SelectListItem
                {
                    Value = k.Id.ToString(),
                    Text = k.Navn
                })
                .ToListAsync();

            UnderKategoriListe = await _context.UnderKategorier
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Navn
                })
                .ToListAsync();
        }
    }
}
