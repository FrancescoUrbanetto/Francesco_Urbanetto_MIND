namespace Snake {
    internal class Grid {
        private int width = 10;
        private int height = 10;

        public int Width => width;
        public int Height => height;

        public Grid(int width, int height) {
            this.width = width;
            this.height = height;
        }

        public void ClampCoordinates(ref Vector2 coords) {
            if (coords.x < 0) coords.x = 0;
            if (coords.x >= width) coords.x = width - 1;
            if (coords.y < 0) coords.y = 0;
            if (coords.y >= height) coords.y = height - 1;
        }

        public void DrawGrid(SnakeHead snake, Apple apple) {
            for (int y = height - 1; y >= 0; y--) {
                for (int x = 0; x < width; x++) {
                    //bool pieceFound = false;
                    //SnakePiece piece = snake;
                    //while (piece.NextTailPiece != null)
                    //{
                    //    if (y == piece.PositionY && x == piece.PositionX)
                    //    {
                    //        Console.Write(" o");
                    //        pieceFound = true;
                    //        break;
                    //    }
                    //    piece = piece.NextTailPiece;
                    //}

                    if (!snake.TryDrawPiece(new Vector2(x, y))) {
                        Vector2 cell = new(x, y);
                        if (apple.Position == cell) apple.DrawApple();
                        else Console.Write((" ."));
                        
                        Console.Write(" ·");
                    }
                }

                Console.WriteLine();
            }
        }

        public Vector2 FindCellForApple(SnakeHead snake) {
            int availableCellCount = width * height - snake.GetLenght();
            int r = new Random().Next(availableCellCount);

            for (int y = 0; y < height; y++) {
                for (int x = 0; x < width; x++) {
                    Vector2 cell = new(x, y);

                    if (!snake.HasPieceOnCell(cell) && --r < 0) {
                        return cell;
                    }
                }
            }

            return new Vector2(-1, -1); // se non ce spazio nella griglia
        }
    }
}