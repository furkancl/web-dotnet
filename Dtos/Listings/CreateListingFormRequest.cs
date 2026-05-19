using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace gazibnb_dotnet_backend.Dtos.Listings;

public sealed class CreateListingFormRequest
{
    [FromForm(Name = "listing")]
    public string Listing { get; set; } = string.Empty;

    [FromForm(Name = "imageFile")]
    public IFormFile? ImageFile { get; set; }
}
