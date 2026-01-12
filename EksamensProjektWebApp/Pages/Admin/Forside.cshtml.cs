using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EksamensProjektWebApp.Pages.Admin
{
    public class ForsideModel : PageModel
    {
        public IActionResult OnGet()
        {
            // 🔐 ADMIN-TJEK
            if (HttpContext.Session.GetString("ErAdmin") != "True")
            {
                return RedirectToPage("/Login");
            }

            return Page();
        }
    }
}
