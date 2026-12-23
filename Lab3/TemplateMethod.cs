namespace Lab3;

public abstract class OrderProcessing
{
    // Шаблонный метод: порядок шагов не переопределяется
    public void ProcessOrder(string product)
    {
        SelectProduct(product);
        Checkout();
        Pay();
        Deliver();
    }

    protected virtual void SelectProduct(string product) => Console.WriteLine($"  Выбран товар: {product}");
    protected virtual void Checkout() => Console.WriteLine("  Заказ оформлен");
    protected virtual void Pay() => Console.WriteLine("  Оплата при получении");
    protected abstract void Deliver();
}

public class StandardOrderProcessing : OrderProcessing
{
    protected override void Deliver() => Console.WriteLine("  Обычная доставка: 5-7 дней");
}

public class ExpressOrderProcessing : OrderProcessing
{
    protected override void Deliver() => Console.WriteLine("  Экспресс-доставка: 1-2 дня");
}

// Расширение: новый тип заказа без изменения базового алгоритма
public class PrepaidOrderProcessing : StandardOrderProcessing
{
    protected override void Pay() => Console.WriteLine("  Предоплата 100% получена до отправки");
}

public class Order(string product, OrderProcessing processing)
{
    public void Process() => processing.ProcessOrder(product);
}

public static class TemplateDemo
{
    public static void Run()
    {
        foreach (OrderProcessing p in new OrderProcessing[]
                 { new StandardOrderProcessing(), new ExpressOrderProcessing(), new PrepaidOrderProcessing() })
        {
            Console.WriteLine(p.GetType().Name);
            new Order("Ноутбук", p).Process();
        }
    }
}
