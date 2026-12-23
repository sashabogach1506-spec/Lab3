namespace Lab3;

public class Memento
{
    private readonly string[] _items;
    public Memento(IEnumerable<string> items) => _items = items.ToArray(); // копия
    public IReadOnlyList<string> GetState() => Array.AsReadOnly(_items);
}

public class ShoppingCart
{
    private readonly List<string> _items = new();
    public void Add(string item) => _items.Add(item);
    public bool Remove(string item) => _items.Remove(item);
    public Memento Save() => new(_items);

    public void Restore(Memento memento)
    {
        _items.Clear();
        _items.AddRange(memento.GetState());
    }

    public override string ToString() => _items.Count == 0 ? "(пусто)" : string.Join(", ", _items);
}

public class Caretaker(ShoppingCart cart, int limit = 20)
{
    private readonly LinkedList<Memento> _history = new();

    public void Save()
    {
        _history.AddLast(cart.Save());
        if (_history.Count > limit) _history.RemoveFirst();
    }

    public bool Undo()
    {
        if (_history.Last is not { } last) return false;
        cart.Restore(last.Value);
        _history.RemoveLast();
        return true;
    }
}

public static class MementoDemo
{
    public static void Run()
    {
        var cart = new ShoppingCart();
        var caretaker = new Caretaker(cart);
        caretaker.Save(); cart.Add("Телефон");
        caretaker.Save(); cart.Add("Чехол");
        caretaker.Save(); cart.Remove("Телефон");
        Console.WriteLine($"Корзина: {cart}");
        while (caretaker.Undo()) Console.WriteLine($"Отмена: {cart}");
    }
}
