namespace EksamensProjektWebApp.Models
{
    public class Opgave
    {
        public int Id { get; set; }

        public string Titel { get; set; }
        public string Beskrivelse { get; set; }

        // 🔗 KATEGORI
        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }

        // 🔗 UNDERKATEGORI
        public int UnderKategoriId { get; set; }
        public UnderKategori UnderKategori { get; set; }

        // 🔗 BRUGER
        public int BrugerId { get; set; }
        public Bruger Bruger { get; set; }

        public string? PdfFilNavn { get; set; }

    }
}
