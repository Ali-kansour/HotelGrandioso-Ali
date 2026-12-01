using HotelGrandioso;
using Microsoft.EntityFrameworkCore;

using (var db = new HotelDbContext())
{
    db.Database.Migrate();
}

HotelRepository repository = new HotelRepository();
repository.AddHotelRooms();

Console.WriteLine("=== Hotel Grandioso ===");

Console.WriteLine("1. Boka rum");
Console.WriteLine("2. Avboka");
Console.WriteLine("3. Visa bokningar");
Console.WriteLine("4. Visa lediga rum");
Console.WriteLine("5. Avsluta");

Console.Write("Välj ett alternativ: ");

string? choice = Console.ReadLine();

if (choice == "1")
{
    Console.Write("Ange gästens namn: ");
    string guestName = Console.ReadLine() ?? "";

    Console.Write("Ange incheckningsdatum (ÅÅÅÅ-MM-DD): ");
    bool validCheckIn = DateTime.TryParse(Console.ReadLine(), out DateTime checkIn);

    Console.Write("Ange utcheckningsdatum (ÅÅÅÅ-MM-DD): ");
    bool validCheckOut = DateTime.TryParse(Console.ReadLine(), out DateTime checkOut);

    if (validCheckIn && validCheckOut && checkOut > checkIn)
    {
        Console.WriteLine("Välj rum:");

        var rooms = repository.GetAllRooms();

        foreach (var room in rooms)
        {
            Console.WriteLine(
                $"Rum {room.RoomNumber} - {room.RoomType.Name} - " +
                $"{room.SizeM2} m² - {room.PricePerNight} kr/natt");
        }

        Console.Write("Ange rumsnummer: ");
        bool validRoom = int.TryParse(Console.ReadLine(), out int roomNumber);

        if (validRoom)
        {
            bool success = repository.BookRoom(guestName, roomNumber, checkIn, checkOut);

            if (success)
            {
                var room = rooms.First(r => r.RoomNumber == roomNumber);

                int nights = (checkOut - checkIn).Days;
                decimal totalPrice = nights * room.PricePerNight;

                Console.WriteLine(
                    $"Bokning bekräftad! Totalt: {totalPrice} kr " +
                    $"({nights} nätter × {room.PricePerNight} kr)");
            }
            else
            {
                Console.WriteLine("Bokningen kunde inte genomföras. Kontrollera rum, namn och datum.");
            }
        }
        else
        {
            Console.WriteLine("Ogiltigt rumsnummer.");
        }
    }
    else
    {
        Console.WriteLine("Ogiltiga datum. Utcheckning måste vara efter incheckning.");
    }
}
else if (choice == "2")
{
    Console.Write("Ange boknings-ID som ska avbokas: ");
    string? input = Console.ReadLine();

    if (int.TryParse(input, out int bookingId))
    {
        bool cancelled = repository.CancelBooking(bookingId);

        if (cancelled)
        {
            Console.WriteLine("Bokningen har avbokats!");
        }
        else
        {
            Console.WriteLine("Ingen bokning hittades med det ID-numret.");
        }
    }
    else
    {
        Console.WriteLine("Du måste ange ett giltigt boknings-ID.");
    }
}
else if (choice == "3")
{
    var bookings = repository.GetAllBookings();

    if (bookings.Count == 0)
    {
        Console.WriteLine("Det finns inga bokningar.");
    }
    else
    {
        foreach (var booking in bookings)
        {
            int nights = (booking.CheckOut - booking.CheckIn).Days;
            decimal totalPrice = nights * booking.Room.PricePerNight;

            Console.WriteLine(
                $"Boknings-ID: {booking.Id} | " +
                $"Gäst: {booking.Guest.Name} | " +
                $"Rum: {booking.Room.RoomNumber} | " +
                $"Incheckning: {booking.CheckIn:yyyy-MM-dd} | " +
                $"Utcheckning: {booking.CheckOut:yyyy-MM-dd} | " +
                $"Totalpris: {totalPrice} kr");
        }
    }
}
else if (choice == "4")
{
    var rooms = repository.GetAllRooms();

    foreach (var room in rooms)
    {
        Console.WriteLine(
            $"Rum {room.RoomNumber} - {room.RoomType.Name} - {room.PricePerNight} kr/natt");
    }

}
else if (choice == "5")
{
    Console.WriteLine("Programmet avslutas!");
}

    


