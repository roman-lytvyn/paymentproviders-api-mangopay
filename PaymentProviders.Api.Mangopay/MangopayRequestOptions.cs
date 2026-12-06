namespace PaymentProviders.Api.Mangopay;

/// <summary>Headers of a single call.</summary>
public class MangopayRequestOptions
{
	/// <summary>
	/// <c>Idempotency-Key</c>: 16 to 36 alphanumeric characters or dashes. Mangopay blocks every later request with the
	/// same key for 24 hours and answers it with a conflict, whatever the answer to the first one was.
	/// </summary>
	public string? IdempotencyKey { get; set; }
}
