using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GalGabrielStefanProiect.Data;
using GalGabrielStefanProiect.Models;

namespace GalGabrielStefanProiect.Pages.Studios
{
    public class DetailsModel : PageModel
    {
        private readonly GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext _context;

        public DetailsModel(GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext context)
        {
            _context = context;
        }

        public Studio Studio { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var studio = await _context.Studio.FirstOrDefaultAsync(m => m.ID == id);
            if (studio == null)
            {
                return NotFound();
            }
            else
            {
                Studio = studio;
            }
            return Page();
        }
    }
}
