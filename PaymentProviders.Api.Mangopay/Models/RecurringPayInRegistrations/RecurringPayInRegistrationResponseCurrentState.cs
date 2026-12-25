using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class RecurringPayInRegistrationResponseCurrentState
{
    [JsonProperty("PayinsLinked")]
    public long? PayinsLinked { get; set; }

    [JsonProperty("CumulatedDebitedAmount")]
    public RecurringPayInRegistrationResponseCurrentStateCumulatedDebitedAmount? CumulatedDebitedAmount { get; set; }

    [JsonProperty("CumulatedFeesAmount")]
    public RecurringPayInRegistrationResponseCurrentStateCumulatedFeesAmount? CumulatedFeesAmount { get; set; }

    [JsonProperty("LastPayinId")]
    public string? LastPayinId { get; set; }
}
