
using Microsoft.EntityFrameworkCore;

namespace HotelGrandioso;

public class HotelRepository
{
    private readonly HotelDbContext _db = new HotelDbContext();

    public void AddHotelRooms()
    {
        // Vi kontrollerar först så att samma hotellrum inte läggs in flera gånger
        if (_db.Rooms.Any())
        {
            return;
        }

        var standard = new RoomType
        {
            Name = "Standard",
            Description = "Standardrum"
        };

        var luxury = new RoomType
        {
            Name = "Luxury",
            Description = "Lyxsvit"
        };

        var bridal = new RoomType
        {
            Name = "Bridal",
            Description = "Bröllopssvit"
        };

        _db.RoomTypes.AddRange(standard, luxury, bridal);

        for (int number = 101; number <= 105; number++)
        {
            _db.Rooms.Add(new Room
            {
                RoomNumber = number,
                Floor = 1,
                SizeM2 = 80,
                PricePerNight = 800,
                RoomType = standard
            });
        }

        for (int number = 201; number <= 205; number++)
        {
            _db.Rooms.Add(new Room
            {
                RoomNumber = number,
                Floor = 2,
                SizeM2 = 100,
                PricePerNight = 1000,
                RoomType = standard
            });
        }

        for (int number = 301; number <= 303; number++)
        {
            _db.Rooms.Add(new Room
            {
                RoomNumber = number,
                Floor = 3,
                SizeM2 = 120,
                PricePerNight = 1200,
                RoomType = standard
            });
        }

        _db.Rooms.Add(new Room
        {
            RoomNumber = 304,
            Floor = 3,
            SizeM2 = 180,
            PricePerNight = 2800,
            RoomType = luxury
        });

        _db.Rooms.Add(new Room
        {
            RoomNumber = 305,
            Floor = 3,
            SizeM2 = 220,
            PricePerNight = 3500,
            RoomType = bridal
        });

        _db.SaveChanges();
    }
    public List<Room> GetAllRooms()
    {
        // Vi hämtar även rumstypen så att den kan visas tillsammans med priset.
        return _db.Rooms
            .Include(r => r.RoomType)
            .OrderBy(r => r.RoomNumber)
            .ToList();
    }
    public bool BookRoom(string guestName, int roomNumber, DateTime checkIn, DateTime checkOut)
    {
        if (string.IsNullOrWhiteSpace(guestName) || checkOut <= checkIn)
        {
            return false;
        }

        var room = _db.Rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

        if (room == null)
        {
            return false;
        }

        // Vi kontrollerar datumen för att undvika dubbelbokningar.
        bool isBooked = _db.Bookings.Any(b =>
            b.RoomId == room.Id &&
            b.CheckIn < checkOut &&
            b.CheckOut > checkIn);

        if (isBooked)
        {
            return false;
        }

        var guest = new Guest
        {
            Name = guestName
        };

        var booking = new Booking
        {
            Guest = guest,
            Room = room,
            CheckIn = checkIn,
            CheckOut = checkOut
        };

        _db.Bookings.Add(booking);
        _db.SaveChanges();

        return true;
    }
    public List<Booking> GetAllBookings()
    {
        // Vi hämtar gäster och rum samtidigt så att bokningarna kan visas tydligt.
        return _db.Bookings
            .Include(b => b.Guest)
            .Include(b => b.Room)
            .ThenInclude(r => r.RoomType)
            .OrderBy(b => b.CheckIn)
            .ToList();
    }
    public bool CancelBooking(int bookingId)
    {
        var booking = _db.Bookings
            .FirstOrDefault(b => b.Id == bookingId);

        if (booking == null)
        {
            return false;
        }

        // Bokningen tas bort från databasen så att rummet kan bokas igen.
        _db.Bookings.Remove(booking);
        _db.SaveChanges();

        return true;
    }
}
