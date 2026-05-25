using System.ComponentModel.DataAnnotations;

namespace Booking.Models
{
    public class City:BaseEntity
    {
        [Required]
        public string Name { get; set; }
        public List<Reservation> Reservations { get; set; }
    }
}
