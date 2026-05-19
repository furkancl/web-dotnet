using gazibnb_dotnet_backend.Data;
using gazibnb_dotnet_backend.Dtos.Favorites;
using gazibnb_dotnet_backend.Models;
using gazibnb_dotnet_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gazibnb_dotnet_backend.Controllers;

[ApiController]
[Authorize]
[Route("api/users/favorites")]
public sealed class UserFavoritesController(AppDbContext db) : ControllerBase
{
    [HttpPost("addFavorite")]
    public async Task<IActionResult> AddFavorite([FromBody] AddFavoriteRequest request)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        if (request.User.Id != currentUserId.Value)
        {
            return Forbid();
        }

        var listing = await db.Listings.AsNoTracking().FirstOrDefaultAsync(l => l.Id == request.Listing.Id);
        if (listing is null)
        {
            return NotFound("İlan bulunamadı.");
        }

        var existing = await db.UserFavorites
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.UserId == request.User.Id && f.ListingId == request.Listing.Id);

        if (existing is not null)
        {
            return Ok(existing);
        }

        var favorite = new UserFavorite
        {
            UserId = request.User.Id,
            ListingId = request.Listing.Id,
        };

        db.UserFavorites.Add(favorite);
        await db.SaveChangesAsync();

        favorite.Listing = listing;
        return Ok(favorite);
    }

    [HttpDelete("remove/{userId:long}/{listingId:long}")]
    public async Task<IActionResult> RemoveFavorite([FromRoute] long userId, [FromRoute] long listingId)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        if (currentUserId.Value != userId)
        {
            return Forbid();
        }

        var favorite = await db.UserFavorites.FirstOrDefaultAsync(f => f.UserId == userId && f.ListingId == listingId);
        if (favorite is null)
        {
            return NotFound();
        }

        db.UserFavorites.Remove(favorite);
        await db.SaveChangesAsync();

        return Ok();
    }

    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetFavorites([FromRoute] long userId)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        if (currentUserId.Value != userId)
        {
            return Forbid();
        }

        var favorites = await db.UserFavorites
            .AsNoTracking()
            .Where(f => f.UserId == userId)
            .Select(f => new UserFavorite
            {
                Id = f.Id,
                UserId = f.UserId,
                ListingId = f.ListingId,
                CreatedAt = f.CreatedAt,
                Listing = f.Listing == null
                    ? null
                    : new Listing
                    {
                        Id = f.Listing.Id,
                        Title = f.Listing.Title,
                        Description = f.Listing.Description,
                        Category = f.Listing.Category,
                        RoomCount = f.Listing.RoomCount,
                        BathroomCount = f.Listing.BathroomCount,
                        GuestCount = f.Listing.GuestCount,
                        Location = f.Listing.Location,
                        UserId = f.Listing.UserId,
                        Price = f.Listing.Price,
                        CreatedAt = f.Listing.CreatedAt,
                        UpdatedAt = f.Listing.UpdatedAt,
                    }
            })
            .ToListAsync();

        return Ok(favorites);
    }
}
