using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayRefundsApi
{
    [Get("/v2.01/payins/{payInId}/refunds")]
    Task<ApiResponse<ListRefundsForAPayInResponse>> ListRefundsPayIn(string payInId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/payins/{payInId}/refunds")]
    Task<ApiResponse<PayInRefundResponse>> CreateRefundPayIn(string payInId, [Body] CreateARefundForAPayInRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/transfers/{transferId}/refunds")]
    Task<ApiResponse<ListRefundsForATransferResponse>> ListRefundsTransfer(string transferId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Post("/v2.01/transfers/{transferId}/refunds")]
    Task<ApiResponse<TransferRefundResponse>> CreateRefundTransfer(string transferId, [Body] CreateARefundForATransferRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/refunds/{refundId}")]
    Task<ApiResponse<ViewARefundResponse>> GetRefund(string refundId, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/payouts/{payoutId}/refunds")]
    Task<ApiResponse<ListRefundsForAPayoutResponse>> ListRefundsPayout(string payoutId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);

    [Get("/v2.01/repudiations/{repudiationId}/refunds")]
    Task<ApiResponse<ListRefundsForARepudiationResponse>> ListRefundsRepudiation(string repudiationId, [Query(CollectionFormat.Multi)] IDictionary<string, object> query, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
