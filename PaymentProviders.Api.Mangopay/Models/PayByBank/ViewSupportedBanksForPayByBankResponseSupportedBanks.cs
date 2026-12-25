using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewSupportedBanksForPayByBankResponseSupportedBanks
{
    [JsonProperty("Countries")]
    public List<ViewSupportedBanksForPayByBankResponseSupportedBanksCountriesItems>? Countries { get; set; }
}
