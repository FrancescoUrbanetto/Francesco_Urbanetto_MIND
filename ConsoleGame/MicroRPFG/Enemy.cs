namespace MicroRPFG;

public class Enemy : GameObject {
    private string sprite;
    public float Health { get; set; }
    public Enemy(string sprite) {
        this.sprite = sprite;
    }

    public override bool IsWalkable() => false;

    public override bool CanInteract() => true;

    public override string ToString() => sprite;
}
