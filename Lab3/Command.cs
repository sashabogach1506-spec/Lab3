namespace Lab3;

public class Lift
{
    public const int TopFloor = 5;
    public int Floor { get; private set; } = 1;
    public bool DoorOpen { get; private set; }

    public bool Move(int delta)
    {
        int target = Floor + delta;
        if (DoorOpen || target < 1 || target > TopFloor) return false;
        Floor = target;
        return true;
    }

    public bool SetDoor(bool open)
    {
        if (DoorOpen == open) return false;
        DoorOpen = open;
        return true;
    }

    public override string ToString() => $"этаж {Floor}, двери {(DoorOpen ? "открыты" : "закрыты")}";
}

public abstract class Command(Lift lift)
{
    protected Lift Lift => lift;
    public abstract bool Execute(); // false - команда невыполнима
    public abstract bool Undo();
}

public class MoveUpCommand(Lift lift) : Command(lift)
{
    public override bool Execute() => Lift.Move(1);
    public override bool Undo() => Lift.Move(-1);
}
public class MoveDownCommand(Lift lift) : Command(lift)
{
    public override bool Execute() => Lift.Move(-1);
    public override bool Undo() => Lift.Move(1);
}
public class OpenDoorCommand(Lift lift) : Command(lift)
{
    public override bool Execute() => Lift.SetDoor(true);
    public override bool Undo() => Lift.SetDoor(false);
}
public class CloseDoorCommand(Lift lift) : Command(lift)
{
    public override bool Execute() => Lift.SetDoor(false);
    public override bool Undo() => Lift.SetDoor(true);
}

public class CommandHistory
{
    private const int Limit = 100;
    private readonly List<Command> _commands = new();
    public int Count => _commands.Count;

    public void SaveCommand(Command command)
    {
        if (_commands.Count == Limit) _commands.RemoveAt(0);
        _commands.Add(command);
    }

    public Command? GetCommand(int index) => index >= 0 && index < Count ? _commands[index] : null;
    public void RemoveLast() { if (Count > 0) _commands.RemoveAt(Count - 1); }
    public void ClearHistory() => _commands.Clear();
}

public class LiftControl
{
    public CommandHistory History { get; } = new();

    public bool Submit(Command command)
    {
        if (!command.Execute()) return false;
        History.SaveCommand(command);
        return true;
    }

    // Отмена идёт строго в обратном порядке; возвращает число отменённых команд
    public int Undo(int count = 1)
    {
        int done = 0;
        while (done < count && History.GetCommand(History.Count - 1) is { } last && last.Undo())
        {
            History.RemoveLast();
            done++;
        }
        return done;
    }
}

public static class CommandDemo
{
    public static void Run()
    {
        var lift = new Lift();
        var control = new LiftControl();
        Console.WriteLine("u - вверх, d - вниз, o - открыть, c - закрыть, z N - отменить N, h - история, x - очистить, q - назад");
        while (true)
        {
            Console.WriteLine($"Лифт: {lift}");
            var parts = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts is null || parts is ["q", ..]) return;
            if (parts.Length == 0) continue;

            Command? command = parts[0] switch
            {
                "u" => new MoveUpCommand(lift),
                "d" => new MoveDownCommand(lift),
                "o" => new OpenDoorCommand(lift),
                "c" => new CloseDoorCommand(lift),
                _ => null
            };

            if (command != null)
            {
                if (!control.Submit(command)) Console.WriteLine("Команда сейчас невыполнима");
            }
            else if (parts[0] == "z")
            {
                int n = parts.Length > 1 && int.TryParse(parts[1], out int k) && k > 0 ? k : 1;
                Console.WriteLine($"Отменено команд: {control.Undo(n)}");
            }
            else if (parts[0] == "h")
                for (int i = 0; i < control.History.Count; i++)
                    Console.WriteLine($"{i}: {control.History.GetCommand(i)!.GetType().Name}");
            else if (parts[0] == "x") control.History.ClearHistory();
            else Console.WriteLine("Неизвестная команда");
        }
    }
}
