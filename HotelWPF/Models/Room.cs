using System;
using System.Collections.Generic;
using System.Text;

namespace HotelWPF.Models
{
    public class Room
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity {  get; set; }
        public decimal PricePerNight {  get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
