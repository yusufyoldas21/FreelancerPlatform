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
using System.Text.RegularExpressions;

namespace IsPlatformu.Pages.Cuzdan
{
    [Authorize(Roles = "Isveren,Freelancer")]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private static readonly CultureInfo TrCulture = new CultureInfo("tr-TR");

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public bool IsIsveren { get; set; }
        public string KullaniciAdSoyad { get; set; } = "";
        public decimal Bakiye { get; set; }
        public decimal ToplamGiris { get; set; }
        public decimal ToplamCikis { get; set; }
        public decimal BekleyenCekim { get; set; }

        public List<CuzdanIslemi> Islemler { get; set; } = new();
        public List<Teklif> OdemeBekleyenIsler { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email)) return RedirectToPage("/Index");

            if (User.IsInRole("Isveren"))
            {
                IsIsveren = true;
                var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == email);
                if (isveren == null) return RedirectToPage("/Index");

                KullaniciAdSoyad = $"{isveren.Ad} {isveren.Soyad}".Trim();
                Bakiye = isveren.Bakiye;

                Islemler = await _context.CuzdanIslemleri
                    .Where(x => x.KullaniciRol == "Isveren" && x.KullaniciId == isveren.Id)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                ToplamGiris = Islemler.Where(x => x.IslemTuru == "Yukleme").Sum(x => x.Tutar);
                ToplamCikis = Islemler.Where(x => x.IslemTuru == "Odeme").Sum(x => x.Tutar);

                OdemeBekleyenIsler = await _context.Teklifler
                    .Include(t => t.Ilan)
                    .Include(t => t.Freelancer)
                    .Where(t => t.Ilan != null &&
                                t.Ilan.IsverenId == isveren.Id &&
                                t.Durum == "Tamamlandı" &&
                                !t.OdemeYapildi)
                    .OrderByDescending(t => t.Id)
                    .ToListAsync();
            }
            else
            {
                IsIsveren = false;
                var freelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == email);
                if (freelancer == null) return RedirectToPage("/Index");

                KullaniciAdSoyad = $"{freelancer.Ad} {freelancer.Soyad}".Trim();
                Bakiye = freelancer.Bakiye;

                Islemler = await _context.CuzdanIslemleri
                    .Where(x => x.KullaniciRol == "Freelancer" && x.KullaniciId == freelancer.Id)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                ToplamGiris = Islemler.Where(x => x.IslemTuru == "Kazanc").Sum(x => x.Tutar);
                ToplamCikis = Islemler.Where(x => x.IslemTuru == "CekimTalebi" && x.Durum == "Tamamlandı").Sum(x => x.Tutar);
                BekleyenCekim = Islemler.Where(x => x.IslemTuru == "CekimTalebi" && x.Durum == "Bekliyor").Sum(x => x.Tutar);
            }

            return Page();
        }

        // SADECE İŞVEREN: Bakiye Yükleme
        public async Task<IActionResult> OnPostYukleAsync(decimal tutar)
        {
            if (!User.IsInRole("Isveren")) return Forbid();

            var email = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == email);
            if (isveren == null) return RedirectToPage("/Index");

            if (tutar <= 0)
            {
                TempData["HataMesaji"] = "Lütfen 0'dan büyük geçerli bir yükleme tutarı girin.";
                return RedirectToPage();
            }

            tutar = Math.Round(tutar, 2);
            isveren.Bakiye += tutar;

            _context.CuzdanIslemleri.Add(new CuzdanIslemi
            {
                KullaniciRol = "Isveren",
                KullaniciId = isveren.Id,
                IslemTuru = "Yukleme",
                Tutar = tutar,
                Aciklama = "Cüzdana bakiye yükleme",
                Durum = "Tamamlandı",
                Tarih = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["DurumMesaji"] = $"{tutar.ToString("N2", TrCulture)} ₺ cüzdanınıza başarıyla yüklendi.";
            return RedirectToPage();
        }

        // SADECE İŞVEREN: Tamamlanan İşin Ödemesini Freelancer Cüzdanına Aktar
        public async Task<IActionResult> OnPostOdemeYapAsync(int teklifId)
        {
            if (!User.IsInRole("Isveren")) return Forbid();

            var email = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == email);
            if (isveren == null) return RedirectToPage("/Index");

            var teklif = await _context.Teklifler
                .Include(t => t.Ilan)
                .Include(t => t.Freelancer)
                .FirstOrDefaultAsync(t => t.Id == teklifId && t.Ilan != null && t.Ilan.IsverenId == isveren.Id);

            if (teklif == null || teklif.Durum != "Tamamlandı")
            {
                TempData["HataMesaji"] = "Ödeme yalnızca tamamlanmış işler için yapılabilir.";
                return RedirectToPage();
            }

            if (teklif.OdemeYapildi)
            {
                TempData["HataMesaji"] = "Bu işin ödemesi zaten yapılmış.";
                return RedirectToPage();
            }

            if (teklif.Freelancer == null)
            {
                TempData["HataMesaji"] = "Freelancer bilgisi bulunamadı.";
                return RedirectToPage();
            }

            var tutar = ParseFiyat(teklif.Fiyat);
            if (tutar <= 0)
            {
                TempData["HataMesaji"] = "Geçerli bir iş tutarı okunamadı.";
                return RedirectToPage();
            }

            if (isveren.Bakiye < tutar)
            {
                TempData["HataMesaji"] = $"Yetersiz bakiye! Gerekli tutar: {tutar.ToString("N2", TrCulture)} ₺, mevcut bakiyeniz: {isveren.Bakiye.ToString("N2", TrCulture)} ₺. Lütfen önce bakiye yükleyin.";
                return RedirectToPage();
            }

            isveren.Bakiye -= tutar;
            teklif.Freelancer.Bakiye += tutar;
            teklif.OdemeYapildi = true;
            teklif.OdemeTarihi = DateTime.Now;

            var ilanBaslik = teklif.Ilan?.Baslik ?? $"Teklif #{teklif.Id}";

            _context.CuzdanIslemleri.Add(new CuzdanIslemi
            {
                KullaniciRol = "Isveren",
                KullaniciId = isveren.Id,
                IslemTuru = "Odeme",
                Tutar = tutar,
                Aciklama = $"{ilanBaslik} — {teklif.Freelancer.Ad} {teklif.Freelancer.Soyad} ödemesi",
                Durum = "Tamamlandı",
                TeklifId = teklif.Id,
                Tarih = DateTime.Now
            });

            _context.CuzdanIslemleri.Add(new CuzdanIslemi
            {
                KullaniciRol = "Freelancer",
                KullaniciId = teklif.Freelancer.Id,
                IslemTuru = "Kazanc",
                Tutar = tutar,
                Aciklama = $"{ilanBaslik} — İş ödemesi alındı",
                Durum = "Tamamlandı",
                TeklifId = teklif.Id,
                Tarih = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["DurumMesaji"] = $"{tutar.ToString("N2", TrCulture)} ₺ ödeme tamamlandı ve {teklif.Freelancer.Ad} {teklif.Freelancer.Soyad} adlı freelancerın cüzdanına aktarıldı.";
            return RedirectToPage();
        }

        // SADECE FREELANCER: Çekim Talebi Oluşturma
      // SADECE FREELANCER: Çekim Talebi Oluşturma (Sıkı TR IBAN Kontrollü)
        public async Task<IActionResult> OnPostCekimTalebiAsync(decimal tutar, string iban)
        {
            if (!User.IsInRole("Freelancer")) return Forbid();

            var email = User.Identity?.Name;
            var freelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == email);
            if (freelancer == null) return RedirectToPage("/Index");

            if (tutar <= 0)
            {
                TempData["HataMesaji"] = "Lütfen 0'dan büyük geçerli bir çekim tutarı girin.";
                return RedirectToPage();
            }

            if (string.IsNullOrWhiteSpace(iban))
            {
                TempData["HataMesaji"] = "Lütfen geçerli bir IBAN numarası girin.";
                return RedirectToPage();
            }

            // Boşlukları temizle, büyük harfe çevir; formdan sadece 24 rakam geldiyse başına TR ekle
            var temizIban = Regex.Replace(iban, @"\s+", "").ToUpperInvariant();
            if (Regex.IsMatch(temizIban, @"^[0-9]{24}$"))
            {
                temizIban = "TR" + temizIban;
            }

            // TR sonrasında yalnızca 24 adet ASCII rakam (0-9) kabul edilir; harf veya sembol kabul edilmez
            if (!Regex.IsMatch(temizIban, @"^TR[0-9]{24}$"))
            {
                TempData["HataMesaji"] = "Geçersiz IBAN formatı! TR sonrasında harf veya özel karakter olmadan tam 24 rakam girmelisiniz.";
                return RedirectToPage();
            }

            tutar = Math.Round(tutar, 2);
            if (freelancer.Bakiye < tutar)
            {
                TempData["HataMesaji"] = $"Yetersiz bakiye! Çekilebilir bakiyeniz: {freelancer.Bakiye.ToString("N2", TrCulture)} ₺";
                return RedirectToPage();
            }

            // Okunaklı görünüm: TR00 0000 0000 0000 0000 0000 00
            var formatliIban = Regex.Replace(temizIban, @"(.{4})(?=.)", "$1 ");

            freelancer.Bakiye -= tutar;

            _context.CuzdanIslemleri.Add(new CuzdanIslemi
            {
                KullaniciRol = "Freelancer",
                KullaniciId = freelancer.Id,
                IslemTuru = "CekimTalebi",
                Tutar = tutar,
                Iban = temizIban,
                Aciklama = $"Banka hesabına çekim talebi ({formatliIban})",
                Durum = "Bekliyor", // Demo için anında tamamlamak istersen "Tamamlandı" yazabilirsin
                Tarih = DateTime.Now
            });

            await _context.SaveChangesAsync();
            TempData["DurumMesaji"] = $"{tutar.ToString("N2", TrCulture)} ₺ tutarındaki çekim talebiniz alındı.";
            return RedirectToPage();
        }

        public static decimal ParseFiyat(object? raw)
        {
            if (raw == null) return 0m;
            if (raw is decimal d) return Math.Round(d, 2);

            var str = Convert.ToString(raw, CultureInfo.InvariantCulture)?.Trim();
            if (string.IsNullOrEmpty(str)) return 0m;

            if (decimal.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out var invVal))
                return Math.Round(invVal, 2);

            if (decimal.TryParse(str, NumberStyles.Any, TrCulture, out var trVal))
                return Math.Round(trVal, 2);

            return 0m;
        }
    }
}