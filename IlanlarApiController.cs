using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IsPlatformu.Data;
using System.Linq;
using System.Threading.Tasks;

namespace IsPlatformu.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IlanlarApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public IlanlarApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/IlanlarApi
        // Tüm ilanları listeleyen uç nokta (Endpoint)
        [HttpGet]
        public async Task<IActionResult> GetIlanlar()
        {
            var ilanlar = await _context.Ilanlar
                .Include(i => i.Isveren)
                .Select(i => new {
                    i.Id,
                    i.Baslik,
                    i.Aciklama,
                    i.Butce,
                    Isveren = i.Isveren != null ? i.Isveren.Ad + " " + i.Isveren.Soyad : "Bilinmiyor"
                })
                .ToListAsync();

            return Ok(ilanlar);
        }

        // GET: api/IlanlarApi/5
        // Sadece ID'si verilen spesifik bir ilanı getiren uç nokta
        [HttpGet("{id}")]
        public async Task<IActionResult> GetIlan(int id)
        {
            var ilan = await _context.Ilanlar
                .Include(i => i.Isveren)
                .Select(i => new {
                    i.Id,
                    i.Baslik,
                    i.Aciklama,
                    i.Butce,
                    i.Sure,
                    Isveren = i.Isveren != null ? i.Isveren.Ad + " " + i.Isveren.Soyad : "Bilinmiyor"
                })
                .FirstOrDefaultAsync(i => i.Id == id);

            if (ilan == null)
            {
                return NotFound(new { mesaj = "İlan bulunamadı." });
            }

            return Ok(ilan);
        }
    }
}