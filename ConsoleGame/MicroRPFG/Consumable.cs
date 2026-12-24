namespace MicroRPFG;

public class Consumable : GameObject {
    private string sprite;

    public Consumable(string sprite) {
        this.sprite = sprite;
    }

    public override bool IsWalkable() => true;

    public override void Interact() {
    }

    public override string ToString() => sprite;
}