using HotelWPF.Data;
using HotelWPF.Models;


using Microsoft.EntityFrameworkCore;
using System.Data;

namespace HotelWPF.Services;

public class OperationResult
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    public static OperationResult Ok(string msg = "") => new() { Success = true, Message = msg };
    public static OperationResult Fail(string msg) => new() { Success = false, Message = msg };
}

public class HotelService
{
    private static DateTime NormalizeCheckIn(DateTime date) => date.Date.AddHours(14);
    private static DateTime NormalizeCheckOut(DateTime date) => date.Date.AddHours(12);

    public async Task<OperationResult> AddRoomAsync(string roomNumber, int capacity, decimal pricePerNight)
    {
        roomNumber = roomNumber.Trim();
        if (string.IsNullOrWhiteSpace(roomNumber))
            return OperationResult.Fail("Введите номер комнаты.");
        if (capacity <= 0)
            return OperationResult.Fail("Вместимость должна быть больше 0.");
        if (pricePerNight <= 0)
            return OperationResult.Fail("Цена должна быть больше 0.");

        using var db = new HotelDbContext();

        if (await db.Rooms.AnyAsync(r => r.RoomNumber == roomNumber))
            return OperationResult.Fail($"Номер «{roomNumber}» уже существует.");

        db.Rooms.Add(new Room
        {
            RoomNumber = roomNumber,
            Capacity = capacity,
            PricePerNight = pricePerNight
        });

        await db.SaveChangesAsync();
        return OperationResult.Ok($"Номер «{roomNumber}» успешно добавлен.");
    }

    public async Task<OperationResult> DeleteRoomAsync(int roomId)
    {
        using var db = new HotelDbContext();

        if (await db.Bookings.AnyAsync(b => b.RoomId == roomId))
            return OperationResult.Fail("Нельзя удалить номер, по которому есть бронирования.");

        var room = await db.Rooms.FindAsync(roomId);
        if (room == null)
            return OperationResult.Fail("Номер не найден.");

        db.Rooms.Remove(room);
        await db.SaveChangesAsync();
        return OperationResult.Ok("Номер удален.");
    }

    public async Task<List<RoomStatusDto>> GetRoomsStatusForDateAsync(DateTime date)
    {
        return await GetRoomsStatusForPeriodInternalAsync(
            NormalizeCheckIn(date),
            NormalizeCheckOut(date.AddDays(1)));
    }

    public async Task<List<RoomStatusDto>> GetRoomsAvailabilityAsync(DateTime checkInDate, DateTime checkOutDate)
    {
        return await GetRoomsStatusForPeriodInternalAsync(
            NormalizeCheckIn(checkInDate),
            NormalizeCheckOut(checkOutDate));
    }

    private async Task<List<RoomStatusDto>> GetRoomsStatusForPeriodInternalAsync(DateTime start, DateTime end)
    {
        using var db = new HotelDbContext();

        var rooms = await db.Rooms
            .Include(r => r.Bookings)
                .ThenInclude(b => b.Guests)
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();

        var result = new List<RoomStatusDto>();

        foreach (var room in rooms)
        {
            var overlapping = room.Bookings
                .FirstOrDefault(b => start < b.CheckOut && b.CheckIn < end);

            result.Add(new RoomStatusDto
            {
                RoomId = room.Id,
                RoomNumber = room.RoomNumber,
                Capacity = room.Capacity,
                PricePerNight = room.PricePerNight,
                IsBooked = overlapping != null,
                GuestsSummary = overlapping != null
                    ? string.Join(", ", overlapping.Guests.Select(g => g.FullName))
                    : "-",
                GuestsCountText = overlapping != null
                    ? $"{overlapping.Guests.Count} / {room.Capacity}"
                    : "-",
                BookingPeriod = overlapping != null
                    ? $"{overlapping.CheckIn:dd.MM.yyyy HH:mm} — {overlapping.CheckOut:dd.MM.yyyy HH:mm}"
                    : "-"
            });
        }

        return result;
    }

  
    public async Task<OperationResult> CreateBookingAsync(
        int roomId,
        IEnumerable<string> guestNames,
        DateTime checkInDate,
        DateTime checkOutDate)
    {
        var guests = guestNames
            .Select(g => g.Trim())
            .Where(g => !string.IsNullOrWhiteSpace(g))
            .ToList();

        if (guests.Count == 0)
            return OperationResult.Fail("Добавьте хотя бы одного гостя.");

        if (checkOutDate.Date <= checkInDate.Date)
            return OperationResult.Fail("Дата выезда должна быть позже даты заезда (минимум 1 сутки).");

        DateTime start = NormalizeCheckIn(checkInDate);
        DateTime end = NormalizeCheckOut(checkOutDate);
        int nights = (checkOutDate.Date - checkInDate.Date).Days;

        using var db = new HotelDbContext();
        using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            var room = await db.Rooms.FindAsync(roomId);
            if (room == null)
                return OperationResult.Fail("Выбранный номер не найден.");

            if (guests.Count > room.Capacity)
            {
                await transaction.RollbackAsync();
                return OperationResult.Fail(
                    $"Превышена вместимость номера «{room.RoomNumber}»! Максимум мест: {room.Capacity}, указано гостей: {guests.Count}.");
            }

            bool isOccupied = await db.Bookings.AnyAsync(b =>
                b.RoomId == roomId &&
                start < b.CheckOut &&
                b.CheckIn < end);

            if (isOccupied)
            {
                await transaction.RollbackAsync();
                return OperationResult.Fail($"Номер «{room.RoomNumber}» уже забронирован на выбранные даты!");
            }

            var booking = new Booking
            {
                RoomId = roomId,
                CheckIn = start,
                CheckOut = end,
                TotalPrice = nights * room.PricePerNight,
                CreatedAt = DateTime.Now,
                Guests = guests.Select(name => new BookingGuest { FullName = name }).ToList()
            };

            db.Bookings.Add(booking);
            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return OperationResult.Ok(
                $"Бронь номера «{room.RoomNumber}» оформлена ({guests.Count} чел.: {string.Join(", ", guests)}).");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            return OperationResult.Fail($"Ошибка при сохранении: {ex.Message}");
        }
    }

    public async Task<List<BookingDto>> GetAllBookingsAsync()
    {
        using var db = new HotelDbContext();

        var bookings = await db.Bookings
            .Include(b => b.Room)
            .Include(b => b.Guests)
            .OrderByDescending(b => b.CheckIn)
            .ToListAsync();

        return bookings.Select(b => new BookingDto
        {
            Id = b.Id,
            RoomNumber = b.Room.RoomNumber,
            RoomCapacity = b.Room.Capacity,
            GuestsCount = b.Guests.Count,
            GuestsSummary = string.Join(", ", b.Guests.Select(g => g.FullName)),
            CheckIn = b.CheckIn,
            CheckOut = b.CheckOut,
            TotalPrice = b.TotalPrice
        }).ToList();
    }

    public async Task<OperationResult> CancelBookingAsync(int bookingId)
    {
        using var db = new HotelDbContext();
        var booking = await db.Bookings.FindAsync(bookingId);
        if (booking == null)
            return OperationResult.Fail("Бронирование не найдено.");

        db.Bookings.Remove(booking);
        await db.SaveChangesAsync();
        return OperationResult.Ok("Бронирование отменено.");
    }
}