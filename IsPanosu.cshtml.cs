using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace IsPlatformu.Pages
{
    public class IsPanosuModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IsPanosuModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Ilan> Ilanlar { get;set; } = default!;
        
        // YENİ: İşveren puanlarını tutacak sözlük
        public Dictionary<int, double> IsverenPuanlari { get; set; } = new Dictionary<int, double>();

        public async Task OnGetAsync()
        {
            // 1. FİLTRE: "Kabul Edildi" veya "Tamamlandı" olanları vitrinden gizle
            Ilanlar = await _context.Ilanlar
                .Include(i => i.Isveren)
                .Include(i => i.Teklifler) 
                .Where(i => !i.Teklifler.Any(t => t.Durum == "Kabul Edildi" || t.Durum == "Tamamlandı"))
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            // 2. PUANLAMA: İşveren puanlarını hesapla
            var tumTamamlananTeklifler = await _context.Teklifler
                .Include(t => t.Ilan)
                .Where(t => t.Durum == "Tamamlandı" && t.IsverenIcinPuan.HasValue)
                .ToListAsync();

            foreach (var ilan in Ilanlar)
            {
                if (ilan.IsverenId > 0 && !IsverenPuanlari.ContainsKey(ilan.IsverenId))
                {
                    var isvereninTeklifleri = tumTamamlananTeklifler
                        .Where(t => t.Ilan != null && t.Ilan.IsverenId == ilan.IsverenId)
                        .ToList();
                        
                    if (isvereninTeklifleri.Any())
                    {
                        IsverenPuanlari[ilan.IsverenId] = isvereninTeklifleri.Average(t => t.IsverenIcinPuan.Value);
                    }
                }
            }
        }
    }
}