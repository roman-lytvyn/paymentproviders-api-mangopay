using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewSupportedBanksForPayByBankResponseSupportedBanksCountriesItemsBanksItems
{
    [JsonProperty("BankName")]
    public string? BankName { get; set; }

    [JsonProperty("Scheme")]
    public List<string>? Scheme { get; set; }

    [JsonProperty("Name")]
    public string? Name { get; set; }
}
