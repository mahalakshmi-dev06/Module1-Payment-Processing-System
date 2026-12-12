using System.Text.RegularExpressions;

namespace Module1.PaymentProcessing.Payments;

/// <summary>Card payment: validates the number with the Luhn checksum.</summary>
public class CardPayment : Payment
{
    private readonly string _last4;

    public CardPayment(string cardNumber)
    {
        var digits = Regex.Replace(cardNumber, @"[\s-]", string.Empty);

        if (!Regex.IsMatch(digits, @"^\d{13,19}$") || !PassesLuhn(digits))
        {
            throw new ArgumentException("Card number must be 13-19 digits and pass the Luhn check.", nameof(cardNumber));
        }

        _last4 = digits[^4..];
    }

    public override string Name => "Credit Card";

    protected override PaymentReceipt Process(decimal amount) =>
        new(Name, amount, $"card ending {_last4}");

    private static bool PassesLuhn(string digits)
    {
        var sum = 0;
        var doubleIt = false;

        for (var i = digits.Length - 1; i >= 0; i--)
        {
            var value = digits[i] - '0';

            if (doubleIt)
            {
                value *= 2;
                if (value > 9)
                {
                    value -= 9;
                }
            }

            sum += value;
            doubleIt = !doubleIt;
        }

        return sum % 10 == 0;
    }
}
