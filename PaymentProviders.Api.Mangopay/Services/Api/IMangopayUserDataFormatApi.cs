using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PaymentProviders.Api.Mangopay.Models;
using Refit;

namespace PaymentProviders.Api.Mangopay.Services.Api;

internal interface IMangopayUserDataFormatApi
{
    [Post("/v2.01/users/data-formats/validation")]
    Task<ApiResponse<ValidateTheFormatOfUserDataResponse>> ValidateUserDataFormat([Body] ValidateTheFormatOfUserDataRequest? request, [HeaderCollection] IDictionary<string, string> headers, CancellationToken cancellationToken);
}
