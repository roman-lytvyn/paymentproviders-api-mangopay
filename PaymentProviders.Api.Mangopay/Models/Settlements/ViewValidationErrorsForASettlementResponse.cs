using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Mangopay.Models;

public class ViewValidationErrorsForASettlementResponse
{
    [JsonProperty("FooterErrors")]
    public List<ViewValidationErrorsForASettlementResponseFooterErrorsItems>? FooterErrors { get; set; }

    [JsonProperty("LinesErrors")]
    public List<ViewValidationErrorsForASettlementResponseLinesErrorsItems>? LinesErrors { get; set; }
}
