using System;
using System.Collections.Generic;
using System.Text;

namespace HotelWPF.Models
{
    public class BookingGuest
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = null!;

        public string FullName { get; set; } = string.Empty;
    }
}
