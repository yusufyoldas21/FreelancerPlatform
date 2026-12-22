using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsPlatformu.Models
{
    public class Is
    {
        [Key]
        public int Id { get; set; }
        
        public string Durum { get; set; } = "Aktif"; 
        
        public DateTime BaslangicTarihi { get; set; } = DateTime.Now;
        
        public DateTime? BitisTarihi { get; set; }

        // Hangi tekliften dönüştü (1:1 ilişkisi)
        public int TeklifId { get; set; }
        [ForeignKey("TeklifId")]
        public Teklif? Teklif { get; set; }

        // İş tamamlandığında yapılacak değerlendirmeler (1:N ilişkisi)
        public ICollection<Degerlendirme>? Degerlendirmeler { get; set; }
    }
}