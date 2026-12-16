using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PensionBooking.Data;
using PensionBooking.DTOs;
using PensionBooking.Enums;
using PensionBooking.Models;

namespace PensionBooking.Controllers;

[ApiController, Route("api/reviews")]
public class ReviewsController(PensionDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<ReviewDto>>> Get(int page = 1, int pageSize = 10)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var q = db.Reviews.AsNoTracking().OrderByDescending(x => x.CreatedAt);
        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new ReviewDto(x.Id, x.BookingId, x.Rating, x.Comment, x.CreatedAt))
            .ToListAsync();
        return Ok(new PagedResult<ReviewDto>(items, page, pageSize, total));
    }

    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(ReviewCreateDto d)
    {
        var booking = await db.Bookings.FindAsync(d.BookingId);
        if (booking is null)
            return NotFound("A foglalás nem található.");
        if (booking.Status != BookingStatus.CheckedOut)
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
        var dto = new ReviewDto(x.Id, x.BookingId, x.Rating, x.Comment, x.CreatedAt);
        return Created($"/api/reviews", dto);
    }
}
