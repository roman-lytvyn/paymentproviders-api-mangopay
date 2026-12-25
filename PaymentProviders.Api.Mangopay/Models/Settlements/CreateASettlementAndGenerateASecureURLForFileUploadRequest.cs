using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateASettlementAndGenerateASecureURLForFileUploadRequest
{
    [JsonProperty("FileName")]
    public string? FileName { get; set; }
}
