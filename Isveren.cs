using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace IsPlatformu.Models
{
    public class Isveren
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ad alanı zorunludur.")]
        [RegularExpression(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$", ErrorMessage = "Ad sadece harflerden oluşabilir. Sayı veya özel karakter kullanılamaz.")]
        public string Ad { get; set; }

        [Required(ErrorMessage = "Soyad alanı zorunludur.")]
        [RegularExpression(@"^[a-zA-ZğüşıöçĞÜŞİÖÇ\s]+$", ErrorMessage = "Soyad sadece harflerden oluşabilir. Sayı veya özel karakter kullanılamaz.")]
        public string Soyad { get; set; }

        [Required(ErrorMessage = "E-posta alanı zorunludur.")]
        [RegularExpression(@"^[a-zA-Z0-9_.+-]+@gmail\.com$", ErrorMessage = "Lütfen sadece @gmail.com uzantılı geçerli bir e-posta adresi giriniz.")]
        public string Eposta { get; set; }

        // Bir işverenin birden fazla ilanı olabilir ilişkisi
        public ICollection<Ilan>? Ilanlar { get; set; }
        public decimal Bakiye { get; set; } = 0m;
    }
}