namespace Lab3;

// Состояние само возвращает следующее, поэтому извне задать произвольное нельзя
public abstract class OrderState
{
    public abstract string GetStatus();
    public virtual bool CanProcess => true;
    public virtual bool CanCancel => false;

    public virtual OrderState ProcessOrder() =>
        throw new InvalidOperationException($"Из состояния «{GetStatus()}» переход дальше невозможен");

    public virtual OrderState Cancel() => CanCancel
        ? new CancelledState()
        : throw new InvalidOperationException($"Нельзя отменить заказ в состоянии «{GetStatus()}»");
}

public class NewState : OrderState
{
    public override string GetStatus() => "Новый";
    public override bool CanCancel => true;
    public override OrderState ProcessOrder() => new ProcessingState();
}
public class ProcessingState : OrderState
{
    public override string GetStatus() => "В обработке";
    public override bool CanCancel => true;
    public override OrderState ProcessOrder() => new ShippedState();
}
public class ShippedState : OrderState
{
    public override string GetStatus() => "Отправлен";
    public override OrderState ProcessOrder() => new DeliveredState();
}
public class DeliveredState : OrderState
{
    public override string GetStatus() => "Доставлен";
    public override bool CanProcess => false;
}
public class CancelledState : OrderState
{
    public override string GetStatus() => "Отменен";
    public override bool CanProcess => false;
}

public class StatefulOrder
{
    private OrderState _state = new NewState();
    public string Status => _state.GetStatus();
    public bool CanProcess => _state.CanProcess;
    public bool CanCancel => _state.CanCancel;
    public void Process() => _state = _state.ProcessOrder();
    public void Cancel() => _state = _state.Cancel();
}

public static class StateDemo
{
    public static void Run()
    {
        var order = new StatefulOrder();
        Console.WriteLine(order.Status);
        while (order.CanProcess)
        {
            order.Process();
            Console.WriteLine(order.Status);
        }
        try { order.Process(); }
        catch (InvalidOperationException e) { Console.WriteLine(e.Message); }

        var second = new StatefulOrder();
        second.Cancel();
        Console.WriteLine($"Второй заказ: {second.Status}");
    }
}
