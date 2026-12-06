using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewUserEMoneyResponse
{
    [JsonProperty("UserId")]
    public string? UserId { get; set; }

    [JsonProperty("CreditedEMoney")]
    public ViewUserEMoneyResponseCreditedEMoney? CreditedEMoney { get; set; }

    [JsonProperty("DebitedEMoney")]
    public ViewUserEMoneyResponseDebitedEMoney? DebitedEMoney { get; set; }
}
