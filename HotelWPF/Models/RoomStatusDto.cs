using System;
using System.Collections.Generic;
using System.Text;

namespace HotelWPF.Models
{
    public class RoomStatusDto
    {
        public int RoomId { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public bool IsBooked { get; set; }
        public string StatusText => IsBooked ? "Забронирован" : "Свободен";
        public string GuestsSummary { get; set; } = "-";
        public string GuestsCountText { get; set; } = "-";
        public string BookingPeriod { get; set; } = "-";
    }
}
