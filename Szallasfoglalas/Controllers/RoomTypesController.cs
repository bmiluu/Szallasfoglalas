using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalas.DTO;
using Szallasfoglalas.Data;
using Szallasfoglalas.Models;

namespace PensionBooking.Controllers;

[ApiController, Route("api/roomtypes")]
public class RoomTypesController(PensionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DTOs.PagedResult<DTOs.RoomTypeDTO>>> Get(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.RoomTypes.AsNoTracking().OrderBy(x => x.Name);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new DTOs.RoomTypeDTO(x.Id, x.Name, x.Capacity, x.PricePerNight, x.Description))
            .ToListAsync();
        return Ok(new DTOs.PagedResult<DTOs.RoomTypeDTO>(items, page, pageSize, total));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DTOs.RoomTypeDTO>> Get(int id)
    {
        var x = await db.RoomTypes.FindAsync(id);
        return x is null
            ? NotFound()
            : Ok(new DTOs.RoomTypeDTO(x.Id, x.Name, x.Capacity, x.PricePerNight, x.Description));
    }

    [HttpPost]
    public async Task<ActionResult<DTOs.RoomTypeDTO>> Create(DTOs.RoomTypeCreateDTO d)
    {
        var x = new RoomType
        {
            Name = d.Name,
            Capacity = d.Capacity,
            PricePerNight = d.PricePerNight,
            Description = d.Description,
        };
        db.RoomTypes.Add(x);
        await db.SaveChangesAsync();
        var dto = new DTOs.RoomTypeDTO(x.Id, x.Name, x.Capacity, x.PricePerNight, x.Description);
        return CreatedAtAction(nameof(Get), new { id = x.Id }, dto);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DTOs.RoomTypeUpdateDTO d)
    {
        var x = await db.RoomTypes.FindAsync(id);
        if (x is null)
            return NotFound();
        x.Name = d.Name;
        x.Capacity = d.Capacity;
        x.PricePerNight = d.PricePerNight;
        x.Description = d.Description;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await db.RoomTypes.FindAsync(id);
        if (x is null)
            return NotFound();
        db.RoomTypes.Remove(x);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
