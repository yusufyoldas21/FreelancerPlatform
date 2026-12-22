using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IsPlatformu.Models
{
    public class Degerlendirme
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        public int Puan { get; set; }
        
        public string? Yorum { get; set; }
        
        public DateTime Tarih { get; set; } = DateTime.Now;

        // Değerlendirmeyi kimin yazdığı ("Isveren" veya "Freelancer")
        [Required]
        public string YazanRol { get; set; } 

        // Hangi iş için yapıldı (1:N ilişkisi)
        public int IsId { get; set; }
        [ForeignKey("IsId")]
        public Is? Is { get; set; }
    }
}