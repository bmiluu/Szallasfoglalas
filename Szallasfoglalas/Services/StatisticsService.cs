using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Data;
using Szallasfoglalas.Models;

namespace Szallasfoglalas.Services;

public class StatisticsService(PensionDbContext db)
{
    public async Task<object> OccupancyAsync(DateTime from, DateTime to) =>
        await db
            .RoomTypes.Select(t => new
            {
                RoomType = t.Name,
                RoomCount = t.Rooms.Count,
                BookingCount = t
                    .Rooms.SelectMany(r => r.Bookings)
                    .Count(b =>
                        b.Status != Booking.BookingStatus.Lemondott && b.CheckIn < to && b.CheckOut > from
                    ),
            })
            .ToListAsync();

    public async Task<object> RevenueAsync(DateTime from, DateTime to) =>
        await db
            .Bookings.Where(b =>
                b.Status != Booking.BookingStatus.Lemondott && b.CheckIn < to && b.CheckOut > from
            )
            .GroupBy(b => new { b.CheckIn.Year, b.CheckIn.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Revenue = g.Sum(x => x.TotalPrice),
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

    public async Task<object> RatingsAsync() =>
        await db
            .Rooms.Select(r => new
            {
                r.Id,
                r.Number,
                AverageRating = r
                    .Bookings.Where(b => b.Review != null)
                    .Select(b => (double?)b.Review!.Rating)
                    .Average(),
            })
            .ToListAsync();

    public async Task<object> TopGuestsAsync() =>
        await db
            .Guests.Select(g => new
            {
                g.Id,
                g.Name,
                BookingCount = g.Bookings.Count(b => b.Status != Booking.BookingStatus.Lemondott),
            })
            .OrderByDescending(x => x.BookingCount)
            .Take(10)
            .ToListAsync();
}
