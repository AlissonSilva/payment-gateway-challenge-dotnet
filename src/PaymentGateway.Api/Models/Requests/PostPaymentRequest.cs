using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace PaymentGateway.Api.Models.Requests;

/// <summary>Payload for processing a card payment.</summary>
public sealed record PostPaymentRequest : IValidatableObject
{
    [JsonPropertyName("cardNumber")]
    public string? CardNumber { get; init; }

    [JsonPropertyName("card_number")]
    public string? CardNumberSnakeCase { get; init; }

    [JsonIgnore]
    public int CardNumberLastFour { get; init; }

    [Range(1, 12)]
    public int ExpiryMonth { get; init; }

    [Range(1, int.MaxValue)]
    public int ExpiryYear { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public string? Currency { get; init; }

    [Range(1, int.MaxValue)]
    public int Amount { get; init; }

    [JsonIgnore]
    public int Cvv { get; init; }

    [JsonPropertyName("cvv")]
    [JsonConverter(typeof(FlexibleCvvConverter))]
    public string? CvvText { get; init; }

    [JsonIgnore]
    public string EffectiveCardNumber => CardNumber ?? CardNumberSnakeCase ?? string.Empty;

    [JsonIgnore]
    public string EffectiveCvv => CvvText ?? (Cvv == 0 ? string.Empty : Cvv.ToString());

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var cardNumber = EffectiveCardNumber;
        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Length is < 14 or > 19 || !cardNumber.All(char.IsDigit))
            yield return new ValidationResult("CardNumber must contain 14-19 numeric characters.", [nameof(CardNumber)]);

        if (ExpiryMonth is < 1 or > 12)
            yield return new ValidationResult("ExpiryMonth must be between 1 and 12.", [nameof(ExpiryMonth)]);

        var now = DateTime.UtcNow;
        if (ExpiryYear < now.Year || (ExpiryYear == now.Year && ExpiryMonth < now.Month))
            yield return new ValidationResult("The card expiry must be in the future.", [nameof(ExpiryYear), nameof(ExpiryMonth)]);

        if (Currency is null || Currency.Length != 3 || !Currency.All(char.IsLetter))
            yield return new ValidationResult("Currency must be a three-letter ISO currency code.", [nameof(Currency)]);
        else if (!new[] { "GBP", "USD", "EUR" }.Contains(Currency.ToUpperInvariant()))
            yield return new ValidationResult("Currency must be one of GBP, USD or EUR.", [nameof(Currency)]);

        if (Amount < 1)
            yield return new ValidationResult("Amount must be a positive integer.", [nameof(Amount)]);

        var cvv = EffectiveCvv;
        if (cvv.Length is < 3 or > 4 || !cvv.All(char.IsDigit))
            yield return new ValidationResult("CVV must contain 3-4 numeric characters.", [nameof(Cvv)]);
    }
}