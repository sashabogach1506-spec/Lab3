namespace Lab3;

public record CatalogItem(string Name, string Category, decimal Price, int Popularity);

public interface CatalogIterator
{
    bool HasNext();
    CatalogItem Next();
    IReadOnlyList<CatalogItem> Next(int count);    // взять до count товаров и сдвинуться
    IReadOnlyList<CatalogItem> GetNext(int count); // посмотреть, не сдвигаясь
    void Reset();
}

public abstract class ListIterator(IEnumerable<CatalogItem> ordered) : CatalogIterator
{
    private readonly CatalogItem[] _items = ordered.ToArray();
    private int _position;

    public bool HasNext() => _position < _items.Length;

    public CatalogItem Next() =>
        HasNext() ? _items[_position++] : throw new InvalidOperationException("Товаров больше нет");

    public IReadOnlyList<CatalogItem> Next(int count)
    {
        var result = GetNext(count);
        _position += result.Count;
        return result;
    }

    public IReadOnlyList<CatalogItem> GetNext(int count) =>
        _items.Skip(_position).Take(Math.Max(0, count)).ToArray();

    public void Reset() => _position = 0;
}

public class CategoryIterator(IEnumerable<CatalogItem> items)
    : ListIterator(items.OrderBy(i => i.Category).ThenBy(i => i.Name));
public class PriceIterator(IEnumerable<CatalogItem> items) : ListIterator(items.OrderBy(i => i.Price));
public class PopularityIterator(IEnumerable<CatalogItem> items)
    : ListIterator(items.OrderByDescending(i => i.Popularity));

public class Catalog
{
    private readonly List<CatalogItem> _items = new();
    public void Add(CatalogItem item) => _items.Add(item);

    // Итератор получает снимок подходящих товаров на момент создания
    public CatalogIterator CreateIterator(
        Func<IEnumerable<CatalogItem>, CatalogIterator> factory, Func<CatalogItem, bool>? filter = null) =>
        factory(_items.Where(filter ?? (_ => true)));
}

public static class IteratorDemo
{
    public static void Run()
    {
        var catalog = new Catalog();
        catalog.Add(new("Телефон", "Электроника", 30000, 95));
        catalog.Add(new("Роман", "Книги", 600, 70));
        catalog.Add(new("Наушники", "Электроника", 5000, 80));

        Show("По категориям", catalog.CreateIterator(x => new CategoryIterator(x)));
        Show("По цене", catalog.CreateIterator(x => new PriceIterator(x)));
        Show("По популярности", catalog.CreateIterator(x => new PopularityIterator(x)));
        Show("Дешевле 100 руб.", catalog.CreateIterator(x => new PriceIterator(x), i => i.Price < 100));

        var it = catalog.CreateIterator(x => new PriceIterator(x));
        Console.WriteLine($"GetNext(2): {it.GetNext(2).Count}, Next(2): {it.Next(2).Count}, затем Next(5): {it.Next(5).Count}");
    }

    private static void Show(string title, CatalogIterator it)
    {
        Console.WriteLine(title + ":");
        if (!it.HasNext()) Console.WriteLine("  Подходящих товаров нет");
        while (it.HasNext())
        {
            var i = it.Next();
            Console.WriteLine($"  {i.Category}: {i.Name}, {i.Price} руб.");
        }
    }
}
