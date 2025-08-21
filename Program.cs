using H2OOP;

void SayHello()
{
    Console.WriteLine("Hello world!");
}

void printCompliment()
{
    Console.WriteLine("You rock!");
}

Action sayCompliment = printCompliment;

List<Keybinding> shortcuts = [
    new(ConsoleKey.D1), //Add SayHello
    new(ConsoleKey.D2), //Add sayCompliment function pointer
    new(ConsoleKey.D3) //Add anonymous lambda function pointer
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