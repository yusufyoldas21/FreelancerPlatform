using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Isverenler
{
    public class DetailsModel : PageModel
    {
        private readonly IsPlatformu.Data.ApplicationDbContext _context;

        public DetailsModel(IsPlatformu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Isveren Isveren { get; set; } = default!;
        
        // YENİ EKLENEN: Yorumları ve Puanları tutacak değişkenler
        public IList<Teklif> VerilenIsler { get; set; } = default!;
        public double OrtalamaPuan { get; set; } = 0;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isveren = await _context.Isverenler.FirstOrDefaultAsync(m => m.Id == id);

            if (isveren == null)
            {
                return NotFound();
            }

            Isveren = isveren;

            // İşverenin ilanlarına yapılmış, tamamlanmış ve freelancer tarafından puanlanmış teklifleri çekiyoruz
            VerilenIsler = await _context.Teklifler
                .Include(t => t.Ilan)
                .Include(t => t.Freelancer)
                .Where(t => t.Ilan != null && t.Ilan.IsverenId == id && t.Durum == "Tamamlandı" && t.IsverenIcinPuan.HasValue)
                .OrderByDescending(t => t.Id)
                .ToListAsync();

            if (VerilenIsler.Any())
            {
                OrtalamaPuan = VerilenIsler.Average(t => t.IsverenIcinPuan.Value);
            }

            return Page();
        }
    }
}