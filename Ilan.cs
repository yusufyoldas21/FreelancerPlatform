using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsPlatformu.Models
{
    public class Ilan
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "İlan başlığı alanı zorunludur.")]
        [Display(Name = "İlan Başlığı")]
        public string Baslik { get; set; }
        
        [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Aciklama { get; set; }

        [Display(Name = "Bütçe (TL)")]
        public decimal Butce { get; set; }
        
        [Display(Name = "Süre")]
        public string? Sure { get; set; }
        
        [Display(Name = "Gerekli Beceriler")]
        public string? GerekliBeceriler { get; set; } // Hata buradaydı, bu özellik silinmişti

        // Hangi işverene ait olduğunu tutan ilişki (1:N)
        [Display(Name = "İşveren")]
        public int IsverenId { get; set; }

        [ForeignKey("IsverenId")]
        [Display(Name = "İşveren")]
        public Isveren? Isveren { get; set; }

        // Bu ilana gelen teklifler (1:N)
        public ICollection<Teklif>? Teklifler { get; set; }

        // YENİ EKLENEN N:N İlişkisi
        public ICollection<IlanBeceri>? IlanBecerileri { get; set; }
    }

   
}