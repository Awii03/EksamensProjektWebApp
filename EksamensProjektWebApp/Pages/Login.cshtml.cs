using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using EksamensProjektWebApp.Data;

namespace EksamensProjektWebApp.Pages
{
    public class LoginModel : PageModel
    {
        private readonly AppDbContext _context;

        public LoginModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        public string ErrorMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            var bruger = await _context.Brugere
                .FirstOrDefaultAsync(b => b.Email == Email && b.Password == Password);

            if (bruger == null)
            {
                ErrorMessage = "Forkert email eller password";
                return Page();
            }

            // GEM LOGIN I SESSION
            HttpContext.Session.SetInt32("BrugerId", bruger.Id);
            HttpContext.Session.SetString("BrugerNavn", bruger.Navn);
            HttpContext.Session.SetString("ErAdmin", bruger.ErAdmin.ToString());

            return RedirectToPage("/Forside");
        }
    }
}
