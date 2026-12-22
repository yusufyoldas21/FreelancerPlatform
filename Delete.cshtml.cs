using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Ilanlar
{
    [Authorize(Roles = "Isveren")] // Sadece İşverenler erişebilir
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Ilan Ilan { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            var currentUserEmail = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == currentUserEmail);

            var ilan = await _context.Ilanlar.FirstOrDefaultAsync(m => m.Id == id);

            if (ilan == null) return NotFound();

            // GÜVENLİK KONTROLÜ
            if (isveren == null || ilan.IsverenId != isveren.Id)
            {
                return Forbid();
            }

            Ilan = ilan;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null) return NotFound();

            var currentUserEmail = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == currentUserEmail);

            var ilan = await _context.Ilanlar.FindAsync(id);

            if (ilan != null)
            {
                // GÜVENLİK KONTROLÜ
                if (isveren == null || ilan.IsverenId != isveren.Id)
                {
                    return Forbid(); 
                }

                _context.Ilanlar.Remove(ilan);
                await _context.SaveChangesAsync();
            }

            // GÜNCELLEME: Silme bitince kendi ilanlarım sayfasına dön
            return RedirectToPage("/Ilanlar/Ilanlarim");
        }
    }
}