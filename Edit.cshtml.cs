using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Freelancerlar
{
    [Authorize(Roles = "Freelancer")]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Freelancer Freelancer { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            // Akıllı arama: ID yerine giriş yapanın e-postasıyla profilini bul
            var currentUserEmail = User.Identity?.Name;
            var freelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == currentUserEmail);

            if (freelancer == null)
            {
                return RedirectToPage("./Create"); // Profili yoksa oluşturmaya at
            }

            Freelancer = freelancer;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var currentUserEmail = User.Identity?.Name;
            var asilFreelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == currentUserEmail);

            if (asilFreelancer == null) return NotFound();

            ModelState.Remove("Freelancer.Eposta");

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Sadece izin verilen alanları güncelle
            asilFreelancer.Ad = Freelancer.Ad;
            asilFreelancer.Soyad = Freelancer.Soyad;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FreelancerExists(asilFreelancer.Id)) return NotFound();
                else throw;
            }

            return RedirectToPage("/IsPanosu");
        }

        private bool FreelancerExists(int id)
        {
            return _context.Freelancerlar.Any(e => e.Id == id);
        }
    }
}