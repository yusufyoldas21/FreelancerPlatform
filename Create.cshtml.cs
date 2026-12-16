using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using IsPlatformu.Data;
using IsPlatformu.Models;

namespace IsPlatformu.Pages_Isverenler
{
    [Authorize(Roles = "Isveren")] // Sadece İşverenler profil oluşturabilir
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            // E-posta adresini giriş yapmış kullanıcıdan otomatik al ve forma gönder
            Isveren = new Isveren { Eposta = User.Identity?.Name };
            return Page();
        }

        [BindProperty]
        public Isveren Isveren { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            // Kullanıcının e-postasını güvenlik amacıyla arka planda zorunlu olarak tekrar atıyoruz
            // (Tarayıcıdan müdahale edilmesini engellemek için)
            Isveren.Eposta = User.Identity?.Name;
            ModelState.Remove("Isveren.Eposta"); 

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Isverenler.Add(Isveren);
            await _context.SaveChangesAsync();

            // Profil başarıyla oluşturulduktan sonra doğrudan İlan Verme sayfasına yönlendir
            return RedirectToPage("/Ilanlar/Create");
        }
    }
}