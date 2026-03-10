using SOLID_Fundamentals;

var notification = new EmailNotificationService();

var payment = new OrderManager();

var order = new Order { Id = 1, TotalAmount = 100, CustomerEmail = "test@mail.com" };

var calculator = new DiscountCalculator();
var discount = calculator.Calculate(1000, new PremiumDiscount());

Console.WriteLine($"Скидка рассчитана: {discount}");

IWithdrawable myAcc = new CheckingAccount();
myAcc.Withdraw(50);

Console.WriteLine("Программа SOLID успешно запущена!");
