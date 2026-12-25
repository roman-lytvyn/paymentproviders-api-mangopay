using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class SettlementFileUploadResponse
{
    [JsonProperty("UploadUrl")]
    public string? UploadUrl { get; set; }

    [JsonProperty("SettlementId")]
    public string? SettlementId { get; set; }
}
