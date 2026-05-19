using System.Text.Json.Serialization;

namespace gazibnb_dotnet_backend.Models;

public sealed class Listing
{
    public long Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? Category { get; set; }

    public int? RoomCount { get; set; }

    public int? BathroomCount { get; set; }

    public int? GuestCount { get; set; }

    public Location? Location { get; set; }

    public long UserId { get; set; }

    public double? Price { get; set; }

    [JsonIgnore]
    public byte[]? ImageData { get; set; }

    [JsonIgnore]
    public string? ImageContentType { get; set; }
}
