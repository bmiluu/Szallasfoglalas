using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Szallasfoglalas.DTO;
using Szallasfoglalas.Models;
using Szallasfoglalas.Data;

namespace PensionBooking.Controllers;

[ApiController, Route("api/reviews")]
public class ReviewsController(PensionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<DTOs.PagedResult<DTOs.ReviewDTO>>> Get(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Reviews.AsNoTracking().OrderByDescending(x => x.CreatedAt);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new DTOs.ReviewDTO(x.Id, x.BookingId, x.Rating, x.Comment, x.CreatedAt))
            .ToListAsync();
        return Ok(new DTOs.PagedResult<DTOs.ReviewDTO>(items, page, pageSize, total));
    }

    [HttpPost]
    public async Task<ActionResult<DTOs.ReviewDTO>> Create(DTOs.ReviewCreateDTO d)
    {
        var booking = await db.Bookings.FindAsync(d.BookingId);
        if (booking is null)
            return NotFound("A foglalás nem található.");
        if (booking.Status != Booking.BookingStatus.Kijelentkezett)
            return Conflict("Értékelést csak lezárult foglalásra lehet adni.");
        if (await db.Reviews.AnyAsync(x => x.BookingId == d.BookingId))
            return Conflict("Ehhez a foglaláshoz már tartozik értékelés.");
        var x = new Review
        {
            BookingId = d.BookingId,
            Rating = d.Rating,
            Comment = d.Comment,
            CreatedAt = DateTime.UtcNow,
        };
        db.Reviews.Add(x);
        await db.SaveChangesAsync();
        var dto = new DTOs.ReviewDTO(x.Id, x.BookingId, x.Rating, x.Comment, x.CreatedAt);
        return Created($"/api/reviews", dto);
    }
}
