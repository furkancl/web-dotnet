using System.Text.Json.Serialization;

namespace gazibnb_dotnet_backend.Models;

public sealed class User
{
    public long Id { get; set; }

    public string Username { get; set; } = "";

    public string Email { get; set; } = "";

    public DateTime? EmailVerified { get; set; }

    public string? Image { get; set; }

    [JsonIgnore]
    public string PasswordHash { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public List<UserFavorite>? Favorites { get; set; }
}
