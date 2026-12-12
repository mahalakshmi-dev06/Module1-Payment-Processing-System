namespace Module1.PaymentProcessing.Payments;

/// <summary>
/// Base class for every payment type.
/// The shared validation lives here; each child supplies its own <see cref="Process"/>.
/// </summary>
public abstract class Payment
{
    public abstract string Name { get; }

    public PaymentReceipt Pay(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        }

        return Process(amount);
    }

    protected abstract PaymentReceipt Process(decimal amount);
}
