using System;

public interface INotification
{
    void SendNotification(string message);
}

// Уведомление по Email
public class EmailNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Уведомление по Email: {message}");
    }
}

// Уведомление по SMS
public class SmsNotification : INotification
{
    public void SendNotification(string message)
    {
        Console.WriteLine($"Уведомление по SMS: {message}");
    }
}