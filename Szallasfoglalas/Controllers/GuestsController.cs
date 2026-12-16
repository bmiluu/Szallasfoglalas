using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionBooking.Data;
using PensionBooking.DTOs;
using PensionBooking.Models;

namespace PensionBooking.Controllers;

[ApiController, Route("api/guests")]
public class GuestsController(PensionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GuestDto>>> Get(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Guests.AsNoTracking().OrderBy(x => x.Name);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GuestDto(x.Id, x.Name, x.Email, x.Phone, x.RegisteredAt))
            .ToListAsync();
        return Ok(new PagedResult<GuestDto>(items, page, pageSize, total));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<GuestDto>> Get(int id)
    {
        var x = await db.Guests.FindAsync(id);
        return x is null
            ? NotFound()
            : Ok(new GuestDto(x.Id, x.Name, x.Email, x.Phone, x.RegisteredAt));
    }

    [HttpPost]
    public async Task<ActionResult<GuestDto>> Create(GuestCreateDto d)
    {
        var x = new Guest
        {
            Name = d.Name,
            Email = d.Email,
            Phone = d.Phone,
            RegisteredAt = DateTime.UtcNow,
        };
        db.Guests.Add(x);
        await db.SaveChangesAsync();
        var dto = new GuestDto(x.Id, x.Name, x.Email, x.Phone, x.RegisteredAt);
        return CreatedAtAction(nameof(Get), new { id = x.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, GuestUpdateDto d)
    {
        var x = await db.Guests.FindAsync(id);
        if (x is null)
            return NotFound();
        x.Name = d.Name;
        x.Email = d.Email;
        x.Phone = d.Phone;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.Guests.FindAsync(id);
        if (x is null)
            return NotFound();
        db.Guests.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
