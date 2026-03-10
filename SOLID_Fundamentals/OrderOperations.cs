namespace SOLID_Fundamentals
{
    public interface IOrderBaseOperations
    {
        void CreateOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int orderId);
    }

    public interface IPaymentOperations { void ProcessPayment(Order order); }
    public interface IShippingOperations { void ShipOrder(Order order); }
    public interface IAdminOperations
    {
        void BackupDatabase();
        void GenerateReport(DateTime from, DateTime to);
    }

    public class OrderManager : IOrderBaseOperations, IPaymentOperations, IShippingOperations, IAdminOperations
    {
        public void CreateOrder(Order order) => Console.WriteLine("Заказ создан");
        public void UpdateOrder(Order order) => Console.WriteLine("Заказ обновлен");
        public void DeleteOrder(int orderId) => Console.WriteLine("Заказ удален");
        public void ProcessPayment(Order order) => Console.WriteLine("Оплата проведена");
        public void ShipOrder(Order order) => Console.WriteLine("Заказ отправлен");
        public void BackupDatabase() => Console.WriteLine("Бэкап БД сделан");
        public void GenerateReport(DateTime f, DateTime t) => Console.WriteLine("Отчет готов");
    }

    public class CustomerPortal : IOrderBaseOperations
    {
        public void CreateOrder(Order order) => Console.WriteLine("Клиент создал заказ");
        public void UpdateOrder(Order order) => Console.WriteLine("Клиент обновил заказ");
        public void DeleteOrder(int orderId) => Console.WriteLine("Клиент удалил заказ");
    }
}