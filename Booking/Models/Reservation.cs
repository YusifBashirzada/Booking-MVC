namespace Booking.Models
{
    public class Reservation:BaseEntity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public int CityId { get; set; }
        public bool isBoarding { get; set; }
        public bool isFooding { get; set; }
        public bool isSightseeing { get; set; }
        public int CouponId { get; set; }
    }
}
