using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Ilanlar
{
    [Authorize(Roles = "Isveren")] // Sadece İşverenler girebilir
    public class IlanlarimModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IlanlarimModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Ilan> Ilanlar { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var currentUserEmail = User.Identity?.Name;
            var isveren = await _context.Isverenler.FirstOrDefaultAsync(i => i.Eposta == currentUserEmail);

            if (isveren == null)
            {
                return RedirectToPage("/Isverenler/Create");
            }

            // Sadece bu işverene ait ilanları getir
            Ilanlar = await _context.Ilanlar
                .Where(i => i.IsverenId == isveren.Id)
                .OrderByDescending(i => i.Id)
                .ToListAsync();

            return Page();
        }
    }
}