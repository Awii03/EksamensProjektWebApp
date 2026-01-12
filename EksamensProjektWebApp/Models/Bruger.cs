using System.ComponentModel.DataAnnotations;

namespace EksamensProjektWebApp.Models
{
    public class Bruger
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Navn er påkrævet")]
        public string Navn { get; set; }

        [Required(ErrorMessage = "Email er påkrævet")]
        [EmailAddress(ErrorMessage = "Ugyldig email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password er påkrævet")]
        [MinLength(6, ErrorMessage = "Minimum 6 tegn")]
        public string Password { get; set; }

        // 🔐 Admin-rolle
        public bool ErAdmin { get; set; } = false;
    }
}
