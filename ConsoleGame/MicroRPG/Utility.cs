using System.Globalization;

namespace MicroRPFG;

public static class Utility {
    private static readonly Queue<string> messages = new();

    // generato dalla IA
    public static void WriteColor(string text, ConsoleColor color) {
        ConsoleColor original = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = original;
    }

    // generato dalla IA
    public static void DrawPortrait(string title, string art, ConsoleColor color) {
        string[] rows = art.ReplaceLineEndings("\n").Split('\n');
        int padding = Math.Max(0, (60 - rows.Max(row => row.Length)) / 2);
        WriteColor($"  ── {title} " + new string('─', Math.Max(0, 54 - title.Length)), color);
        Console.WriteLine();
        foreach (string row in rows)
            WriteColor(new string(' ', padding) + row, color);
        Console.WriteLine();
    }

    // generato dalla IA
    public static void DrawEnding(bool victory, Player player, string message) {
        string[] trophy = [
            "       ___________       ",
            "  *   |           |   *  ",
            "    .-|     ★     |-.    ",
            "    \\ |           | /    ",
            "     '-\\         /-'     ",
            "   *    '.___.'    *     ",
            "           | |           ",
            "        ___| |___        ",
            "       |_________|       "
        ];
        string[] skull = [
            "        _________        ",
            "      .'         '.      ",
            "     /             \\     ",
            "    |   ███   ███   |    ",
            "    |   ███   ███   |    ",
            "     \\      ▲      /     ",
            "      '─.       .─'      ",
            "        | | | | |        ",
            "        '─┴─┴─┴─'        "
        ];

        Console.Clear();
        ConsoleColor accent = victory ? ConsoleColor.Yellow : ConsoleColor.Red;
        WriteCentered("╔══════════════════════ MICRO RPG ══════════════════════╗", accent);
        Console.WriteLine();
        foreach (string row in victory ? trophy : skull)
            WriteCentered(row, accent);

        Console.WriteLine();
        WriteCentered(victory ? "★   V I T T O R I A   ★" : "×   G A M E   O V E R   ×",
            victory ? ConsoleColor.Green : ConsoleColor.Red);
        WriteCentered(message, ConsoleColor.White);
        Console.WriteLine();
        WriteCentered($"Vita  {player.Health}/100     ·     Arma  {player.EquippedWeapon?.Name ?? "Nessuna"}", ConsoleColor.Cyan);
        WriteCentered("╚═══════════════════════════════════════════════════════╝", accent);
        if (!victory)
            WriteCentered("Premi un tasto per uscire", ConsoleColor.Gray);
    }

    // generato dalla IA
    private static void WriteCentered(string text, ConsoleColor color) {
        int width = Console.IsOutputRedirected ? 60 : Console.WindowWidth;
        WriteColor(new string(' ', Math.Max(0, (width - text.Length) / 2)) + text, color);
    }

    // I messaggi vengono stampati dopo il prossimo Console.Clear().
    public static void MsgBox(string s) => messages.Enqueue(s);

    public static void DrawMessages() {
        ConsoleColor originalColor = Console.ForegroundColor;
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("── DIALOGO " + new string('─', 39));
        Console.ForegroundColor = originalColor;

        while (messages.TryDequeue(out string? message)) {
            Console.Write("> ");
            TypeLine(message);
        }
    }

    public static void TypeLine(string message) {
        for (int i = 0; i < message.Length; i++) {
            Console.Write(message[i]);
            Thread.Sleep(15);
        }

        Console.WriteLine();
    }
}
