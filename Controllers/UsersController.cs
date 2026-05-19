using gazibnb_dotnet_backend.Data;
using gazibnb_dotnet_backend.Dtos.Users;
using gazibnb_dotnet_backend.Models;
using gazibnb_dotnet_backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace gazibnb_dotnet_backend.Controllers;

[ApiController]
[Route("api/users")]
public sealed class UsersController(AppDbContext db, JwtTokenService jwt, PasswordService passwords) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Eksik alanlar var.");
        }

        var exists = await db.Users.AnyAsync(u => u.Email == request.Email);
        if (exists)
        {
            return BadRequest("Bu e-posta zaten kayıtlı.");
        }

        var user = new User
        {
            Email = request.Email.Trim(),
            Username = request.Username.Trim(),
        };
        user.PasswordHash = passwords.HashPassword(user, request.Password);

        db.Users.Add(user);
        await db.SaveChangesAsync();

        return Ok(user);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
        {
            return BadRequest("Eksik alanlar var.");
        }

        var username = request.Username.Trim();

        var user = await db.Users.FirstOrDefaultAsync(u => u.Username == username)
                   ?? await db.Users.FirstOrDefaultAsync(u => u.Email == username);

        if (user is null || !passwords.VerifyPassword(user, request.Password))
        {
            return Unauthorized("Kullanici adi veya sifre hatali!");
        }

        var token = jwt.CreateToken(user);
        return Ok(token);
    }

    [Authorize]
    [HttpGet("current")]
    public async Task<IActionResult> Current()
    {
        var userId = JwtTokenService.TryGetUserId(User);
        if (userId is null)
        {
            return Unauthorized();
        }

        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId.Value);
        if (user is null)
        {
            return NotFound();
        }

        // Favorites: frontend currentUser.favorites[*].listing.id kullanıyor.
        var favorites = await db.UserFavorites
            .AsNoTracking()
            .Where(f => f.UserId == userId.Value)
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

        user.Favorites = favorites;
        return Ok(user);
    }

    [Authorize]
    [HttpGet("{userId:long}")]
    public async Task<IActionResult> GetById([FromRoute] long userId)
    {
        var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId);
        return user is null ? NotFound() : Ok(user);
    }

    [Authorize]
    [HttpPut("{userId:long}")]
    public async Task<IActionResult> Update([FromRoute] long userId, [FromBody] UpdateUserRequest request)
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

        var user = await db.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
        {
            return NotFound();
        }

        if (!string.IsNullOrWhiteSpace(request.Username))
        {
            user.Username = request.Username.Trim();
        }

        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            user.PasswordHash = passwords.HashPassword(user, request.Password);
        }

        await db.SaveChangesAsync();
        return Ok(user);
    }
}
