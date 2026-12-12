namespace Module1.PaymentProcessing.Payments;

/// <summary>
/// Wallet payment. The balance has a private setter, so only this class can change it.
/// </summary>
public class WalletPayment : Payment
{
    public WalletPayment(string owner, decimal balance)
    {
        if (balance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(balance), "Opening balance cannot be negative.");
        }

        Owner = owner;
        Balance = balance;
    }

    public string Owner { get; }

    public decimal Balance { get; private set; }

    public override string Name => "Wallet";

    public void TopUp(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Top-up must be greater than zero.");
        }

        Balance += amount;
    }

    protected override PaymentReceipt Process(decimal amount)
    {
        if (Balance < amount)
        {
            throw new InvalidOperationException(
                $"Insufficient balance: {Balance:C} available, {amount:C} requested.");
        }

        Balance -= amount;

        return new PaymentReceipt(Name, amount, $"wallet balance left {Balance:C}");
    }
}
