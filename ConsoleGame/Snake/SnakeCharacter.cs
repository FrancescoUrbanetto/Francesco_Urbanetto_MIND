namespace Snake
{

    internal class SnakeCharacter
    {
        public int PositionX { get; set; }
        public int PositionY { get; set; }

        public void Move(int moveX, int moveY, int gridWidth, int gridHeight)
        {
            PositionX += moveX;
            PositionY += moveY;

            if (PositionX < 0) PositionX = 0;
            if (PositionX >= gridWidth) PositionX = gridWidth - 1;
            if (PositionY < 0) PositionY = 0;
            if (PositionY >= gridHeight) PositionY = gridHeight - 1;
        }
    }

}
