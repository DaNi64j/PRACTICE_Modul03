public interface IDiscountStrategy
{
    double ApplyDiscount(double totalAmount);
}

// Класс для расчета скидки в процентах.
public class PercentageDiscount : IDiscountStrategy
{
    private readonly double _percentage;
    public PercentageDiscount(double percentage) => _percentage = percentage;

    public double ApplyDiscount(double totalAmount)
    {
        return totalAmount * (1 - _percentage / 100);
    }
}

// Класс для расчета фиксированной скидки.
public class FixedAmountDiscount : IDiscountStrategy
{
    private readonly double _amount;
    public FixedAmountDiscount(double amount) => _amount = amount;
    
    public double ApplyDiscount(double totalAmount)
    {
        return totalAmount > _amount ? totalAmount - _amount : 0;
    }
}