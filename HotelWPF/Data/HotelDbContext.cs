using HotelWPF.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace HotelWPF.Data;

public class HotelDbContext : DbContext
{
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingGuest> BookingGuests => Set<BookingGuest>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=hotel.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>(entity =>
        {
            entity.HasIndex(r => r.RoomNumber).IsUnique();
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasOne(b => b.Room)
                  .WithMany(r => r.Bookings)
                  .HasForeignKey(b => b.RoomId)
                  .OnDelete(DeleteBehavior.Restrict);
            // Связь одна бронь-много гостей
            entity.HasMany(b => b.Guests)
                  .WithOne(g => g.Booking)
                  .HasForeignKey(g => g.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}   