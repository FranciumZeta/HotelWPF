using System;
using System.Collections.Generic;
using System.Text;

namespace HotelWPF.Models
{
    public class BookingDto
    {
        public int Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int RoomCapacity { get; set; }
        public int GuestsCount { get; set; }
        public string GuestsCountText => $"{GuestsCount} / {RoomCapacity}";
        public string GuestsSummary { get; set; } = string.Empty;
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
