
using Microsoft.EntityFrameworkCore;

namespace HotelGrandioso;

public class HotelDbContext : DbContext
{
    public DbSet<Room> Rooms { get; set; }
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=hotelgrandioso.db");
    }
}
