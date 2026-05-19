using gazibnb_dotnet_backend.Data;
using gazibnb_dotnet_backend.Dtos.Reservations;
using gazibnb_dotnet_backend.Models;
using gazibnb_dotnet_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gazibnb_dotnet_backend.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(AppDbContext db) : ControllerBase
{
    [Authorize]
    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetForUser([FromRoute] long userId)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null) return Unauthorized();
        if (currentUserId.Value != userId) return Forbid();

        var reservations = await db.Reservations
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(reservations);
    }

    [Authorize]
    [HttpGet("listing/{listingId:long}")]
    public async Task<IActionResult> GetForListing([FromRoute] long listingId)
    {
        var reservations = await db.Reservations
            .AsNoTracking()
            .Where(r => r.ListingId == listingId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(reservations);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReservationRequest request)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null) return Unauthorized();

        if (request.UserId != currentUserId.Value)
        {
            return Forbid();
        }

        var listingExists = await db.Listings.AsNoTracking().AnyAsync(l => l.Id == request.ListingId);
        if (!listingExists)
        {
            return NotFound("İlan bulunamadı.");
        }

        var reservation = new Reservation
        {
            UserId = request.UserId,
            ListingId = request.ListingId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalPrice = request.TotalPrice,
        };

        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        return Ok(reservation);
    }

    [Authorize]
    [HttpDelete("{reservationId:long}")]
    public async Task<IActionResult> Cancel([FromRoute] long reservationId)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null) return Unauthorized();

        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == reservationId);
        if (reservation is null) return NotFound();

        if (reservation.UserId != currentUserId.Value)
        {
            return Forbid();
        }

        db.Reservations.Remove(reservation);
        await db.SaveChangesAsync();
        return Ok();
    }
}
