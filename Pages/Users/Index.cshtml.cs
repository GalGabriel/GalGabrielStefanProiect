using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GalGabrielStefanProiect.Data;
using GalGabrielStefanProiect.Models;

namespace GalGabrielStefanProiect.Pages.Users
{
    public class IndexModel : PageModel
    {
        private readonly GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext _context;

        public IndexModel(GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext context)
        {
            _context = context;
        }

        public IList<User> User { get;set; } = default!;

        public async Task OnGetAsync()
        {
            User = await _context.User.ToListAsync();
        }
    }
}
