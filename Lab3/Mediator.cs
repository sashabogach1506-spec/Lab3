namespace Lab3;

public enum OrderEvent { Placed, Approved, Shipped, OutOfStock }
public record Message(OrderEvent Event, int OrderId);

public abstract class Mediator
{
    public abstract bool Notify(Component sender, Message message);
}

public abstract class Component(string role)
{
    private Mediator? _mediator;
    public string Role => role;
    public void SetMediator(Mediator mediator) => _mediator = mediator;
    public bool Send(Message message) => _mediator?.Notify(this, message) ?? false;
    public virtual void Receive(Message message) =>
        Console.WriteLine($"  {role} получил: {message.Event}, заказ №{message.OrderId}");
}

public class Client() : Component("Клиент");

public class Manager() : Component("Менеджер")
{
    public override void Receive(Message m)
    {
        base.Receive(m);
        if (m.Event == OrderEvent.Placed) Send(m with { Event = OrderEvent.Approved });
    }
}

public class Warehouse(int stock) : Component("Склад")
{
    public override void Receive(Message m)
    {
        base.Receive(m);
        if (m.Event != OrderEvent.Approved) return;
        Send(m with { Event = stock > 0 ? OrderEvent.Shipped : OrderEvent.OutOfStock });
        if (stock > 0) stock--;
    }
}

public class OrderMediator : Mediator
{
    private readonly Client _client;
    private readonly Manager _manager;
    private readonly Warehouse _warehouse;
    private readonly Dictionary<int, OrderEvent> _orders = new();

    public OrderMediator(Client client, Manager manager, Warehouse warehouse)
    {
        (_client, _manager, _warehouse) = (client, manager, warehouse);
        client.SetMediator(this);
        manager.SetMediator(this);
        warehouse.SetMediator(this);
    }

    public override bool Notify(Component sender, Message m)
    {
        bool exists = _orders.TryGetValue(m.OrderId, out var last);
        // Проверяются отправитель, номер заказа и порядок этапов
        Component? target = m.Event switch
        {
            OrderEvent.Placed when sender == _client && !exists && m.OrderId > 0 => _manager,
            OrderEvent.Approved when sender == _manager && exists && last == OrderEvent.Placed => _warehouse,
            OrderEvent.Shipped or OrderEvent.OutOfStock
                when sender == _warehouse && exists && last == OrderEvent.Approved => _client,
            _ => null
        };
        if (target == null)
        {
            Console.WriteLine($"  Отклонено: {sender.Role} -> {m.Event}, заказ №{m.OrderId}");
            return false;
        }
        _orders[m.OrderId] = m.Event;
        target.Receive(m);
        return true;
    }
}

public static class MediatorDemo
{
    public static void Run()
    {
        var client = new Client();
        _ = new OrderMediator(client, new Manager(), new Warehouse(1));
        client.Send(new(OrderEvent.Placed, 1));
        client.Send(new(OrderEvent.Placed, 2));   // товара уже нет
        client.Send(new(OrderEvent.Shipped, 1));  // клиент не может отгружать
    }
}
