using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class UBODeclarationResponse
{
    [JsonProperty("Id")]
    public string? Id { get; set; }

    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("CreationDate")]
    public long? CreationDate { get; set; }

    [JsonProperty("ProcessedDate")]
    public long? ProcessedDate { get; set; }

    [JsonProperty("Status")]
    public string? Status { get; set; }

    [JsonProperty("Reason")]
    public string? Reason { get; set; }

    [JsonProperty("Message")]
    public string? Message { get; set; }

    [JsonProperty("Ubos")]
    public List<UboDeclarationResponseUbosItems>? Ubos { get; set; }
}
