using H2OOP;

List<Keybinding> shortcuts = [
    new(ConsoleKey.D1),
    new(ConsoleKey.D2),
    new(ConsoleKey.D3)
];

ConsoleKey? key = null;
do
{
    key = Console.ReadKey().Key;
    
    foreach (Keybinding keybinding in shortcuts)
    {
        if (keybinding.Key == key) 
        {
            //keybinding.Action.Invoke();
        }
    }
} while (key != null && key != ConsoleKey.Escape);