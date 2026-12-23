namespace Lab3;

public abstract class PaymentStrategy
{
    public abstract string Title { get; }
    public abstract bool ProcessPayment(decimal amount);

    protected bool Report(string text)
    {
        Console.WriteLine(text);
        return true;
    }
}

public class CreditCardPayment : PaymentStrategy
{
    public override string Title => "Кредитная карта (безналичный расчёт)";
    public override bool ProcessPayment(decimal amount) => Report($"С карты списано {amount} руб.");
}

public class PayPalPayment : PaymentStrategy
{
    public override string Title => "PayPal";
    public override bool ProcessPayment(decimal amount) => Report($"Оплачено через PayPal: {amount} руб.");
}

public class CashOnDeliveryPayment : PaymentStrategy
{
    public override string Title => "Наличные при получении";
    public override bool ProcessPayment(decimal amount) => Report($"Курьер примет наличные: {amount} руб.");
}

public class TransferOnDeliveryPayment : PaymentStrategy
{
    public override string Title => "Перевод при получении";
    public override bool ProcessPayment(decimal amount) => Report($"Ожидается перевод при получении: {amount} руб.");
}

public interface ISberbankApi { bool Pay(decimal amount); }

// Заглушка: настоящий API Сбербанка требует договора и ключей доступа
public class SberbankApiStub : ISberbankApi
{
    public bool Pay(decimal amount) => amount > 0;
}

public class SberbankOnlinePayment : PaymentStrategy
{
    private readonly ISberbankApi _api = new SberbankApiStub();
    public override string Title => "Сбербанк Онлайн";
    public override bool ProcessPayment(decimal amount) =>
        _api.Pay(amount) && Report($"Сбербанк API: платёж {amount} руб. подтверждён");
}

public class PaymentOrder(decimal amount, PaymentStrategy strategy)
{
    public PaymentStrategy Strategy { get; set; } = strategy; // можно менять на лету

    public bool Pay()
    {
        if (amount <= 0) { Console.WriteLine("Неверная сумма"); return false; }
        return Strategy.ProcessPayment(amount);
    }
}

public static class StrategyDemo
{
    public static void Run()
    {
        var methods = typeof(PaymentStrategy).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(PaymentStrategy)) && !t.IsAbstract)
            .Select(t => (PaymentStrategy)Activator.CreateInstance(t)!)
            .OrderBy(s => s.Title).ToList();

        for (int i = 0; i < methods.Count; i++) Console.WriteLine($"{i + 1} - {methods[i].Title}");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= methods.Count)
            new PaymentOrder(1500, methods[n - 1]).Pay();
        else Console.WriteLine("Такого метода нет");
    }
}
