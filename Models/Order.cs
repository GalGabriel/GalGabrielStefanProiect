using System.ComponentModel.DataAnnotations;

namespace GalGabrielStefanProiect.Models
{
    public class Order
    {
        public int ID { get; set; }

        [Display(Name = "User")]
        public int? UserID { get; set; }
        public User? User { get; set; }

        [Display(Name = "Game")]
        public int? GameID { get; set; }
        public Game? Game { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Order Placed:")]
        public DateTime OrderDate { get; set; }
    }
}
