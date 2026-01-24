using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GalGabrielStefanProiect.Models
{
    public class Game
    {
           public int ID { get; set; }

            [Display(Name = "Game Name")]
            public string Name { get; set; }
            

            [Column(TypeName = "decimal(6, 2)")]
            public decimal Price { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "Release Date")]
            public DateTime ReleaseDate { get; set; }

            public int? CategoryID { get; set; } 
            public Category? Category { get; set; }

            public int? StudioID { get; set; }
            public Studio? Studio { get; set; }
    }
}
