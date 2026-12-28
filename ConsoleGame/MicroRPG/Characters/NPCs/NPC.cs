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

    // generato dalla IA
    protected ConsoleKey Say(string line) {
        Console.Clear();
        Utility.DrawPortrait($"DIALOGO   {sprite} {Name}", EscapeCode, ConsoleColor.Cyan);
        Utility.WriteColor("  ┌" + new string('─', 54), ConsoleColor.Yellow);
        Utility.TypeLine("  │  " + line.Replace("\n", "\n  │  "));
        Utility.WriteColor("  └" + new string('─', 54), ConsoleColor.Yellow);
        Utility.WriteColor(line.Contains('\n') ? "     [1 / 2] Scegli" : "     [Invio] Continua", ConsoleColor.Cyan);
        return Console.ReadKey(true).Key;
    }

    public override bool IsWalkable() => false;
    public override bool CanInteract() => true;
    public override string ToString() => sprite;
}
