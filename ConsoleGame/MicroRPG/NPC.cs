namespace MicroRPFG;

public class NPC : GameObject {
    private string sprite;
    
    public NPC(string sprite) {
        this.sprite = sprite;
    }

    public override bool IsWalkable() => false;

    public override bool CanInteract() => true;

    public override string ToString() => sprite;
}
