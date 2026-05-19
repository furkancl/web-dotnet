using System.Text.Json;
using gazibnb_dotnet_backend.Data;
using gazibnb_dotnet_backend.Dtos.Listings;
using gazibnb_dotnet_backend.Models;
using gazibnb_dotnet_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gazibnb_dotnet_backend.Controllers;

[ApiController]
[Route("api/listings")]
public sealed class ListingsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var listings = await db.Listings
            .AsNoTracking()
            .Select(l => new Listing
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Category = l.Category,
                RoomCount = l.RoomCount,
                BathroomCount = l.BathroomCount,
                GuestCount = l.GuestCount,
                Location = l.Location,
                UserId = l.UserId,
                Price = l.Price,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
            })
            .ToListAsync();

        return Ok(listings);
    }

    [HttpGet("{listingId:long}")]
    public async Task<IActionResult> GetById([FromRoute] long listingId)
    {
        var listing = await db.Listings
            .AsNoTracking()
            .Where(l => l.Id == listingId)
            .Select(l => new Listing
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Category = l.Category,
                RoomCount = l.RoomCount,
                BathroomCount = l.BathroomCount,
                GuestCount = l.GuestCount,
                Location = l.Location,
                UserId = l.UserId,
                Price = l.Price,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
            })
            .FirstOrDefaultAsync();

        return listing is null ? NotFound() : Ok(listing);
    }

    [HttpGet("user/{userId:long}")]
    public async Task<IActionResult> GetForUser([FromRoute] long userId)
    {
        var listings = await db.Listings
            .AsNoTracking()
            .Where(l => l.UserId == userId)
            .Select(l => new Listing
            {
                Id = l.Id,
                Title = l.Title,
                Description = l.Description,
                Category = l.Category,
                RoomCount = l.RoomCount,
                BathroomCount = l.BathroomCount,
                GuestCount = l.GuestCount,
                Location = l.Location,
                UserId = l.UserId,
                Price = l.Price,
                CreatedAt = l.CreatedAt,
                UpdatedAt = l.UpdatedAt,
            })
            .ToListAsync();

        return Ok(listings);
    }

    [Authorize]
    [HttpPost]
    [RequestSizeLimit(15_000_000)]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Create([FromForm] CreateListingFormRequest form)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var payload = JsonSerializer.Deserialize<CreateListingRequest>(form.Listing, options);
        if (payload is null)
        {
            return BadRequest("Listeleme verisi okunamadı.");
        }

        if (payload.UserId != currentUserId.Value)
        {
            return Forbid();
        }

        var entity = new Listing
        {
            Title = payload.Title,
            Description = payload.Description,
            Category = payload.Category,
            RoomCount = payload.RoomCount,
            BathroomCount = payload.BathroomCount,
            GuestCount = payload.GuestCount,
            Location = payload.Location,
            UserId = payload.UserId,
            Price = payload.Price,
        };

        if (form.ImageFile is not null && form.ImageFile.Length > 0)
        {
            await using var ms = new MemoryStream();
            await form.ImageFile.CopyToAsync(ms);
            entity.ImageData = ms.ToArray();
            entity.ImageContentType = form.ImageFile.ContentType;
        }

        db.Listings.Add(entity);
        await db.SaveChangesAsync();

        // response: image alanlarını dönmeyelim
        var response = new Listing
        {
            Id = entity.Id,
            Title = entity.Title,
            Description = entity.Description,
            Category = entity.Category,
            RoomCount = entity.RoomCount,
            BathroomCount = entity.BathroomCount,
            GuestCount = entity.GuestCount,
            Location = entity.Location,
            UserId = entity.UserId,
            Price = entity.Price,
            CreatedAt = entity.CreatedAt,
            UpdatedAt = entity.UpdatedAt,
        };

        return Ok(response);
    }

    [Authorize]
    [HttpDelete("{listingId:long}")]
    public async Task<IActionResult> Delete([FromRoute] long listingId)
    {
        var currentUserId = JwtTokenService.TryGetUserId(User);
        if (currentUserId is null)
        {
            return Unauthorized();
        }

        var listing = await db.Listings.FirstOrDefaultAsync(l => l.Id == listingId);
        if (listing is null)
        {
            return NotFound();
        }

        if (listing.UserId != currentUserId.Value)
        {
            return Forbid();
        }

        db.Listings.Remove(listing);
        await db.SaveChangesAsync();
        return Ok();
    }

    [HttpGet("{listingId:long}/image")]
    public async Task<IActionResult> GetImage([FromRoute] long listingId)
    {
        var listing = await db.Listings.AsNoTracking().FirstOrDefaultAsync(l => l.Id == listingId);
        if (listing is null || listing.ImageData is null || listing.ImageData.Length == 0)
        {
            return NotFound();
        }

        var contentType = string.IsNullOrWhiteSpace(listing.ImageContentType)
            ? "application/octet-stream"
            : listing.ImageContentType;

        return File(listing.ImageData, contentType);
    }
}
