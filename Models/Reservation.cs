namespace gazibnb_dotnet_backend.Models;

public sealed class Reservation
{
    public long Id { get; set; }

    public long UserId { get; set; }

    public long ListingId { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public double? TotalPrice { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
