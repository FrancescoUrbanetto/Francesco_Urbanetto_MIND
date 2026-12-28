namespace MicroRPFG;

public class Finish : GameObject {
    private string sprite;

    public Finish(string sprite) {
        this.sprite = sprite;
    }


    public override bool IsWalkable() => true;

    public override bool CanInteract() => false;

    public override string ToString() => sprite;
}
