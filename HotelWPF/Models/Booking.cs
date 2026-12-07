using System;
using System.Collections.Generic;
using System.Text;

namespace HotelWPF.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public Room Room { get; set; } = null!;

        public ICollection<BookingGuest> Guests { get; set; } = new List<BookingGuest>();
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
