using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionBooking.Data;
using PensionBooking.DTOs;
using PensionBooking.Enums;
using PensionBooking.Models;

namespace PensionBooking.Controllers;

[ApiController, Route("api/rooms")]
public class RoomsController(PensionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<RoomDto>>> Get(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Rooms.AsNoTracking().Include(x => x.RoomType).OrderBy(x => x.Number);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new RoomDto(
                x.Id,
                x.Number,
                x.Floor,
                x.RoomTypeId,
                x.RoomType!.Name,
                x.RoomType.Capacity,
                x.RoomType.PricePerNight,
                x.IsActive
            ))
            .ToListAsync();
        return Ok(new PagedResult<RoomDto>(items, page, pageSize, total));
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<RoomDto>>> Available(
        DateTime checkIn,
        DateTime checkOut,
        int guests = 1
    )
    {
        if (checkOut.Date <= checkIn.Date || guests < 1)
            return BadRequest("Érvénytelen dátum vagy vendégszám.");
        var q = db
            .Rooms.AsNoTracking()
            .Include(x => x.RoomType)
            .Where(r =>
                r.IsActive
                && r.RoomType!.Capacity >= guests
                && !r.Bookings.Any(b =>
                    b.Status != BookingStatus.Cancelled
                    && b.CheckIn < checkOut
                    && b.CheckOut > checkIn
                )
            );
        return Ok(
            await q.Select(x => new RoomDto(
                    x.Id,
                    x.Number,
                    x.Floor,
                    x.RoomTypeId,
                    x.RoomType!.Name,
                    x.RoomType.Capacity,
                    x.RoomType.PricePerNight,
                    x.IsActive
                ))
                .ToListAsync()
        );
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> Get(int id)
    {
        var x = await db.Rooms.Include(x => x.RoomType).FirstOrDefaultAsync(x => x.Id == id);
        return x is null
            ? NotFound()
            : Ok(
                new RoomDto(
                    x.Id,
                    x.Number,
                    x.Floor,
                    x.RoomTypeId,
                    x.RoomType!.Name,
                    x.RoomType.Capacity,
                    x.RoomType.PricePerNight,
                    x.IsActive
                )
            );
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(RoomCreateDto d)
    {
        var type = await db.RoomTypes.FindAsync(d.RoomTypeId);
        if (type is null)
            return BadRequest("Ismeretlen szobatípus.");
        var x = new Room
        {
            Number = d.Number,
            Floor = d.Floor,
            RoomTypeId = d.RoomTypeId,
            IsActive = d.IsActive,
        };
        db.Rooms.Add(x);
        await db.SaveChangesAsync();
        return CreatedAtAction(
            nameof(Get),
            new { id = x.Id },
            new RoomDto(
                x.Id,
                x.Number,
                x.Floor,
                x.RoomTypeId,
                type.Name,
                type.Capacity,
                type.PricePerNight,
                x.IsActive
            )
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, RoomUpdateDto d)
    {
        var x = await db.Rooms.FindAsync(id);
        if (x is null)
            return NotFound();
        if (!await db.RoomTypes.AnyAsync(t => t.Id == d.RoomTypeId))
            return BadRequest("Ismeretlen szobatípus.");
        x.Number = d.Number;
        x.Floor = d.Floor;
        x.RoomTypeId = d.RoomTypeId;
        x.IsActive = d.IsActive;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Rooms.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Rooms.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
