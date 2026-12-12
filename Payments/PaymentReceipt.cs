namespace Module1.PaymentProcessing.Payments;

/// <summary>A receipt returned after a successful payment.</summary>
public record PaymentReceipt(string Method, decimal Amount, string Reference);
