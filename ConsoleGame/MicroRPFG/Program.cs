namespace MicroRPFG;

class Program {
    static void Main(string[] args) {
        Grid grid = new Grid();

        while (true) {
            Console.Clear();
            grid.UpdateFrame();

            Direction direction = GetInputKey();
            grid.MovePlayer(direction);
        }
    }

    static Direction GetInputKey() {
        return Console.ReadKey(true).Key switch {
            ConsoleKey.UpArrow or ConsoleKey.W => Direction.Up,
            ConsoleKey.DownArrow or ConsoleKey.S => Direction.Down,
            ConsoleKey.LeftArrow or ConsoleKey.A => Direction.Left,
            ConsoleKey.RightArrow or ConsoleKey.D => Direction.Right,
            _ => Direction.None
        };
    }
}