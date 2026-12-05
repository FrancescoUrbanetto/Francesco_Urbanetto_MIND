namespace Snake;

class Program {
    static void Main(string[] args) {
        Console.WriteLine("~ ~ ~ SNAKE ~ ~ ~");
        const int gridSize = 11;

        Grid grid = new Grid(gridSize, gridSize);

        SnakeCharacter snake = new SnakeCharacter();
        snake.posX = gridSize / 2;
        snake.posY = gridSize / 2;

        grid.DrawGrid(snake);
    }
}