using System.ComponentModel.DataAnnotations;

namespace EksamensProjektWebApp.Models
{
    public class UnderKategori
    {
        public int Id { get; set; }

        [Required]
        public string Navn { get; set; }

        // Relation til Kategori
        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }
    }
}
