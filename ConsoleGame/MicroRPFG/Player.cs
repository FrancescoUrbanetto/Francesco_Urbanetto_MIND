namespace MicroRPFG;

public class Player : GameObject {
    public Vector2 Position { get; set; }
    public Direction LastDirection { get; set; }

    public Player(Vector2 position, Direction lastDirection) {
        Position = position;
        LastDirection = lastDirection;
    }

    public Player() {
    }

    public override string ToString() => LastDirection switch {
        Direction.Up => "▲",
        Direction.Down => "▼",
        Direction.Left => "◄",
        Direction.Right => "►",
        _ => "P"
    };

    public override bool IsWalkable() => true;

    public override void Interact() {
    }
}