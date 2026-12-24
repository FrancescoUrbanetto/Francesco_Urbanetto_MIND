namespace MicroRPFG;

public class Enemy : GameObject {
    private string sprite;

    public Enemy(string sprite) {
        this.sprite = sprite;
    }

    public override bool IsWalkable() => false;

    public override void Interact() {
    }

    public override string ToString() => sprite;
}