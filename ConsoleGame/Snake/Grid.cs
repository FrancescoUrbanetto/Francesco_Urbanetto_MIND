namespace Snake;

public class Grid {
    int width, height = 10;
    char[,] grid;

    public Grid() {
        grid = new char[width, height];
    }

    public Grid(int width, int height) {
        this.width = width;
        this.height = height;
        grid = new char[width, height];
    }

    public void DrawGrid(SnakeCharacter snake) {
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {
                if (i == snake.posY && j == snake.posX) Console.Write(" o");
                Console.Write(" · ");
            }

            Console.WriteLine("");
        }
    }
}