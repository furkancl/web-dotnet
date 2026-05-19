using gazibnb_dotnet_backend.Models;

namespace gazibnb_dotnet_backend.Dtos.Listings;

public sealed class CreateListingRequest
{
    public string? Category { get; set; }
    public int? GuestCount { get; set; }
    public int? RoomCount { get; set; }
    public int? BathroomCount { get; set; }
    public double? Price { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public Location? Location { get; set; }
    public long UserId { get; set; }
}
