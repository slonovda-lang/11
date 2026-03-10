namespace SOLID_Fundamentals
{
    public abstract class Account
    {
        public decimal Balance { get; protected set; }
        public virtual void Deposit(decimal amount) => Balance += amount;
        public abstract decimal CalculateInterest();
    }

    public interface IWithdrawable
    {
        void Withdraw(decimal amount);
    }

    public class SavingsAccount : Account, IWithdrawable
    {
        public decimal MinimumBalance { get; } = 100m;
        public void Withdraw(decimal amount)
        {
            if (Balance - amount < MinimumBalance)
                throw new InvalidOperationException("Недостаточно средств (лимит остатка)");
            Balance -= amount;
        }
        public override decimal CalculateInterest() => Balance * 0.01m;
    }

    public class CheckingAccount : Account, IWithdrawable
    {
        public decimal OverdraftLimit { get; } = 500m;
        public void Withdraw(decimal amount)
        {
            if (Balance - amount < -OverdraftLimit)
                throw new InvalidOperationException("Превышен лимит овердрафта");
            Balance -= amount;
        }
        public override decimal CalculateInterest() => Balance * 0.01m;
    }

    public class FixedDepositAccount : Account
    {
        public DateTime MaturityDate { get; init; }
        public override decimal CalculateInterest() => Balance * 0.05m;
    }
}