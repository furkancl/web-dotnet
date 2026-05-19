namespace gazibnb_dotnet_backend.Dtos.Users;

public sealed class LoginRequest
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
