using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GalGabrielStefanProiect.Models;

namespace GalGabrielStefanProiect.Data
{
    public class GalGabrielStefanProiectContext : DbContext
    {
        public GalGabrielStefanProiectContext (DbContextOptions<GalGabrielStefanProiectContext> options)
            : base(options)
        {
        }

        public DbSet<GalGabrielStefanProiect.Models.Game> Game { get; set; } = default!;
        public DbSet<GalGabrielStefanProiect.Models.Category> Category { get; set; }
        public DbSet<GalGabrielStefanProiect.Models.Studio> Studio { get; set; } = default!;
        public DbSet<GalGabrielStefanProiect.Models.User> User { get; set; } = default!;
        public DbSet<GalGabrielStefanProiect.Models.Order> Order { get; set; } = default!;
    }
}