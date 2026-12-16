using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Data;
using Szallasfoglalas.DTO;
using Szallasfoglalas.Models;

namespace Szallasfoglalas.Services;

public class BookingService(PensionDbContext db)
{
    public async Task<Booking> CreateAsync(DTOs.BookingCreateDTO dto)
    {
        ValidateDates(dto.CheckIn, dto.CheckOut);
        var guest = await db.Guests.FindAsync(dto.GuestId)
            ?? throw new KeyNotFoundException("A megadott vendég nem található.");
        var room = await db
            .Rooms.Include(x => x.RoomType)
            .FirstOrDefaultAsync(x => x.Id == dto.RoomId)
            ?? throw new KeyNotFoundException("A megadott szoba nem található.");
        if (!room.IsActive)
            throw new InvalidOperationException("Inaktív szoba nem foglalható.");
        if (dto.NumberOfGuests > room.RoomType!.Capacity)
            throw new InvalidOperationException("A vendégek száma meghaladja a szoba kapacitását.");
        var conflict = await db.Bookings.AnyAsync(x =>
            x.RoomId == dto.RoomId
            && x.Status != Booking.BookingStatus.Lemondott
            && x.CheckIn < dto.CheckOut
            && x.CheckOut > dto.CheckIn
        );
        if (conflict)
            throw new InvalidOperationException("A szoba a megadott időszakban már foglalt.");
        var nights = (dto.CheckOut.Date - dto.CheckIn.Date).Days;
        var booking = new Booking
        {
            GuestId = guest.Id,
            RoomId = room.Id,
            CheckIn = dto.CheckIn.Date,
            CheckOut = dto.CheckOut.Date,
            NumberOfGuests = dto.NumberOfGuests,
            Status = Booking.BookingStatus.Függő,
            TotalPrice = nights * room.RoomType.PricePerNight,
            CreatedAt = DateTime.UtcNow,
        };
        db.Bookings.Add(booking);
        await db.SaveChangesAsync();
        return booking;
    }

    public async Task<Booking> UpdateAsync(int id, DTOs.BookingUpdateDTO dto)
    {
        ValidateDates(dto.CheckIn, dto.CheckOut);
        var booking = await db
            .Bookings.Include(x => x.Room)
                .ThenInclude(x => x!.RoomType)
            .FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new KeyNotFoundException("A foglalás nem található.");
        if (
            booking.Status
            is Booking.BookingStatus.Bejelentkezett
                or Booking.BookingStatus.Kijelentkezett
                or Booking.BookingStatus.Lemondott
        )
            throw new InvalidOperationException(
                "Ez a foglalás ebben az állapotban már nem módosítható."
            );
        var room = await db
            .Rooms.Include(x => x.RoomType)
            .FirstOrDefaultAsync(x => x.Id == dto.RoomId)
            ?? throw new KeyNotFoundException("A megadott szoba nem található.");
        if (!await db.Guests.AnyAsync(x => x.Id == dto.GuestId))
            throw new KeyNotFoundException("A megadott vendég nem található.");
        if (!room.IsActive)
            throw new InvalidOperationException("Inaktív szoba nem foglalható.");
        if (dto.NumberOfGuests > room.RoomType!.Capacity)
            throw new InvalidOperationException("A vendégek száma meghaladja a szoba kapacitását.");
        if (
            await db.Bookings.AnyAsync(x =>
                x.Id != id
                && x.RoomId == dto.RoomId
                && x.Status != Booking.BookingStatus.Lemondott
                && x.CheckIn < dto.CheckOut
                && x.CheckOut > dto.CheckIn
            )
        )
            throw new InvalidOperationException("A szoba a megadott időszakban már foglalt.");
        booking.GuestId = dto.GuestId;
        booking.RoomId = dto.RoomId;
        booking.CheckIn = dto.CheckIn.Date;
        booking.CheckOut = dto.CheckOut.Date;
        booking.NumberOfGuests = dto.NumberOfGuests;
        booking.TotalPrice =
            (dto.CheckOut.Date - dto.CheckIn.Date).Days * room.RoomType.PricePerNight;
        await db.SaveChangesAsync();
        return booking;
    }

    public async Task ChangeStatusAsync(int id, Booking.BookingStatus next)
    {
        var b = await db.Bookings.FindAsync(id)
            ?? throw new KeyNotFoundException("A foglalás nem található.");
        var allowed = (b.Status, next) switch
        {
            (Booking.BookingStatus.Függő, Booking.BookingStatus.Megerősített) => true,
            (Booking.BookingStatus.Függő, Booking.BookingStatus.Lemondott) => true,
            (Booking.BookingStatus.Megerősített, Booking.BookingStatus.Bejelentkezett) => true,
            (Booking.BookingStatus.Megerősített, Booking.BookingStatus.Lemondott) => true,
            (Booking.BookingStatus.Bejelentkezett, Booking.BookingStatus.Kijelentkezett) => true,
            _ => false,
        };
        if (!allowed)
            throw new InvalidOperationException(
                $"Érvénytelen állapotváltás: {b.Status} -> {next}."
            );
        if (next == Booking.BookingStatus.Lemondott && DateTime.UtcNow.Date >= b.CheckIn.Date)
            throw new InvalidOperationException(
                "A foglalás csak az érkezés napja előtt mondható le."
            );
        b.Status = next;
        await db.SaveChangesAsync();
    }

    private static void ValidateDates(DateTime checkIn, DateTime checkOut)
    {
        if (checkOut.Date <= checkIn.Date)
            throw new ArgumentException("A távozás dátumának az érkezés dátuma után kell lennie.");
    }
}
