using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class CreateASettlementTransferRequest
{
    [JsonProperty("AuthorId")]
    public string? AuthorId { get; set; }

    [JsonProperty("DebitedFunds")]
    public CreateASettlementTransferRequestDebitedFunds? DebitedFunds { get; set; }

    [JsonProperty("Fees")]
    public CreateASettlementTransferRequestFees? Fees { get; set; }
}
