using Microsoft.EntityFrameworkCore;
using EksamensProjektWebApp.Models;

namespace EksamensProjektWebApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Bruger> Brugere { get; set; }
        public DbSet<Opgave> Opgaver { get; set; }
        public DbSet<Kategori> Kategorier { get; set; }
        public DbSet<UnderKategori> UnderKategorier { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 📚 FAG
            modelBuilder.Entity<Kategori>().HasData(
                new Kategori { Id = 1, Navn = "Matematik" },
                new Kategori { Id = 2, Navn = "Dansk" },
                new Kategori { Id = 3, Navn = "Engelsk" },
                new Kategori { Id = 4, Navn = "Fysik" }
            );

            // 🎓 UDDANNELSESNIVEAUER
            modelBuilder.Entity<UnderKategori>().HasData(
                new UnderKategori { Id = 1, Navn = "Folkeskole", KategoriId = 1 },
                new UnderKategori { Id = 2, Navn = "Gymnasie", KategoriId = 1 },
                new UnderKategori { Id = 3, Navn = "Universitet", KategoriId = 1 },

                new UnderKategori { Id = 4, Navn = "Folkeskole", KategoriId = 2 },
                new UnderKategori { Id = 5, Navn = "Gymnasie", KategoriId = 2 },

                new UnderKategori { Id = 6, Navn = "Folkeskole", KategoriId = 3 },
                new UnderKategori { Id = 7, Navn = "Gymnasie", KategoriId = 3 },

                new UnderKategori { Id = 8, Navn = "Gymnasie", KategoriId = 4 },
                new UnderKategori { Id = 9, Navn = "Universitet", KategoriId = 4 }
            );
        }
    }
}
