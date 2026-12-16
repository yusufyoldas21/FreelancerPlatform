using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Isverenler
{
    [Authorize(Roles = "Isveren")] // Sadece İşverenler erişebilir
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Isveren Isveren { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            // URL'den ID beklemek yerine, doğrudan giriş yapan kişinin e-postasından profilini buluyoruz
            var currentUserEmail = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == currentUserEmail);

            if (isveren == null)
            {
                return RedirectToPage("./Create"); // Profili yoksa oluşturmaya gönder
            }

            Isveren = isveren;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Giriş yapan asıl işvereni bul
            var currentUserEmail = User.Identity?.Name;
            var asilIsveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == currentUserEmail);

            if (asilIsveren == null) return NotFound();

            // E-posta'nın HTML üzerinden hacklenerek (değiştirilerek) gönderilmesini engelliyoruz
            ModelState.Remove("Isveren.Eposta");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Sadece Ad ve Soyad bilgilerinin güncellenmesine izin ver
            asilIsveren.Ad = Isveren.Ad;
            asilIsveren.Soyad = Isveren.Soyad;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IsverenExists(asilIsveren.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            // Güncelleme bitince tekrar İlanlarım paneline dön
            return RedirectToPage("/Ilanlar/Ilanlarim");
        }

        private bool IsverenExists(int id)
        {
            return _context.Isverenler.Any(e => e.Id == id);
        }
    }
}