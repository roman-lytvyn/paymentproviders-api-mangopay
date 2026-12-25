using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayQuotesApi
{
    [Post("/v2.01/conversions/quote")]
    Task<ApiResponse<CreateAQuoteResponse>> CreateQuote([Body] CreateAQuoteRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/conversions/quote/{quoteId}")]
    Task<ApiResponse<ViewAQuoteResponse>> GetQuote(string quoteId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
