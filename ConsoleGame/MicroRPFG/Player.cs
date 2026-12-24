namespace MicroRPFG;

public class Player : GameObject {
    public Vector2 Position { get; set; }
    public Direction LastDirection { get; set; }


    // con field posso accedere al compo della property senza dichiararlo in maniera dinamica e diretta
    public float Health {
        get;
        set => field = Math.Clamp(value, 0f, 100f);
    }

    public float Strenght { get; set; }
    public float Evasion { get; set; }

    private readonly List<Consumable> items;
    public IReadOnlyList<Consumable> Items => items.AsReadOnly();


    public Player() {
        Health = 100f;
        Strenght = 5f;
        Evasion = 0.1f;
        items = new List<Consumable>();
    }

    public Player(Vector2 position, Direction lastDirection) : this() {
        Position = position;
        LastDirection = lastDirection;
    }


    public void AddItem(Consumable item) => items.Add(item);

    public bool RemoveItem(Consumable item) => items.Remove(item);

    public bool UseItem(Consumable item, Enemy? enemy = null) {
        if (!items.Contains(item) || !item.Use(this, enemy))
            return false;
        // logica utilizzo item
        return RemoveItem(item);
    }

    public override string ToString() => LastDirection switch {
        Direction.Up => "▲",
        Direction.Down => "▼",
        Direction.Left => "◄",
        Direction.Right => "►",
        _ => "P"
    };

    public override bool IsWalkable() => true;

    public override bool CanInteract() => false;
}