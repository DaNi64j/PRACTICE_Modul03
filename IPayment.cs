using System;

public interface IPayment
{
    void ProcessPayment(double amount);
}

public class CreaditCard : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Оплата прошла кредитной картой.");
    }
}

public class PayPalPayment : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Оплата прошла через PayPal.");
    }
}

public class BankTransfer : IPayment
{
    public void ProcessPayment(double amount)
    {
        Console.WriteLine($"Оплата прошла банковским переводом.");
    }
}