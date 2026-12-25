namespace PaymentProviders.Api.Mangopay;

/// <summary>The outcome of a Mangopay call that answers with a body.</summary>
public class MangopayResponse<T> : MangopayResponse
{
	/// <summary>The parsed body of a successful call; empty when Mangopay answered without one.</summary>
	public T? Value { get; set; }
}
