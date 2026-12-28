namespace MicroRPFG;

public static class EsterEgg {
    private static Queue<ConsoleKey> inputBuffer = new();

    private static readonly ConsoleKey[] konamiCode = {
        ConsoleKey.UpArrow,
        ConsoleKey.UpArrow,
        ConsoleKey.DownArrow,
        ConsoleKey.DownArrow,
        ConsoleKey.LeftArrow,
        ConsoleKey.RightArrow,
        ConsoleKey.LeftArrow,
        ConsoleKey.RightArrow,
        ConsoleKey.B,
        ConsoleKey.A
    };

    public static bool CheckKonamiCode(ConsoleKey key) {
        inputBuffer.Enqueue(key);

        if (inputBuffer.Count > konamiCode.Length)
            inputBuffer.Dequeue();

        return inputBuffer.SequenceEqual(konamiCode);
    }
}