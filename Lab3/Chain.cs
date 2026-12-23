namespace Lab3;

public record ReturnRequest(decimal Amount, int DaysSincePurchase, bool Defective);

public abstract class Handler
{
    private Handler? _next;
    public Handler SetNext(Handler next) => _next = next;

    public string HandleRequest(ReturnRequest r)
    {
        if (r.Amount <= 0 || r.DaysSincePurchase < 0) return "Отклонено: некорректные данные";
        if (CanHandle(r)) return $"Возврат обработал: {Name}";
        // Конец цепочки: запрос не теряется, а получает явный ответ
        return _next?.HandleRequest(r) ?? "Не обработан: передан в очередь ручной проверки";
    }

    protected abstract string Name { get; }
    protected abstract bool CanHandle(ReturnRequest r);
}

public class ManagerHandler : Handler
{
    protected override string Name => "менеджер";
    protected override bool CanHandle(ReturnRequest r) => r.Amount <= 5000 && r.DaysSincePurchase <= 14;
}
public class SupervisorHandler : Handler
{
    protected override string Name => "руководитель";
    protected override bool CanHandle(ReturnRequest r) => r.Amount <= 50000 && r.DaysSincePurchase <= 30;
}
public class SupportHandler : Handler
{
    protected override string Name => "служба поддержки";
    protected override bool CanHandle(ReturnRequest r) => r.Defective && r.DaysSincePurchase <= 365;
}

public static class ChainDemo
{
    public static void Run()
    {
        var chain = new ManagerHandler();
        chain.SetNext(new SupervisorHandler()).SetNext(new SupportHandler());
        ReturnRequest[] requests =
            { new(1000, 5, false), new(20000, 20, false), new(90000, 100, true), new(90000, 100, false) };
        foreach (var r in requests)
            Console.WriteLine($"{r.Amount} руб., дней {r.DaysSincePurchase}, брак: {(r.Defective ? "да" : "нет")} => {chain.HandleRequest(r)}");
    }
}
