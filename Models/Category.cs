using System.ComponentModel.DataAnnotations;

namespace GalGabrielStefanProiect.Models
{
    public class Category
    {
        public int ID { get; set; }

        [Display(Name = "Game Category")]
        public string Name { get; set; }
        public ICollection<Game>? Games { get; set; }
    }
}
