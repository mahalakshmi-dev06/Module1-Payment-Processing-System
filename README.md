# Module 1 — Payment Processing System

A console app that pays an order with three payment types, written to show the four pillars
of object-oriented programming in C#.

**Built by [Mahalakshmi D](https://github.com/mahalakshmi-dev06)**

[![CI](https://github.com/mahalakshmi-dev06/Module1-Payment-Processing-System/actions/workflows/ci.yml/badge.svg)](https://github.com/mahalakshmi-dev06/Module1-Payment-Processing-System/actions/workflows/ci.yml)

## Concepts

| Concept | Where |
| --- | --- |
| **Abstraction** | `Payment` exposes `Pay()` and hides `Process()` |
| **Inheritance** | `CardPayment`, `UpiPayment` and `WalletPayment` derive from `Payment` |
| **Polymorphism** | One loop calls `Pay()` on every payment type in the array |
| **Encapsulation** | `WalletPayment.Balance` has a private setter; only `TopUp()`/`Process()` change it |

## Payments

- **Card** — accepts 13–19 digits and validates the number with the Luhn checksum.
- **UPI** — requires a `name@bank` id.
- **Wallet** — keeps an owner and balance, rejects payments above the balance, and records the remaining balance.

Every payment returns a `PaymentReceipt` (method, amount, reference).

## Run

```bash
dotnet run
```

## Sample output

```
=== Payment Processing System ===

Credit Card  ₹ 1,500.00  ->  card ending 1111
UPI          ₹ 1,500.00  ->  paid to demo@okhdfcbank
Wallet       ₹ 1,500.00  ->  wallet balance left ₹ 3,500.00

--- edge cases ---
Credit Card      ₹ 0.00  ->  rejected: Amount must be greater than zero. (Parameter 'amount')
Wallet       ₹ 4,000.00  ->  rejected: Insufficient balance: ₹ 3,500.00 available, ₹ 4,000.00 requested.
Wallet         ₹ 500.00  ->  wallet balance left ₹ 3,000.00

Mahalakshmi D's wallet balance: ₹ 3,000.00
```

## Project structure

```
Program.cs                 # demo runner
Payments/Payment.cs        # abstract base class
Payments/CardPayment.cs    # Luhn-checked card payment
Payments/UpiPayment.cs     # UPI id validation
Payments/WalletPayment.cs  # encapsulated wallet
Payments/PaymentReceipt.cs # result record
```

Part of the C# module series: [1](https://github.com/mahalakshmi-dev06/Module1-Payment-Processing-System) ·
[2](https://github.com/mahalakshmi-dev06/Module2-Sales-Analytics) ·
[5](https://github.com/mahalakshmi-dev06/Module5-Customer-Order-Tracking) ·
[6](https://github.com/mahalakshmi-dev06/Module6-Student-Directory-API) ·
[8](https://github.com/mahalakshmi-dev06/Module8-Unit-Testing) ·
[9](https://github.com/mahalakshmi-dev06/Module9-Structured-Logging)
