using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages.Teklifler
{
    [Authorize(Roles = "Isveren")]
    public class KarsilastirModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public KarsilastirModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<IlanSecenekItem> IlanSecenekleri { get; set; } = new();
        public Ilan? SeciliIlan { get; set; }
        public bool SeciliIlanBulunamadi { get; set; }
        public bool SeciliIlandaKabulVarMi { get; set; }

        public decimal SeciliIlanButce { get; set; }
        public double SeciliIlanSure { get; set; }
        public decimal? EnDusukTeklifTutar { get; set; }
        public decimal? EnYuksekTeklifTutar { get; set; }
        public int BekleyenSayisi { get; set; }

        public List<AdayKarsilastirmaItem> Adaylar { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int? ilanId)
        {
            var isveren = await GetCurrentIsverenAsync();
            if (isveren == null) return RedirectToPage("/Index");

            var tumTeklifler = await _context.Teklifler
                .Include(t => t.Ilan)
                .Include(t => t.Freelancer)
                .Where(t => t.Ilan != null && t.Ilan.IsverenId == isveren.Id)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            if (!tumTeklifler.Any())
            {
                return Page();
            }

            // İşverenin teklif almış ilanlarını dropdown / sekmeler için grupla
            IlanSecenekleri = tumTeklifler
                .GroupBy(t => t.IlanId)
                .Select(g => new IlanSecenekItem
                {
                    IlanId = g.Key,
                    Baslik = g.First().Ilan?.Baslik ?? $"İlan #{g.Key}",
                    ToplamBasvuru = g.Count(),
                    BekleyenSayisi = g.Count(x => (x.Durum ?? "Bekliyor") == "Bekliyor")
                })
                .OrderByDescending(x => x.BekleyenSayisi > 0)
                .ThenByDescending(x => x.IlanId)
                .ToList();

            int? hedefIlanId = ilanId;
            if (hedefIlanId.HasValue)
            {
                if (!IlanSecenekleri.Any(x => x.IlanId == hedefIlanId.Value))
                {
                    SeciliIlanBulunamadi = true;
                    return Page();
                }
            }
            else
            {
                hedefIlanId = IlanSecenekleri.First().IlanId;
            }

            var seciliTeklifler = tumTeklifler
                .Where(t => t.IlanId == hedefIlanId.Value)
                .OrderByDescending(t => (t.Durum ?? "Bekliyor") == "Kabul Edildi")
                .ThenByDescending(t => (t.Durum ?? "Bekliyor") == "Teslim Edildi")
                .ThenByDescending(t => (t.Durum ?? "Bekliyor") == "Tamamlandı")
                .ThenByDescending(t => (t.Durum ?? "Bekliyor") == "Bekliyor")
                .ThenByDescending(t => t.Id)
                .ToList();

            SeciliIlan = seciliTeklifler.First().Ilan;
            SeciliIlanButce = TryParseDecimal(SeciliIlan?.Butce);
            SeciliIlanSure = TryParseDouble(SeciliIlan?.Sure);
            BekleyenSayisi = seciliTeklifler.Count(t => (t.Durum ?? "Bekliyor") == "Bekliyor");
            SeciliIlandaKabulVarMi = seciliTeklifler.Any(t =>
                t.Durum == "Kabul Edildi" || t.Durum == "Teslim Edildi" || t.Durum == "Tamamlandı");

            // Yalnızca seçili ilana başvuran freelancerların geçmiş tamamlanan işlerini getir
            var freelancerIds = seciliTeklifler.Select(t => t.FreelancerId).Distinct().ToList();
            var gecmisTamamlanan = await _context.Teklifler
                .Include(t => t.Ilan)
                    .ThenInclude(i => i!.Isveren)
                .Where(t => freelancerIds.Contains(t.FreelancerId) && t.Durum == "Tamamlandı")
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            var istatistikMap = freelancerIds.ToDictionary(
                fid => fid,
                fid => HesaplaIstatistik(gecmisTamamlanan.Where(x => x.FreelancerId == fid).ToList())
            );

            var fiyatlar = seciliTeklifler.Select(t => TryParseDecimal(t.Fiyat)).Where(f => f > 0).ToList();
            if (fiyatlar.Any())
            {
                EnDusukTeklifTutar = fiyatlar.Min();
                EnYuksekTeklifTutar = fiyatlar.Max();
            }

            foreach (var t in seciliTeklifler)
            {
                var fiyat = TryParseDecimal(t.Fiyat);
                int? farkYuzde = (SeciliIlanButce > 0 && fiyat > 0)
                    ? (int)Math.Round(((fiyat - SeciliIlanButce) / SeciliIlanButce) * 100m)
                    : (int?)null;

                var fAd = t.Freelancer?.Ad?.Trim() ?? "";
                var fSoyad = t.Freelancer?.Soyad?.Trim() ?? "";
                var tamAd = $"{fAd} {fSoyad}".Trim();
                if (string.IsNullOrEmpty(tamAd)) tamAd = "Freelancer";

                var beceriler = (t.Freelancer?.Beceriler ?? "")
                    .Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(b => b.Trim())
                    .Where(b => !string.IsNullOrEmpty(b))
                    .ToList();

                Adaylar.Add(new AdayKarsilastirmaItem
                {
                    TeklifId = t.Id,
                    IlanId = t.IlanId,
                    FreelancerId = t.FreelancerId,
                    AdSoyad = tamAd,
                    BasHarf = GetInitials(fAd, fSoyad),
                    Beceriler = beceriler,
                    Fiyat = fiyat,
                    ButceFarkYuzde = farkYuzde,
                    Mesaj = t.Mesaj ?? "",
                    Durum = t.Durum ?? "Bekliyor",
                    Istatistik = istatistikMap[t.FreelancerId]
                });
            }

            // Objektif karşılaştırma rozetleri (reddedilenler hariç; hepsi reddedildiyse tüm adaylar)
            var havuz = Adaylar.Where(a => a.Durum != "Reddedildi").ToList();
            if (havuz.Count < 2) havuz = Adaylar;

            if (havuz.Count >= 2)
            {
                var fiyatHavuzu = havuz.Where(a => a.Fiyat > 0).ToList();
                if (fiyatHavuzu.Any())
                {
                    var minFiyat = fiyatHavuzu.Min(a => a.Fiyat);
                    foreach (var a in fiyatHavuzu.Where(x => x.Fiyat == minFiyat))
                        a.EnDusukTeklif = true;
                }

                var puanHavuzu = havuz.Where(a => a.Istatistik.OrtalamaPuan.HasValue).ToList();
                if (puanHavuzu.Any())
                {
                    var maxPuan = puanHavuzu.Max(a => a.Istatistik.OrtalamaPuan!.Value);
                    foreach (var a in puanHavuzu.Where(x => Math.Abs(x.Istatistik.OrtalamaPuan!.Value - maxPuan) < 0.001))
                        a.EnYuksekPuan = true;
                }

                var deneyimHavuzu = havuz.Where(a => a.Istatistik.TamamlananIsSayisi > 0).ToList();
                if (deneyimHavuzu.Any())
                {
                    var maxIs = deneyimHavuzu.Max(a => a.Istatistik.TamamlananIsSayisi);
                    foreach (var a in deneyimHavuzu.Where(x => x.Istatistik.TamamlananIsSayisi == maxIs))
                        a.EnDeneyimli = true;
                }
            }

            return Page();
        }

        public async Task<IActionResult> OnPostKabulEtAsync(int teklifId)
        {
            var isveren = await GetCurrentIsverenAsync();
            if (isveren == null) return RedirectToPage("/Index");

            var kabulEdilen = await _context.Teklifler
                .Include(t => t.Ilan)
                .Include(t => t.Freelancer)
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.Ilan != null && t.Ilan.IsverenId == isveren.Id);

            if (kabulEdilen == null)
            {
                TempData["HataMesaji"] = "Teklif bulunamadı veya bu işlem için yetkiniz yok.";
                return RedirectToPage();
            }

            var baskaSecilenVarMi = await _context.Teklifler.AnyAsync(t =>
                t.IlanId == kabulEdilen.IlanId &&
                t.Id != teklifId &&
                (t.Durum == "Kabul Edildi" || t.Durum == "Teslim Edildi" || t.Durum == "Tamamlandı"));

            if (baskaSecilenVarMi)
            {
                TempData["HataMesaji"] = "Bu ilan için zaten kabul edilmiş veya tamamlanmış bir teklif bulunuyor.";
                return RedirectToPage(new { ilanId = kabulEdilen.IlanId });
            }

            if (kabulEdilen.Durum == "Bekliyor")
            {
                kabulEdilen.Durum = "Kabul Edildi";
                kabulEdilen.KabulTarihi = DateTime.Now;

                var digerBekleyenler = await _context.Teklifler
                    .Where(t => t.IlanId == kabulEdilen.IlanId && t.Id != teklifId && t.Durum == "Bekliyor")
                    .ToListAsync();

                foreach (var diger in digerBekleyenler)
                {
                    diger.Durum = "Reddedildi";
                }

                await _context.SaveChangesAsync();

                var ad = $"{kabulEdilen.Freelancer?.Ad} {kabulEdilen.Freelancer?.Soyad}".Trim();
                TempData["DurumMesaji"] = $"{ad} adlı freelancerın teklifi kabul edildi ve iş başlatıldı. Aynı ilandaki diğer bekleyen teklifler reddedildi.";
            }

            return RedirectToPage(new { ilanId = kabulEdilen.IlanId });
        }

        public async Task<IActionResult> OnPostReddetAsync(int teklifId)
        {
            var isveren = await GetCurrentIsverenAsync();
            if (isveren == null) return RedirectToPage("/Index");

            var teklif = await _context.Teklifler
                .Include(t => t.Ilan)
                .Include(t => t.Freelancer)
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.Ilan != null && t.Ilan.IsverenId == isveren.Id);

            if (teklif != null && teklif.Durum == "Bekliyor")
            {
                teklif.Durum = "Reddedildi";
                await _context.SaveChangesAsync();

                var ad = $"{teklif.Freelancer?.Ad} {teklif.Freelancer?.Soyad}".Trim();
                TempData["DurumMesaji"] = $"{ad} adlı freelancerın teklifi reddedildi.";
                return RedirectToPage(new { ilanId = teklif.IlanId });
            }

            return RedirectToPage(teklif != null ? new { ilanId = teklif.IlanId } : null);
        }

        private async Task<Isveren?> GetCurrentIsverenAsync()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return null;

            return await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == email);
        }

        private static FreelancerIstatistik HesaplaIstatistik(List<Teklif> tamamlananIsler)
        {
            var ist = new FreelancerIstatistik
            {
                TamamlananIsSayisi = tamamlananIsler.Count
            };

            var puanlilar = tamamlananIsler.Where(t => t.Puan.HasValue).ToList();
            ist.DegerlendirmeSayisi = puanlilar.Count;
            if (puanlilar.Any())
            {
                ist.OrtalamaPuan = puanlilar.Average(t => (double)t.Puan!.Value);
            }

            foreach (var islem in tamamlananIsler)
            {
                if (islem.KabulTarihi.HasValue && islem.TeslimTarihi.HasValue && islem.Ilan != null)
                {
                    var sureGun = TryParseDouble(islem.Ilan.Sure);
                    if (sureGun > 0)
                    {
                        var hedef = islem.KabulTarihi.Value.AddDays(sureGun);
                        var fark = hedef - islem.TeslimTarihi.Value;
                        ist.OlculenTeslimSayisi++;

                        if (fark.TotalSeconds >= 0)
                        {
                            ist.ZamanindaTeslimSayisi++;
                            if (fark.TotalMinutes >= 1)
                                ist.ErkenTeslimSayisi++;
                        }
                    }
                }

                if (islem.Puan.HasValue)
                {
                    var isverenAd = $"{islem.Ilan?.Isveren?.Ad} {islem.Ilan?.Isveren?.Soyad}".Trim();
                    ist.Yorumlar.Add(new FreelancerYorumItem
                    {
                        Puan = Math.Clamp(islem.Puan.Value, 0, 5),
                        Degerlendirme = islem.Degerlendirme ?? "",
                        IlanBaslik = islem.Ilan?.Baslik ?? "Tamamlanan İş",
                        IsverenAd = string.IsNullOrEmpty(isverenAd) ? "İşveren" : isverenAd,
                        TeslimTarihi = islem.TeslimTarihi
                    });
                }
            }

            return ist;
        }

        private static decimal TryParseDecimal(object? raw)
        {
            var str = Convert.ToString(raw, CultureInfo.InvariantCulture);
            return decimal.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0m;
        }

        private static double TryParseDouble(object? raw)
        {
            var str = Convert.ToString(raw, CultureInfo.InvariantCulture);
            return double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0d;
        }

        private static string GetInitials(string ad, string soyad)
        {
            var tr = new CultureInfo("tr-TR");
            var initials =
                (!string.IsNullOrEmpty(ad) ? ad.Substring(0, 1) : "") +
                (!string.IsNullOrEmpty(soyad) ? soyad.Substring(0, 1) : "");
            return string.IsNullOrEmpty(initials) ? "FL" : initials.ToUpper(tr);
        }

        public class IlanSecenekItem
        {
            public int IlanId { get; set; }
            public string Baslik { get; set; } = "";
            public int ToplamBasvuru { get; set; }
            public int BekleyenSayisi { get; set; }
        }

        public class AdayKarsilastirmaItem
        {
            public int TeklifId { get; set; }
            public int IlanId { get; set; }
            public int FreelancerId { get; set; }
            public string AdSoyad { get; set; } = "";
            public string BasHarf { get; set; } = "FL";
            public List<string> Beceriler { get; set; } = new();
            public decimal Fiyat { get; set; }
            public int? ButceFarkYuzde { get; set; }
            public string Mesaj { get; set; } = "";
            public string Durum { get; set; } = "Bekliyor";
            public FreelancerIstatistik Istatistik { get; set; } = new();

            public bool EnDusukTeklif { get; set; }
            public bool EnYuksekPuan { get; set; }
            public bool EnDeneyimli { get; set; }
        }

        public class FreelancerIstatistik
        {
            public int TamamlananIsSayisi { get; set; }
            public int DegerlendirmeSayisi { get; set; }
            public double? OrtalamaPuan { get; set; }
            public int OlculenTeslimSayisi { get; set; }
            public int ZamanindaTeslimSayisi { get; set; }
            public int ErkenTeslimSayisi { get; set; }
            public int? ZamanindaTeslimOrani => OlculenTeslimSayisi > 0
                ? (int)Math.Round((double)ZamanindaTeslimSayisi / OlculenTeslimSayisi * 100.0)
                : (int?)null;
            public List<FreelancerYorumItem> Yorumlar { get; set; } = new();
        }

        public class FreelancerYorumItem
        {
            public int Puan { get; set; }
            public string Degerlendirme { get; set; } = "";
            public string IlanBaslik { get; set; } = "";
            public string IsverenAd { get; set; } = "";
            public DateTime? TeslimTarihi { get; set; }
        }
    }
}