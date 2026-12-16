using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages.Teklifler
{
    [Authorize(Roles = "Freelancer")] 
    public class BasvurularimModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public BasvurularimModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Teklif> Teklifler { get; set; } = default!;

     // İşveren puanlarını tutacak sözlük
        public Dictionary<int, double> IsverenPuanlari { get; set; } = new Dictionary<int, double>();

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUserEmail)) return RedirectToPage("/Index");

            var freelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == currentUserEmail);
            if (freelancer == null) return RedirectToPage("/Index");

            Teklifler = await _context.Teklifler
                .Include(t => t.Ilan)
                .ThenInclude(i => i!.Isveren)
                .Where(t => t.FreelancerId == freelancer.Id)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            // YENİ: Başvurulan ilanların İşverenlerine ait ortalama puanları hesapla
            var tumTamamlananIsler = await _context.Teklifler
                .Include(t => t.Ilan)
                .Where(t => t.Durum == "Tamamlandı" && t.IsverenIcinPuan.HasValue)
                .ToListAsync();

            foreach (var teklif in Teklifler)
            {
                if (teklif.Ilan != null && !IsverenPuanlari.ContainsKey(teklif.Ilan.IsverenId))
                {
                    var isverenTeklifleri = tumTamamlananIsler.Where(t => t.Ilan != null && t.Ilan.IsverenId == teklif.Ilan.IsverenId).ToList();
                    if (isverenTeklifleri.Any())
                    {
                        IsverenPuanlari[teklif.Ilan.IsverenId] = isverenTeklifleri.Average(t => t.IsverenIcinPuan.Value);
                    }
                }
            }
            return Page();
        }

        public async Task<IActionResult> OnPostDuzenleAsync(int teklifId, decimal yeniFiyat, string yeniMesaj)
        {
            var teklif = await _context.Teklifler.FindAsync(teklifId);
            
            if (teklif != null && teklif.Durum == "Bekliyor")
            {
                teklif.Fiyat = yeniFiyat;
                teklif.Mesaj = yeniMesaj;
                await _context.SaveChangesAsync();
            }
            
            return RedirectToPage();
        }
        // YENİ EKLENEN: İşvereni Değerlendirme Fonksiyonu
        public async Task<IActionResult> OnPostIsvereniDegerlendirAsync(int teklifId, int puan, string degerlendirme)
        {
            var teklif = await _context.Teklifler.FindAsync(teklifId);
            // Sadece tamamlanmış işler için işverene puan verilebilir
            if (teklif != null && teklif.Durum == "Tamamlandı")
            {
                teklif.IsverenIcinPuan = puan;
                teklif.IsverenIcinDegerlendirme = degerlendirme;
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}