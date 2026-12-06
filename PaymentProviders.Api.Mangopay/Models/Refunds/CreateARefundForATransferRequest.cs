using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateARefundForATransferRequest
{
    [JsonProperty("Tag")]
    public string? Tag { get; set; }

    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateARefundForATransferRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateARefundForATransferRequestFees? Fees { get; set; }
}
