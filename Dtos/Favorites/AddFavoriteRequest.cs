namespace gazibnb_dotnet_backend.Dtos.Favorites;

public sealed class AddFavoriteRequest
{
    public IdRef User { get; set; } = new();
    public IdRef Listing { get; set; } = new();

    public sealed class IdRef
    {
        public long Id { get; set; }
    }
}
