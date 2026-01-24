using System.ComponentModel.DataAnnotations;

namespace GalGabrielStefanProiect.Models
{
    public class Studio
    {
        public int ID { get; set; }

        [Display(Name = "Game Studio/Dev")]
        public string StudioName { get; set; }

        public string? Description { get; set; }

        public ICollection<Game>? Games { get; set; }
    }
}
