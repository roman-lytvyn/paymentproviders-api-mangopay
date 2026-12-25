namespace PaymentProviders.Api.Mangopay;

/// <summary>The error Mangopay returned.</summary>
public class MangopayError
{
	/// <summary>The description of the error.</summary>
	public string? Message { get; set; }

	/// <summary>The kind of the error, for example <c>param_error</c> or <c>ressource_not_found</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The identifier of the error; share it when asking support.</summary>
	public string? Id { get; set; }

	/// <summary>The time of the error as a Unix timestamp.</summary>
	public double? Date { get; set; }

	/// <summary>The invalid fields mapped to what is wrong with each of them.</summary>
	public Dictionary<string, string>? Errors { get; set; }

	public override string ToString() => string.Join(" ",
		new[] { Type, Message, Errors == null ? null : string.Join("; ", Errors.Select(item => item.Key + ": " + item.Value)) }
			.Where(text => !string.IsNullOrEmpty(text)));
}
