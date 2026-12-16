using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.Services;
using Szallasfoglalas.Data;
using Szallasfoglalas.DTO;
using Szallasfoglalas.Models;

namespace PensionBooking.Controllers;

[ApiController, Route("api/bookings")]
public class BookingsController(PensionDbContext db, BookingService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DTOs.PagedResult<DTOs.BookingDTO>>> Get(
        int page = 1,
        int pageSize = 10,
        Booking.BookingStatus? status = null,
        int? guestId = null,
        DateTime? from = null,
        DateTime? to = null,
        string sortBy = "checkIn",
        bool descending = false
    )
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Bookings.AsNoTracking().Include(x => x.Guest).Include(x => x.Room).AsQueryable();
        if (status.HasValue)
            q = q.Where(x => x.Status == status);
        if (guestId.HasValue)
            q = q.Where(x => x.GuestId == guestId);
        if (from.HasValue)
            q = q.Where(x => x.CheckOut > from);
        if (to.HasValue)
            q = q.Where(x => x.CheckIn < to);
        q = sortBy.ToLowerInvariant() switch
        {
            "createdat" => descending
                ? q.OrderByDescending(x => x.CreatedAt)
                : q.OrderBy(x => x.CreatedAt),
            "totalprice" => descending
                ? q.OrderByDescending(x => x.TotalPrice)
                : q.OrderBy(x => x.TotalPrice),
            _ => descending ? q.OrderByDescending(x => x.CheckIn) : q.OrderBy(x => x.CheckIn),
        };
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new DTOs.BookingDTO(
                x.Id,
                x.GuestId,
                x.Guest!.Name,
                x.RoomId,
                x.Room!.Number,
                x.CheckIn,
                x.CheckOut,
                x.NumberOfGuests,
                x.Status,
                x.TotalPrice,
                x.CreatedAt
            ))
            .ToListAsync();
        return Ok(new DTOs.PagedResult<DTOs.BookingDTO>(items, page, pageSize, total));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DTOs.BookingDTO>> Get(int id)
    {
        var x = await db
            .Bookings.Include(x => x.Guest)
            .Include(x => x.Room)
            .FirstOrDefaultAsync(x => x.Id == id);
        return x is null
            ? NotFound()
            : Ok(
                new DTOs.BookingDTO(
                    x.Id,
                    x.GuestId,
                    x.Guest!.Name,
                    x.RoomId,
                    x.Room!.Number,
                    x.CheckIn,
                    x.CheckOut,
                    x.NumberOfGuests,
                    x.Status,
                    x.TotalPrice,
                    x.CreatedAt
                )
            );
    }

    [HttpPost]
    public async Task<ActionResult<DTOs.BookingDTO>> Create(DTOs.BookingCreateDTO d)
    {
        var x = await service.CreateAsync(d);
        var guest = await db.Guests.FindAsync(x.GuestId);
        var room = await db.Rooms.FindAsync(x.RoomId);
        return CreatedAtAction(
            nameof(Get),
            new { id = x.Id },
            new DTOs.BookingDTO(
                x.Id,
                x.GuestId,
                guest!.Name,
                x.RoomId,
                room!.Number,
                x.CheckIn,
                x.CheckOut,
                x.NumberOfGuests,
                x.Status,
                x.TotalPrice,
                x.CreatedAt
            )
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DTOs.BookingUpdateDTO d)
    {
        await service.UpdateAsync(id, d);
        return NoContent();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, DTOs.ChangeBookingStatusDTO d)
    {
        await service.ChangeStatusAsync(id, d.Status);
        return NoContent();
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id)
    {
        await service.ChangeStatusAsync(id, Booking.BookingStatus.Lemondott);
        return NoContent();
    }
}
