namespace gazibnb_dotnet_backend.Dtos.Users;

public sealed class UpdateUserRequest
{
    public string? Username { get; set; }
    public string? Password { get; set; }
}
