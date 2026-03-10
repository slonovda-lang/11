namespace SOLID_Fundamentals
{
    public interface INotificationService
    {
        void SendEmail(string to, string message);
        void SendSms(string phone, string message);
    }

    public interface IPaymentService
    {
        void Process(string method, decimal amount);
    }

    public class EmailNotificationService : INotificationService
    {
        public void SendEmail(string to, string msg) => Console.WriteLine($"Email на {to}: {msg}");
        public void SendSms(string p, string msg) => Console.WriteLine($"SMS на {p}: {msg}");
    }

    public class OrderService
    {
        private readonly INotificationService _notification;

        public OrderService(INotificationService notification)
        {
            _notification = notification;
        }

        public void PlaceOrder(Order order)
        {
            _notification.SendEmail(order.CustomerEmail, "Подтверждение заказа");
        }
    }
}