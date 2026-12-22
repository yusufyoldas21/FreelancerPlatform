using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsPlatformu.Models
{
    public class Teklif
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public decimal Fiyat { get; set; }

        // İşverenin freelancer'a verdiği değerlendirme
        public int? Puan { get; set; } // 1 ile 5 arası yıldız
        public string? Degerlendirme { get; set; } // İşverenin yorumu

        // Freelancer'ın işverene verdiği değerlendirme (mevcut alanlar korundu)
        public int? IsverenIcinPuan { get; set; }
        public string? IsverenIcinDegerlendirme { get; set; }

        public string? Mesaj { get; set; }

        // Teklifin durumu: "Bekliyor", "Kabul Edildi", "Teslim Edildi", "Tamamlandı", "Reddedildi"
        public string Durum { get; set; } = "Bekliyor";
        public DateTime? KabulTarihi { get; set; }

        // Teslimat bilgileri (Freelancer işi erken veya süresinde teslim ettiğinde doldurulur)
        public DateTime? TeslimTarihi { get; set; }
        public string? TeslimNotu { get; set; }

        // Hangi ilana yapıldı (1:N ilişkisi)
        public int IlanId { get; set; }
        [ForeignKey("IlanId")]
        public Ilan? Ilan { get; set; }

        // Hangi freelancer yaptı (1:N ilişkisi)
        public int FreelancerId { get; set; }
        [ForeignKey("FreelancerId")]
        public Freelancer? Freelancer { get; set; }

        // Teklif kabul edilirse 1:1 ilişkisiyle bir 'Is'e (İş) dönüşecek
        public Is? Is { get; set; }
        public bool OdemeYapildi { get; set; } = false;
public DateTime? OdemeTarihi { get; set; }
    }
}