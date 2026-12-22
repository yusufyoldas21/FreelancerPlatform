using System;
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

        public IList<Teklif> Teklifler { get; set; } = new List<Teklif>();

        // İşveren puanlarını tutacak sözlük
        public Dictionary<int, double> IsverenPuanlari { get; set; } = new Dictionary<int, double>();

        public async Task<IActionResult> OnGetAsync()
        {
            var freelancer = await GetCurrentFreelancerAsync();
            if (freelancer == null) return RedirectToPage("/Index");

            Teklifler = await _context.Teklifler
                .Include(t => t.Ilan)
                .ThenInclude(i => i!.Isveren)
                .Where(t => t.FreelancerId == freelancer.Id)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            // Başvurulan ilanların işverenlerine ait ortalama puanları hesapla
            var tumTamamlananIsler = await _context.Teklifler
                .Include(t => t.Ilan)
                .Where(t => t.Durum == "Tamamlandı" && t.IsverenIcinPuan.HasValue)
                .ToListAsync();

            foreach (var teklif in Teklifler)
            {
                if (teklif.Ilan != null && !IsverenPuanlari.ContainsKey(teklif.Ilan.IsverenId))
                {
                    var isverenTeklifleri = tumTamamlananIsler
                        .Where(t => t.Ilan != null && t.Ilan.IsverenId == teklif.Ilan.IsverenId)
                        .ToList();

                    if (isverenTeklifleri.Any())
                    {
                        IsverenPuanlari[teklif.Ilan.IsverenId] = isverenTeklifleri.Average(t => (double)t.IsverenIcinPuan!.Value);
                    }
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDuzenleAsync(int teklifId, decimal yeniFiyat, string yeniMesaj)
        {
            var freelancer = await GetCurrentFreelancerAsync();
            if (freelancer == null) return RedirectToPage("/Index");

            var teklif = await _context.Teklifler
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.FreelancerId == freelancer.Id);

            if (teklif != null && teklif.Durum == "Bekliyor" && yeniFiyat > 0)
            {
                teklif.Fiyat = yeniFiyat;
                teklif.Mesaj = yeniMesaj?.Trim();
                await _context.SaveChangesAsync();
                TempData["DurumMesaji"] = "Teklifiniz başarıyla güncellendi.";
            }

            return RedirectToPage();
        }

        // YENİ: Freelancer'ın işi erken veya süresinde teslim etmesi
        public async Task<IActionResult> OnPostTeslimEtAsync(int teklifId, string? teslimNotu)
        {
            var freelancer = await GetCurrentFreelancerAsync();
            if (freelancer == null) return RedirectToPage("/Index");

            var teklif = await _context.Teklifler
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.FreelancerId == freelancer.Id);

            if (teklif != null && teklif.Durum == "Kabul Edildi")
            {
                teklif.Durum = "Teslim Edildi";
                teklif.TeslimTarihi = DateTime.Now;
                teklif.TeslimNotu = string.IsNullOrWhiteSpace(teslimNotu) ? null : teslimNotu.Trim();
                await _context.SaveChangesAsync();
                TempData["DurumMesaji"] = "İş teslim edildi! İşverenin onayı bekleniyor.";
            }

            return RedirectToPage();
        }

        // İşveren işi tamamladıktan sonra freelancer'ın işvereni değerlendirmesi
        public async Task<IActionResult> OnPostIsvereniDegerlendirAsync(int teklifId, int puan, string degerlendirme)
        {
            var freelancer = await GetCurrentFreelancerAsync();
            if (freelancer == null) return RedirectToPage("/Index");

            var teklif = await _context.Teklifler
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.FreelancerId == freelancer.Id);

            // Sadece tamamlanmış ve henüz puanlanmamış işler için değerlendirme kaydedilir
            if (teklif != null &&
                teklif.Durum == "Tamamlandı" &&
                !teklif.IsverenIcinPuan.HasValue &&
                !string.IsNullOrWhiteSpace(degerlendirme))
            {
                teklif.IsverenIcinPuan = Math.Clamp(puan, 1, 5);
                teklif.IsverenIcinDegerlendirme = degerlendirme.Trim();
                await _context.SaveChangesAsync();
                TempData["DurumMesaji"] = "İşveren değerlendirmeniz kaydedildi. Teşekkür ederiz!";
            }

            return RedirectToPage();
        }

        private async Task<Freelancer?> GetCurrentFreelancerAsync()
        {
            var currentUserEmail = User.Identity?.Name;
            if (string.IsNullOrEmpty(currentUserEmail)) return null;

            return await _context.Freelancerlar
                .FirstOrDefaultAsync(f => f.Eposta == currentUserEmail);
        }
    }
}