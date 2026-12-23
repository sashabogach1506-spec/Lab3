namespace Lab3;

public enum DeliveryStatus { Оформлен, ВОбработке, Отправлен, Доставлен, Проверен }

public interface IOrderObserver { void Update(int orderId, DeliveryStatus status); }

public class ClientNotification : IOrderObserver
{
    public void Update(int id, DeliveryStatus s) => Console.WriteLine($"  Клиенту: заказ №{id} - {s.Text()}");
}
public class ManagerNotification : IOrderObserver
{
    public void Update(int id, DeliveryStatus s) => Console.WriteLine($"  Менеджеру: заказ №{id} - {s.Text()}");
}
public class AnalyticsSystem : IOrderObserver
{
    public int Events { get; private set; }
    public void Update(int id, DeliveryStatus s) => Console.WriteLine($"  Аналитика: событий {++Events}");
}

public class ObservableOrder(int id)
{
    private readonly List<IOrderObserver> _observers = new();
    public DeliveryStatus? Status { get; private set; }

    public void AddObserver(IOrderObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }

    public void RemoveObserver(IOrderObserver observer) => _observers.Remove(observer);

    public void SetStatus(DeliveryStatus status)
    {
        if (Status == status) return;
        Status = status;
        NotifyObservers();
    }

    public void NotifyObservers()
    {
        if (Status is not { } status) return;
        // Копия списка: наблюдатель может отписаться во время уведомления
        foreach (var observer in _observers.ToArray())
        {
            try { observer.Update(id, status); }
            catch (Exception e) { Console.WriteLine($"  Ошибка наблюдателя: {e.Message}"); }
        }
    }
}

public static class ObserverDemo
{
    public static void Run()
    {
        var order = new ObservableOrder(1);
        var manager = new ManagerNotification();
        order.AddObserver(new ClientNotification());
        order.AddObserver(manager);
        order.AddObserver(new AnalyticsSystem());
        foreach (var status in Enum.GetValues<DeliveryStatus>())
        {
            if (status == DeliveryStatus.Доставлен)
            {
                order.RemoveObserver(manager);
                Console.WriteLine("Менеджер отписался");
            }
            order.SetStatus(status);
        }
    }
}

public static class DeliveryStatusText
{
    public static string Text(this DeliveryStatus status) =>
        status == DeliveryStatus.ВОбработке ? "В обработке" : status.ToString();
}
