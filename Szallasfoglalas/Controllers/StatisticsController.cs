using Microsoft.AspNetCore.Mvc;
using Szallasfoglalas.Services;

namespace PensionBooking.Controllers;

[ApiController, Route("api/statistics")]
public class StatisticsController(StatisticsService service) : ControllerBase
{
    [HttpGet("occupancy")]
    public async Task<IActionResult> Occupancy(DateTime from, DateTime to)
    {
        if (to <= from)
            return BadRequest("A 'to' dátumnak későbbinek kell lennie.");
        return Ok(await service.OccupancyAsync(from, to));
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> Revenue(DateTime from, DateTime to)
    {
        if (to <= from)
            return BadRequest("A 'to' dátumnak későbbinek kell lennie.");
        return Ok(await service.RevenueAsync(from, to));
    }

    [HttpGet("ratings")]
    public async Task<IActionResult> Ratings() => Ok(await service.RatingsAsync());

    [HttpGet("top-guests")]
    public async Task<IActionResult> TopGuests() => Ok(await service.TopGuestsAsync());
}
