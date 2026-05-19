namespace gazibnb_dotnet_backend.Dtos.Users;

public sealed class RegisterRequest
{
    public string Email { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}
