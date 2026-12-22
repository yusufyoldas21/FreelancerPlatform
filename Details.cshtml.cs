using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages.Freelancerlar
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Freelancer Freelancer { get; set; } = default!;
        public IList<Teklif> TamamlananIsler { get; set; } = new List<Teklif>();

        public int TamamlananIsSayisi { get; set; }
        public int DegerlendirmeSayisi { get; set; }
        public int AktifIsSayisi { get; set; }
        public double OrtalamaPuan { get; set; }

        public int OlculenTeslimSayisi { get; set; }
        public int ZamanindaTeslimSayisi { get; set; }
        public int ErkenTeslimSayisi { get; set; }
        public int? ZamanindaTeslimOrani => OlculenTeslimSayisi > 0
            ? (int)Math.Round((double)ZamanindaTeslimSayisi / OlculenTeslimSayisi * 100.0)
            : (int?)null;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var freelancer = await _context.Freelancerlar
                .FirstOrDefaultAsync(m => m.Id == id.Value);

            if (freelancer == null) return NotFound();

            Freelancer = freelancer;

            AktifIsSayisi = await _context.Teklifler
                .CountAsync(t => t.FreelancerId == id.Value &&
                    (t.Durum == "Kabul Edildi" || t.Durum == "Teslim Edildi"));

            // Puanlanmamış tamamlanan işler de portföyde görünsün diye Puan.HasValue filtresi kaldırıldı
            TamamlananIsler = await _context.Teklifler
                .Include(t => t.Ilan)
                .ThenInclude(i => i!.Isveren)
                .Where(t => t.FreelancerId == id.Value && t.Durum == "Tamamlandı")
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            TamamlananIsSayisi = TamamlananIsler.Count;

            // Ortalama puan yalnızca gerçekten puan verilmiş işler üzerinden hesaplanır
            var puanliIsler = TamamlananIsler
                .Where(t => t.Puan.HasValue)
                .ToList();

            DegerlendirmeSayisi = puanliIsler.Count;
            if (puanliIsler.Any())
            {
                OrtalamaPuan = puanliIsler.Average(t => (double)t.Puan!.Value);
            }

            // Zamanında / erken teslim metrikleri
            var invCulture = CultureInfo.InvariantCulture;
            foreach (var islem in TamamlananIsler)
            {
                if (islem.KabulTarihi.HasValue && islem.TeslimTarihi.HasValue && islem.Ilan != null)
                {
                    if (double.TryParse(Convert.ToString(islem.Ilan.Sure, invCulture), NumberStyles.Any, invCulture, out var sureGun) && sureGun > 0)
                    {
                        var hedefTarih = islem.KabulTarihi.Value.AddDays(sureGun);
                        var fark = hedefTarih - islem.TeslimTarihi.Value;
                        OlculenTeslimSayisi++;

                        if (fark.TotalSeconds >= 0)
                        {
                            ZamanindaTeslimSayisi++;
                            if (fark.TotalMinutes >= 1)
                            {
                                ErkenTeslimSayisi++;
                            }
                        }
                    }
                }
            }

            return Page();
        }
    }
}