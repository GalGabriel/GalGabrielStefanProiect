using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GalGabrielStefanProiect.Data;
using GalGabrielStefanProiect.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GalGabrielStefanProiect.Pages.Games
{
    public class IndexModel : PageModel
    {
        private readonly GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext _context;

        public IndexModel(GalGabrielStefanProiect.Data.GalGabrielStefanProiectContext context)
        {
            _context = context;
        }

        public IList<Game> Game { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedCategory { get; set; }

        public SelectList Categories { get; set; }

        public async Task OnGetAsync()
        {
            Categories = new SelectList(await _context.Category.ToListAsync(), "Name", "Name");

            var gamesQuery = _context.Game
                .Include(g => g.Category)
                .Include(g => g.Studio)
                .AsQueryable();

            if (!string.IsNullOrEmpty(SelectedCategory))
            {
                gamesQuery = gamesQuery.Where(x => x.Category.Name == SelectedCategory);
            }

            Game = await gamesQuery.ToListAsync();
        }
    }
}
