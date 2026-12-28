namespace MicroRPFG;

public abstract class NPC : GameObject {
    private readonly string sprite;
    private bool hasSpoken;
    public string Name { get; }
    public string LastLine { get; }
    public string EscapeCode { get; }

    protected NPC(string sprite, string name, string lastLine, string escapeCode) {
        this.sprite = sprite;
        Name = name;
        LastLine = lastLine;
        EscapeCode = escapeCode;
    }

    public void Run(Player player) {
        if (hasSpoken) {
            Say(LastLine);
            return;
        }

        FirstDialogue(player);
        hasSpoken = true;
    }

    protected abstract void FirstDialogue(Player player);

    protected ConsoleKey Say(string line) {
        Console.Clear();
        Console.WriteLine($"{sprite} {Name}\n");
        Console.WriteLine(EscapeCode);
        Console.WriteLine();
        Utility.TypeLine(line);
        return Console.ReadKey(true).Key;
    }

    public override bool IsWalkable() => false;
    public override bool CanInteract() => true;
    public override string ToString() => sprite;
}