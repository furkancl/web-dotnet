using System.Text.Json.Serialization;

namespace gazibnb_dotnet_backend.Models;

public sealed class UserFavorite
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long ListingId { get; set; }

    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public User? User { get; set; }

    public Listing? Listing { get; set; }
}
