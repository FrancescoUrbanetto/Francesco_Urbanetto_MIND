namespace Snake {
    internal class Program {
        static void Main(string[] args) {
            const int gridSize = 11;
            const int startingPieces = 3;

            Grid grid = new Grid(gridSize, gridSize);

            SnakeHead snake = new() { Position = new(gridSize / 2, gridSize / 2) };

            Apple apple = new Apple() { Position = grid.FindCellForApple(snake) };

            for (int i = 0; i < startingPieces - 1; i++)
                snake.SpawnSnakeTailPiece();


            while (true) {
                Console.Clear();
                Console.WriteLine("~ ~ ~ SNAKE ~ ~ ~\n");
                grid.DrawGrid(snake, apple);

                // InputReader.GetMovementInput(out int moveX, out int moveY); // parametri out dichiarati all'interno del metodo.
                Vector2 input = InputReader.GetMovementInput();

                Vector2 newPosition = snake.Position + input;

                grid.ClampCoordinates(ref newPosition);

                snake.Move(newPosition);

                if (snake.HasPieceOnCell(newPosition)) break;
                
                if (newPosition == apple.Position) {
                    snake.SpawnSnakeTailPiece();
                    apple.Position = grid.FindCellForApple(snake);
                }
            }
            
            Console.WriteLine("~ ~ ~ GAME OVER ~ ~ ~\n");

        }
    }
}