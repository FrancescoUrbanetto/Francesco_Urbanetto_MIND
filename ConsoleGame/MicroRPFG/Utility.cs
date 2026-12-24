using System.Globalization;

namespace MicroRPFG;

public static class Utility {
    private static readonly Queue<string> messages = new();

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
            for (int i = 0; i < message.Length;) {
                // Una emoji può occupare più caratteri nella stringa.
                string symbol = StringInfo.GetNextTextElement(message, i);
                Console.Write(symbol);
                i += symbol.Length;
                Thread.Sleep(15);
            }
            Console.WriteLine();
        }
    }
}
