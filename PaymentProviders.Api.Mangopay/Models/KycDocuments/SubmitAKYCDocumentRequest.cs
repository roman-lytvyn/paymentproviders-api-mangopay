using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SubmitAKYCDocumentRequest
{
    [JsonProperty("Status")]
    public string? Status { get; set; }
}
