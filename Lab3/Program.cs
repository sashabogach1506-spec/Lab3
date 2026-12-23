/*
 КАК ДОБАВИТЬ НОВЫЙ МЕТОД ОПЛАТЫ (например, криптовалюту):
 1. Добавьте в проект новый файл CryptoPayment.cs (namespace Lab3).
 2. Объявите класс: public class CryptoPayment : PaymentStrategy
 3. Переопределите свойство Title (название в меню):
        public override string Title => "Криптовалюта";
 4. Переопределите ProcessPayment(decimal amount): выполните оплату
    (вызовите API кошелька) и верните true при успехе.
 5. Оставьте конструктор без параметров.
 6. Соберите и запустите проект: новый метод появится в меню сам,
    так как стратегии находятся через рефлексию. Существующий код не меняется.
*/
using System.Text;
using Lab3;

Console.OutputEncoding = Encoding.UTF8;
(string Name, Action Run)[] demos =
{
    ("Strategy", StrategyDemo.Run), ("Observer", ObserverDemo.Run), ("Command", CommandDemo.Run),
    ("Template Method", TemplateDemo.Run), ("Iterator", IteratorDemo.Run), ("State", StateDemo.Run),
    ("Memento", MementoDemo.Run), ("Visitor", VisitorDemo.Run), ("Mediator", MediatorDemo.Run),
    ("Chain of Responsibility", ChainDemo.Run)
};

while (true)
{
    Console.WriteLine();
    for (int i = 0; i < demos.Length; i++) Console.WriteLine($"{i + 1} - {demos[i].Name}");
    Console.WriteLine("0 - Выход");
    var line = Console.ReadLine();
    if (line is null or "0") return;
    if (int.TryParse(line, out int n) && n >= 1 && n <= demos.Length) demos[n - 1].Run();
}
