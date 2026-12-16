using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Models;
using static Szallasfoglalas.Models.Booking;

namespace Szallasfoglalas.Data
{
    public class DbInitializer
    {
        public static async Task SeedAsync(PensionDbContext db)
        {
            if (await db.RoomTypes.AnyAsync())
                return;

            var types = new[]
            {
            new RoomType
            {
                Name = "Egyágyas",
                Capacity = 1,
                PricePerNight = 12000,
                Description = "Egy fő részére",
            },
            new RoomType
            {
                Name = "Kétágyas",
                Capacity = 2,
                PricePerNight = 18000,
                Description = "Két fő részére",
            },
            new RoomType
            {
                Name = "Családi",
                Capacity = 4,
                PricePerNight = 28000,
                Description = "Családoknak",
            },
        };
            db.RoomTypes.AddRange(types);
            await db.SaveChangesAsync();
            var rooms = Enumerable
                .Range(1, 8)
                .Select(i => new Room
                {
                    Number = 100 + i,
                    Floor = i <= 4 ? 1 : 2,
                    RoomTypeId =
                        i <= 2 ? types[0].Id
                        : i <= 6 ? types[1].Id
                        : types[2].Id,
                    IsActive = true,
                })
                .ToArray();
            db.Rooms.AddRange(rooms);
            var guests = Enumerable
                .Range(1, 5)
                .Select(i => new Guest
                {
                    Name = $"Vendég {i}",
                    Email = $"vendeg{i}@example.com",
                    Phone = $"+3630123456{i}",
                    RegisteredAt = DateTime.UtcNow.AddDays(-30 - i),
                })
                .ToArray();
            db.Guests.AddRange(guests);
            await db.SaveChangesAsync();
            var today = DateTime.UtcNow.Date;
            var bookings = new List<Booking>();
            for (var i = 0; i < 10; i++)
            {
                var start = today.AddDays(-40 + i * 3);
                bookings.Add(
                    new Booking
                    {
                        GuestId = guests[i % 5].Id,
                        RoomId = rooms[i % 8].Id,
                        CheckIn = start,
                        CheckOut = start.AddDays(2 + (i % 3)),
                        NumberOfGuests =
                            i % 8 <= 1 ? 1
                            : i % 8 <= 5 ? 2
                            : 3,
                        Status =
                            i < 3 ? Booking.BookingStatus.Kijelentkezett
                            : i == 3 ? Booking.BookingStatus.Lemondott
                            : i == 4 ? Booking.BookingStatus.Bejelentkezett
                            : i % 2 == 0 ? Booking.BookingStatus.Megerősített
                            : Booking.BookingStatus.Függő,
                        TotalPrice =
                            (
                                i % 8 <= 1 ? types[0].PricePerNight
                                : i % 8 <= 5 ? types[1].PricePerNight
                                : types[2].PricePerNight
                            ) * (2 + (i % 3)),
                        CreatedAt = start.AddDays(-10),
                    }
                );
            }
            db.Bookings.AddRange(bookings);
            await db.SaveChangesAsync();
            db.Reviews.AddRange(
                bookings
                    .Take(3)
                    .Select(
                        (x, i) =>
                            new Review
                            {
                                BookingId = x.Id,
                                Rating = 3 + i,
                                Comment = $"Mintaértékelés {i + 1}",
                                CreatedAt = DateTime.UtcNow.AddDays(-i),
                            }
                    )
            );
            await db.SaveChangesAsync();
        }
    }
}
