using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IsPlatformu.Pages
{
    public class IstatistiklerModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IstatistiklerModel(ApplicationDbContext context)
        {
            _context = context;
        }

        // Ön yüze taşıyacağımız veri listeleri
        public List<BeceriIstatistik>? BeceriIstatistikleri { get; set; }
        public List<IsverenIstatistik>? IsverenIstatistikleri { get; set; }

        public async Task OnGetAsync()
        {
            // 1. SORGU: GROUP BY, JOIN ve Aggregate (Count) Kullanımı
            // FreelancerBeceri ara tablosu ile Beceri tablosunu birleştirip (Join/Include),
            // Beceri adına göre grupluyoruz (GroupBy) ve sayısını alıyoruz (Count).
            BeceriIstatistikleri = await _context.FreelancerBecerileri
                .Include(fb => fb.Beceri)
                .GroupBy(fb => fb.Beceri.Ad)
                .Select(g => new BeceriIstatistik
                {
                    BeceriAdi = g.Key,
                    KullaniciSayisi = g.Count()
                })
                .ToListAsync();

            // 2. SORGU: İşveren bazında ilan sayıları ve toplam bütçeleri
            IsverenIstatistikleri = await _context.Ilanlar
                .Include(i => i.Isveren)
                .GroupBy(i => new { i.Isveren!.Ad, i.Isveren.Soyad })
                .Select(g => new IsverenIstatistik
                {
                    IsverenAdSoyad = g.Key.Ad + " " + g.Key.Soyad,
                    IlanSayisi = g.Count(),
                    ToplamButce = g.Sum(i => i.Butce) // Aggregate fonksiyonu (Sum)
                })
                .ToListAsync();
        }
    }

    // Verileri tutmak için yardımcı sınıflar
    public class BeceriIstatistik 
    { 
        public string? BeceriAdi { get; set; } 
        public int KullaniciSayisi { get; set; } 
    }
    
    public class IsverenIstatistik 
    { 
        public string? IsverenAdSoyad { get; set; } 
        public int IlanSayisi { get; set; } 
        public decimal ToplamButce { get; set; } 
    }
}