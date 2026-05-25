using Booking.Models;

namespace Booking.ViewModels
{
    public class HomeVM
    {
        public List<City> Cities { get; set; }
        public List<Coupon> Coupons { get; set; }
        public List<Reservation> Reservations { get; set; }
    }
}
