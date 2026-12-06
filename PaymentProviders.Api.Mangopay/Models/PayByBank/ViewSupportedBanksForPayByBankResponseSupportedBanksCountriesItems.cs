using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewSupportedBanksForPayByBankResponseSupportedBanksCountriesItems
{
    [JsonProperty("Banks")]
    public List<ViewSupportedBanksForPayByBankResponseSupportedBanksCountriesItemsBanksItems>? Banks { get; set; }

    [JsonProperty("Country")]
    public string? Country { get; set; }
}
