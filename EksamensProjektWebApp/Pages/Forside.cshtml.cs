using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EksamensProjektWebApp.Data;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Pages
{
    public class ForsideModel : PageModel
    {
        private readonly AppDbContext _context;

        public ForsideModel(AppDbContext context)
        {
            _context = context;
        }

        // 🔍 SØGEFELTER
        [BindProperty(SupportsGet = true)]
        public int? KategoriId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? UnderKategoriId { get; set; }

        public List<SelectListItem> KategoriListe { get; set; } = new();
        public List<SelectListItem> UnderKategoriListe { get; set; } = new();

        public List<Opgave> Opgaver { get; set; } = new();

        public async Task OnGetAsync()
        {
            // 🔽 KATEGORI DROPDOWN
            KategoriListe = _context.Kategorier
                .Select(k => new SelectListItem
                {
                    Value = k.Id.ToString(),
                    Text = k.Navn
                })
                .ToList();

            // 🔽 UNDERKATEGORI (bruges hvis kategori allerede er valgt)
            if (KategoriId.HasValue)
            {
                UnderKategoriListe = _context.UnderKategorier
                    .Where(u => u.KategoriId == KategoriId)
                    .Select(u => new SelectListItem
                    {
                        Value = u.Id.ToString(),
                        Text = u.Navn
                    })
                    .ToList();
            }

            // 📋 OPGAver
            var query = _context.Opgaver
                .Include(o => o.Kategori)
                .Include(o => o.UnderKategori)
                .AsQueryable();

            if (KategoriId.HasValue)
                query = query.Where(o => o.KategoriId == KategoriId);

            if (UnderKategoriId.HasValue)
                query = query.Where(o => o.UnderKategoriId == UnderKategoriId);

            Opgaver = await query.ToListAsync();
        }

        // 🔥 AJAX ENDPOINT TIL AFHÆNGIGE DROPDOWNS
        public JsonResult OnGetUnderKategorier(int kategoriId)
        {
            var data = _context.UnderKategorier
                .Where(u => u.KategoriId == kategoriId)
                .Select(u => new { u.Id, u.Navn })
                .ToList();

            return new JsonResult(data);
        }
    }
}
