namespace Snake {
    internal static class InputReader {
        public static Vector2 GetMovementInput() {
            ConsoleKey k = Console.ReadKey().Key;

            return k switch {
                ConsoleKey.UpArrow or ConsoleKey.W => Vector2.Up,
                ConsoleKey.DownArrow or ConsoleKey.S => Vector2.Down,
                ConsoleKey.RightArrow or ConsoleKey.D => Vector2.Right,
                ConsoleKey.LeftArrow or ConsoleKey.A => Vector2.Left,
                _ => Vector2.Zero
            };

            // switch classico senza assegnazione
            /* switch (k) {
                 case ConsoleKey.UpArrow:
                 case ConsoleKey.W:
                     return Vector2.Up;
                 case ConsoleKey.DownArrow:
                 case ConsoleKey.S:
                     return Vector2.Down;
                 case ConsoleKey.RightArrow:
                 case ConsoleKey.D:
                     return Vector2.Right;
                 case ConsoleKey.LeftArrow:
                 case ConsoleKey.A:
                     return Vector2.Left;
                 default:
                     return Vector2.Zero;
             }*/
        }
    }
}