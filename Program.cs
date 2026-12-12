using System.Globalization;
using Module1.PaymentProcessing.Payments;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-IN");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-IN");

Console.WriteLine("=== Payment Processing System ===\n");

// One array, three different classes: polymorphism in action.
Payment[] payments =
{
    new CardPayment("4111 1111 1111 1111"),
    new UpiPayment("demo@okhdfcbank"),
    new WalletPayment("Mahalakshmi D", 5_000m)
};

foreach (var payment in payments)
{
    Pay(payment, 1_500m);
}

Console.WriteLine("\n--- edge cases ---");
Pay(payments[0], 0m);        // invalid amount
Pay(payments[2], 4_000m);    // more than the wallet holds
Pay(payments[2], 500m);      // valid wallet payment

var wallet = (WalletPayment)payments[2];
Console.WriteLine($"\n{wallet.Owner}'s wallet balance: {wallet.Balance:C}");

static void Pay(Payment payment, decimal amount)
{
    try
    {
        var receipt = payment.Pay(amount);
        Console.WriteLine($"{payment.Name,-12} {amount,10:C}  ->  {receipt.Reference}");
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        Console.WriteLine($"{payment.Name,-12} {amount,10:C}  ->  rejected: {ex.Message}");
    }
}
