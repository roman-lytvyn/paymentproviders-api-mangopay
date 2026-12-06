using System.Net;

namespace PaymentProviders.Api.Mangopay;

/// <summary>The outcome of one Mangopay call. API errors are returned here, not thrown.</summary>
public partial class MangopayResponse
{
	public HttpStatusCode StatusCode { get; set; }

	/// <summary>The error Mangopay returned, when the call failed.</summary>
	public MangopayError? Error { get; set; }

	public bool IsSuccess => Error == null && (int)StatusCode >= 200 && (int)StatusCode < 300;
}
