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
    public class DeleteModel : PageModel
    {
        private readonly IsPlatformu.Data.ApplicationDbContext _context;

        public DeleteModel(IsPlatformu.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Isveren Isveren { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isveren = await _context.Isverenler.FirstOrDefaultAsync(m => m.Id == id);

            if (isveren is not null)
            {
                Isveren = isveren;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var isveren = await _context.Isverenler.FindAsync(id);
            if (isveren != null)
            {
                Isveren = isveren;
                _context.Isverenler.Remove(Isveren);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
