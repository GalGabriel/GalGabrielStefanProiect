using System.ComponentModel.DataAnnotations;

namespace GalGabrielStefanProiect.Models
{
    public class User
    {
        public int ID { get; set; }

        [Required, Display(Name = "Full Name")]
        public string FullName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Display(Name = "Phone Number")]
        [RegularExpression(@"^07[0-9]{8}$", ErrorMessage = "Invalid Format (ex: 0712345678)")]
        public string? Phone { get; set; }

        public ICollection<Order>? Orders { get; set; }
    }
}
