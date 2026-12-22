using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IsPlatformu.Models
{
    public class Freelancer
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [Display(Name = "Ad")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [Display(Name = "Soyad")]
        public string Soyad { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [EmailAddress]
        [Display(Name = "E-posta")]
        public string Eposta { get; set; } = string.Empty;

        [Display(Name = "Beceriler")]
        public string? Beceriler { get; set; }
        public decimal Bakiye { get; set; } = 0m;

        // Proje kurallarındaki Freelancer 1:N Teklif ilişkisi
        public ICollection<Teklif>? Teklifler { get; set; }

        // YENİ EKLENEN N:N İlişkisi
        public ICollection<FreelancerBeceri>? FreelancerBecerileri { get; set; }
    }

    // SİSTEMİN BULAMADIĞI SINIFI GARANTİ OLMASI İÇİN BURAYA EKLİYORUZ
    public class FreelancerBeceri
    {
        public int FreelancerId { get; set; }
        public Freelancer Freelancer { get; set; } = default!;

        public int BeceriId { get; set; }
        public Beceri Beceri { get; set; } = default!;
    }

  
}