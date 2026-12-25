using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayConversionsApi
{
    [Post("/v2.01/conversions/quoted-conversion")]
    Task<ApiResponse<CreateAQuotedConversionBetweenUserWalletsResponse>> CreateQuotedConversionUserWallets([Body] CreateAQuotedConversionBetweenUserWalletsRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/conversions/instant-conversion")]
    Task<ApiResponse<CreateAnInstantConversionBetweenUserWalletsResponse>> CreateInstantConversionUserWallets([Body] CreateAnInstantConversionBetweenUserWalletsRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/clients/conversions/quoted-conversion")]
    Task<ApiResponse<QuotedConversionClientWalletsResponse>> CreateQuotedConversionClientWallets([Body] CreateAQuotedConversionBetweenClientWalletsRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/clients/conversions/instant-conversion")]
    Task<ApiResponse<InstantConversionClientWalletsResponse>> CreateInstantConversionClientWallets([Body] CreateAnInstantConversionBetweenClientWalletsRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/conversions/{conversionId}")]
    Task<ApiResponse<ConversionResponse>> GetConversion(string conversionId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
