namespace SOLID_Fundamentals
{
    public class OrderProcessor
    {
        private readonly List<Order> _orders = new();
        private readonly INotificationService _notifier;
        private readonly IPaymentService _payment;

        public OrderProcessor(INotificationService notifier, IPaymentService payment)
        {
            _notifier = notifier;
            _payment = payment;
        }

        public void AddOrder(Order order) => _orders.Add(order);

        public void ProcessOrder(int orderId)
        {
            var order = _orders.FirstOrDefault(o => o.Id == orderId);
            if (order == null) return;

            _payment.Process(order.PaymentMethod, order.TotalAmount);
            _notifier.SendEmail(order.CustomerEmail, "Заказ обработан");
            Console.WriteLine($"Заказ {orderId} успешно завершен");
        }
    }
}