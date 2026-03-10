namespace SOLID_Fundamentals
{
    public interface IDiscountStrategy
    {
        decimal Apply(decimal amount);
    }

    public class RegularDiscount : IDiscountStrategy { public decimal Apply(decimal a) => a * 0.05m; }
    public class PremiumDiscount : IDiscountStrategy { public decimal Apply(decimal a) => a * 0.10m; }
    public class VIPDiscount : IDiscountStrategy { public decimal Apply(decimal a) => a * 0.15m; }

    public class DiscountCalculator
    {
        public decimal Calculate(decimal amount, IDiscountStrategy strategy)
            => strategy?.Apply(amount) ?? 0;
    }
}