using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayConversionRatesApi
{
    [Get("/v2.01/conversions/rate/{debitedCurrency}/{creditedCurrency}")]
    Task<ApiResponse<ViewAnIndicativeConversionRateResponse>> GetConversionRate(string debitedCurrency, string creditedCurrency, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
