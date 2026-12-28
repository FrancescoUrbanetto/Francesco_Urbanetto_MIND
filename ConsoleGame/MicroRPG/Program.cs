namespace MicroRPFG;

class Program {
    static void Main(string[] args) {
        Grid grid = new Grid();
        while (true) {
            Console.Clear();
            grid.UpdateFrame();

            ConsoleKey key = Console.ReadKey(true).Key;

            if (EsterEgg.CheckKonamiCode(key)) {
                Console.Clear();
                Utility.WriteColor("""
                                             pat pat...
                                   _________
                                            \______
                                   ______    ______)
                                         \___)___)  ♥
                                         /\___/\
                                        ( -   - )   Prrrr...
                                        (=  ω  =)
                                        /       \    ╭─╮
                                       (  |   |  )___╯ │
                                        \_(_) (_)/_____╯

                                   Hai fatto felice un gatto!

                                   """, ConsoleColor.Cyan);
                Console.WriteLine("  Premi un tasto per tornare alla mappa.");
                Console.ReadKey(true);
                continue;
            }

            switch (key) {
                case ConsoleKey.F or ConsoleKey.E:
                    grid.Interact();
                    break;

                default:
                    Direction direction = GetDirection(key);
                    if (direction == Direction.None) continue;
                    grid.MovePlayer(direction);
                    break;
            }
        }
    }

    static Direction GetDirection(ConsoleKey key) {
        return key switch {
            ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
            ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
            ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
            ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
            _ => Direction.None
        };
    }
}