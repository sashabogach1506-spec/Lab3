namespace Lab3;

public abstract class Visitor
{
    public abstract void VisitProduct(Product product);
    public abstract void VisitBox(Box box);
    public abstract void VisitDiscount(Discount discount);
    public abstract void VisitTax(Tax tax);
}

public interface IElement { void Accept(Visitor visitor); }

public record Product(string Name, decimal Price, decimal WeightKg) : IElement
{
    public void Accept(Visitor v) => v.VisitProduct(this);
}

public record Box(decimal PackagingPrice, params IElement[] Items) : IElement
{
    public void Accept(Visitor v)
    {
        v.VisitBox(this);
        foreach (var item in Items) item.Accept(v);
    }
}

public record Discount(decimal Amount) : IElement
{
    public void Accept(Visitor v) => v.VisitDiscount(this);
}

// Дополнительный фиксированный сбор
public record Tax(decimal Amount) : IElement
{
    public void Accept(Visitor v) => v.VisitTax(this);
}

public class DeliveryCostCalculator : Visitor
{
    private decimal _cost = 200; // базовый тариф
    public decimal Total => _cost;
    public override void VisitProduct(Product p) => _cost += p.WeightKg * 50;
    public override void VisitBox(Box b) => _cost += 30;
    public override void VisitDiscount(Discount d) { } // на доставку не влияет
    public override void VisitTax(Tax t) { }
}

public class TaxCalculator(decimal rate = 0.22m) : Visitor
{
    private decimal _base, _discounts, _fees;
    // Считается после обхода, поэтому порядок элементов не важен
    public decimal Total => Math.Round(Math.Max(0, _base - _discounts) * rate + _fees, 2);
    public override void VisitProduct(Product p) => _base += p.Price;
    public override void VisitBox(Box b) => _base += b.PackagingPrice;
    public override void VisitDiscount(Discount d) => _discounts += d.Amount;
    public override void VisitTax(Tax t) => _fees += t.Amount;
}

public static class VisitorDemo
{
    public static void Run()
    {
        var order = new Box(50,
            new Product("Клавиатура", 2000, 1),
            new Box(20, new Product("Мышь", 900, 0.2m)),
            new Discount(300),
            new Tax(15));
        var delivery = new DeliveryCostCalculator();
        var tax = new TaxCalculator();
        order.Accept(delivery);
        order.Accept(tax);
        Console.WriteLine($"Доставка: {delivery.Total} руб.");
        Console.WriteLine($"Налоги и сборы: {tax.Total} руб.");
    }
}
