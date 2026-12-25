using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SubmitADisputeDocumentRequest
{
    [JsonProperty("Status")]
    public string? Status { get; set; }
}
