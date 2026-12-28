using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace MicroRPFG;

public class BattleManager {
    private Player player;
    private Enemy enemy;
    private int turn = 0;
    private string lastMove;

    public BattleManager(Player player, Enemy enemy) {
        this.player = player;
        this.enemy = enemy;
    }

    public bool RunBattle() {
        bool skipPlayerTurn = false;
        bool skipEnemyTurn = false;

        while (player.Health > 0 && enemy.Health > 0) {
            Console.Clear();
            Console.WriteLine($"{enemy.Name}\n{enemy.EscapeCode}");
            Console.WriteLine(lastMove ?? "Nessuna azione fatta");
            Console.WriteLine($"\nVita Giocatore {player.Health}");

            float dmg = 0;

            if (turn % 2 == 0) {
                // Turno giocatore
                if (skipPlayerTurn) {
                    skipPlayerTurn = false;
                    lastMove = "Sei stanco, salti il turno!";
                    turn++;
                    continue;
                }


                Console.WriteLine("1) Attacco");
                Console.WriteLine("2) Attacco Possente");
                Console.WriteLine("3) Consumabili");

                bool validChoice = false;

                while (!validChoice) {
                    ConsoleKey choice = Console.ReadKey(true).Key;

                    switch (choice) {
                        case ConsoleKey.D1:
                        case ConsoleKey.NumPad1:
                            dmg = player.Attack(enemy);
                            lastMove = $"Hai attaccato il nemico per {dmg}";
                            validChoice = true;
                            break;

                        case ConsoleKey.D2:
                        case ConsoleKey.NumPad2:
                            dmg = player.PowerAttack(enemy);
                            lastMove = $"Hai attaccato il nemico per {dmg}";
                            skipPlayerTurn = true;
                            validChoice = true;
                            break;

                        case ConsoleKey.D3:
                        case ConsoleKey.NumPad3:
                            validChoice = ConsumableMenu(ref skipEnemyTurn);
                            break;
                    }

                    // Annullando si ridisegna il combattimento senza avanzare di turno.
                    if (choice == ConsoleKey.D3 || choice == ConsoleKey.NumPad3)
                        break;
                }

                if (!validChoice) continue;
            }
            else {
                // Turno nemico
                if (skipEnemyTurn) {
                    skipEnemyTurn = false;
                    lastMove = "Ti sei Protetto! Il nemico non ti toglie punti vita";
                    turn++;
                    continue;
                }

                dmg = enemy.Attack(player);
                lastMove = $"Il {enemy.Name} ti ha attaccato per {dmg}";
            }

            turn++;
        }

        if (enemy.Health <= 0) {
            Console.WriteLine("Hai vinto");
            return true;
        }

        Console.WriteLine("Hai perso! Sei morto!");
        Console.WriteLine("Premi un qualsiasi tasto per terminare il gioco...");
        Console.ReadKey();
        return false;
    }

    // anche questo ho generato a livello estetico 
    private bool ConsumableMenu(ref bool skipEnemyTurn) {
        Console.Clear();
        Console.WriteLine("--- CONSUMABILI ---");
        var items = player.Items;

        if (items.Count == 0)
            Console.WriteLine("Non hai consumabili.");

        for (int i = 0; i < items.Count; i++) {
            Consumable item = items[i];
            Console.WriteLine($"{i + 1}) {item} {item.GetType().Name}");
        }

        Console.WriteLine("ESC) Annulla");
        while (true) {
            ConsoleKeyInfo choice = Console.ReadKey(true);
            if (choice.Key == ConsoleKey.Escape) return false;

            int index = choice.KeyChar - '1';
            if (index < 0 || index >= items.Count) continue;

            if (items[index].GetType() == typeof(MagicBarrier)) {
                skipEnemyTurn = true;
            }

            if (player.UseItem(items[index], enemy)) return true;
            Console.WriteLine("Non puoi usare questo oggetto adesso.");
        }
    }
}