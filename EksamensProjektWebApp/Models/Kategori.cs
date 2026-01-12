using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EksamensProjektWebApp.Models
{
    public class Kategori
    {
        public int Id { get; set; }

        [Required]
        public string Navn { get; set; }

        // Underkategorier
        public List<UnderKategori> UnderKategorier { get; set; } = new();
    }
}
