namespace NarrativeGame;

public class Character {
    private string name;
    private ConsoleColor nameColor;

    public Character(string name) : this(name, Console.ForegroundColor) {
    }

    public Character(string name, ConsoleColor nameColor) {
        this.name = name;
        this.nameColor = nameColor;
    }

    public string GetName() {
        return name;
    }

    public ConsoleColor GetNameColor() {
        return nameColor;
    }
}
