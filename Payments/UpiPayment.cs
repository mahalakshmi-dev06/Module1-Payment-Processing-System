using System.Text.RegularExpressions;

namespace Module1.PaymentProcessing.Payments;

/// <summary>UPI payment: the id must look like name@bank.</summary>
public class UpiPayment : Payment
{
    private static readonly Regex UpiId = new(@"^[a-zA-Z0-9.\-_]{2,}@[a-zA-Z]{2,}$", RegexOptions.Compiled);

    private readonly string _upiId;

    public UpiPayment(string upiId)
    {
        if (!UpiId.IsMatch(upiId.Trim()))
        {
            throw new ArgumentException("UPI id must look like name@bank.", nameof(upiId));
        }

        _upiId = upiId.Trim();
    }

    public override string Name => "UPI";

    protected override PaymentReceipt Process(decimal amount) =>
        new(Name, amount, $"paid to {_upiId}");
}
