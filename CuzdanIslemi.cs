using System;

namespace IsPlatformu.Models
{
    public class CuzdanIslemi
    {
        public int Id { get; set; }

        // "Isveren" veya "Freelancer"
        public string KullaniciRol { get; set; } = "";
        public int KullaniciId { get; set; }

        // "Yukleme" | "Odeme" | "Kazanc" | "CekimTalebi"
        public string IslemTuru { get; set; } = "";

        public decimal Tutar { get; set; }
        public string Aciklama { get; set; } = "";

        // "Tamamlandı" | "Bekliyor"
        public string Durum { get; set; } = "Tamamlandı";

        public string? Iban { get; set; }
        public int? TeklifId { get; set; }
        public DateTime Tarih { get; set; } = DateTime.Now;
    }
}