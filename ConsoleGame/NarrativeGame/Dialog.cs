namespace NarrativeGame;

public class Dialog {
    private readonly Character speaker;
    private readonly string line;
    private readonly int dialogVel;

    private Dialog? next;
    private StoryEvent storyEvent = StoryEvent.None;
    private Answer[] answers = [];

    public Dialog(Character speaker, string line, int dialogVel = 15) {
        this.speaker = speaker;
        this.line = line;
        this.dialogVel = dialogVel;
    }

    public void SetNext(Dialog next) {
        this.next = next;
    }

    public void SetAnswers(params Answer[] answers) {
        this.answers = answers;
    }

    public void SetEvent(StoryEvent storyEvent) {
        this.storyEvent = storyEvent;
    }

    private void RunEvent(Player player) {
        switch (storyEvent) {
            case StoryEvent.Death:
                player.Die();
                break;
            case StoryEvent.TakeSword:
                player.AddItem(Objects.Sword);
                break;
            case StoryEvent.OpenChest:
                player.GainSouls(6);
                break;
            case StoryEvent.CarefulAmbush:
                player.Hurt(20);
                break;
            case StoryEvent.RushAmbush:
                player.Hurt(50);
                break;
            case StoryEvent.CollectFourSouls:
                player.GainSouls(4);
                break;
            case StoryEvent.Rest:
                player.Rest();
                break;
            case StoryEvent.LevelUp:
                player.Train();
                break;
            case StoryEvent.BlackKnight:
                Combat.BlackKnight(player);
                break;
            case StoryEvent.AttackFromAbove:
                Combat.Fight(player, 45, 12);
                break;
            case StoryEvent.AttackFromFront:
                Combat.Fight(player, 95, 25);
                break;
            case StoryEvent.ShowSouls:
                Console.WriteLine(
                    $"Anime disponibili: {player.GetSouls()}. Costo del prossimo livello: {player.GetLevelCost()}.");
                break;
            case StoryEvent.DrakeSword:
                player.AddItem(Objects.Claymore);
                player.AddItem(Objects.DrakeSword);
                break;
        }
    }

    public Dialog? Play(Player player) {
        // lines
        PrintLine();
        Console.WriteLine();
        RunEvent(player);
        if (player.GetHealth() == 0) return null;
        
        // nessuna domanda
        if (answers.Length == 0) {
            if (next != null) {
                Console.WriteLine("Premi Invio per continuare.");
                if (Console.ReadLine() == null) return null;
                Console.WriteLine();
            }

            return next;
        }

        // domande che ritornano il prossimo dialogo coerente
        for (int i = 0; i < answers.Length; i++) {
            Console.WriteLine($"{i + 1}) {answers[i].GetText()}");
            Console.WriteLine();
        }

        while (true) {
            string? input = Console.ReadLine();
            if (input == null) return null;
            if (!int.TryParse(input, out int number) || number < 1 || number > answers.Length) {
                Console.WriteLine("Scelta non valida.");
                continue;
            }

            Console.WriteLine();
            return answers[number - 1].GetNext();
        }
    }

    private void PrintLine() {
        ConsoleColor previousColor = Console.ForegroundColor;
        Console.ForegroundColor = speaker.GetNameColor();
        Console.Write(speaker.GetName());
        Console.ForegroundColor = previousColor;
        Console.Write(": ");
        if (Console.IsInputRedirected || Console.IsOutputRedirected) {
            Console.WriteLine(line);
            return;
        }

        for (int i = 0; i < line.Length; i++) {
            if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Enter) {
                Console.Write(line.Substring(i));
                break;
            }

            Console.Write(line[i]);
            Thread.Sleep(dialogVel);
        }

        Console.WriteLine();
    }
}
