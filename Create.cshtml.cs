using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Freelancerlar
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Freelancer Freelancer { get; set; } = default!;

        // Veritabanından gelen tüm becerileri ekranda göstermek için
        public IList<Beceri> TümBeceriler { get; set; } = default!;

        // Kullanıcının seçtiği checkbox'ların (becerilerin) ID'lerini tutacak dizi
        [BindProperty]
        public int[] SecilenBeceriler { get; set; } = new int[0];

        public async Task<IActionResult> OnGetAsync()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                var mevcutFreelancer = await _context.Freelancerlar.FirstOrDefaultAsync(f => f.Eposta == User.Identity.Name);
                if (mevcutFreelancer != null)
                {
                    return RedirectToPage("./Details", new { id = mevcutFreelancer.Id });
                }
            }

            // Sayfa yüklendiğinde veritabanındaki becerileri çekiyoruz
            TümBeceriler = await _context.Beceriler.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                Freelancer.Eposta = User.Identity.Name!;
            }

            // Önce Freelancer'ı ekliyoruz ki sistem ona bir Id (Kimlik No) atayabilsin
            _context.Freelancerlar.Add(Freelancer);
            await _context.SaveChangesAsync(); 

            // Eğer kullanıcı Checkbox'lardan beceri seçmişse, N:N Ara Tablosuna (FreelancerBeceri) kayıt atıyoruz
            if (SecilenBeceriler != null && SecilenBeceriler.Length > 0)
            {
                foreach (var beceriId in SecilenBeceriler)
                {
                    var freelancerBeceri = new FreelancerBeceri
                    {
                        FreelancerId = Freelancer.Id,
                        BeceriId = beceriId
                    };
                    _context.FreelancerBecerileri.Add(freelancerBeceri);
                }
                
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}