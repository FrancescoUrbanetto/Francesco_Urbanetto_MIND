namespace MicroRPFG;

public class Vector2 {
    public int x;
    public int y;

    public Vector2(int x, int y) {
        this.x = x;
        this.y = y;
    }

    public Vector2() {
        x = 0;
        y = 0;
    }

    public Vector2 Up => new Vector2(x, y - 1);
    public Vector2 Down => new Vector2(x, y + 1);
    public Vector2 Left => new Vector2(x - 1, y);
    public Vector2 Right => new Vector2(x + 1, y);
}