namespace gazibnb_dotnet_backend.Dtos.Reservations;

public sealed class CreateReservationRequest
{
    public double? TotalPrice { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public long ListingId { get; set; }
    public long UserId { get; set; }
}
