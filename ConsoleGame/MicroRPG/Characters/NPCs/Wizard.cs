namespace MicroRPFG;

public class Wizard : NPC {
    public Wizard() : base("🧙", "Wizard", "Ihihih… ohohoh…",
        """
             __/\__
        . _  \\''//
        -( )-/_||_\
         .'. \_()_/
          |   | . \
          |   | .  \
         .'. ,\_____'.
        """) {
    }

    protected override void FirstDialogue(Player player) {
        Say("Mmh… ti vedo debole…");
        ConsoleKey choice = Say("La vuoi una caramella magica?\n1) Blu: +30% schivata\n2) Rossa: +10 forza");

        bool validChoice = false;

        while (!validChoice) {
            switch (choice) {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    player.Evasion += 0.3f;
                    validChoice = true;
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    player.Strenght += 10;
                    validChoice = true;
                    break;

                default:
                    choice = Console.ReadKey(true).Key;
                    break;
            }
        }

        Say("Ihihih!");
    }
}