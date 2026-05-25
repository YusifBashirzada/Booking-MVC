namespace Booking.Models
{
    public class Coupon:BaseEntity
    {
        public string CouponName { get; set; }
        public DateTime ExpireDate { get; set; }
        public List<Reservation> Reservations { get; set; } = new List<Reservation>();
    }
}
