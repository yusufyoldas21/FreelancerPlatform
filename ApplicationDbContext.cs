using IsPlatformu.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IsPlatformu.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Freelancer> Freelancerlar { get; set; }
        public DbSet<Isveren> Isverenler { get; set; }
        public DbSet<Ilan> Ilanlar { get; set; }
        public DbSet<Teklif> Teklifler { get; set; }

        // N:N TABLOLARI
        public DbSet<Beceri> Beceriler { get; set; }
        public DbSet<FreelancerBeceri> FreelancerBecerileri { get; set; }
        public DbSet<IlanBeceri> IlanBecerileri { get; set; }

        // YENİ: CÜZDAN İŞLEMLERİ TABLOSU
        public DbSet<CuzdanIslemi> CuzdanIslemleri { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // Kimlik doğrulama (Identity) tabloları için zorunlu

            // 1. FreelancerBeceri tablosu için Birleşik Birincil Anahtar
            builder.Entity<FreelancerBeceri>()
                .HasKey(fb => new { fb.FreelancerId, fb.BeceriId });

            // 2. IlanBeceri tablosu için Birleşik Birincil Anahtar
            builder.Entity<IlanBeceri>()
                .HasKey(ib => new { ib.IlanId, ib.BeceriId });

            // 3. Varsayılan becerileri veritabanına ekleme (Seed Data)
            builder.Entity<Beceri>().HasData(
                new Beceri { Id = 1, Ad = "C#" },
                new Beceri { Id = 2, Ad = "ASP.NET Core" },
                new Beceri { Id = 3, Ad = "SQL Server" },
                new Beceri { Id = 4, Ad = "JavaScript" },
                new Beceri { Id = 5, Ad = "Mobil Geliştirme" },
                new Beceri { Id = 6, Ad = "Grafik Tasarım" }
            );

            // 4. Cüzdan ve bakiye alanları için SQL Server decimal hassasiyeti
            builder.Entity<Freelancer>()
                .Property(f => f.Bakiye)
                .HasColumnType("decimal(18,2)");

            builder.Entity<Isveren>()
                .Property(i => i.Bakiye)
                .HasColumnType("decimal(18,2)");

            builder.Entity<CuzdanIslemi>()
                .Property(c => c.Tutar)
                .HasColumnType("decimal(18,2)");
        }
    }
}