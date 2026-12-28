using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace MicroRPFG;

public class BattleManager {
    private Player player;
    private Enemy enemy;
    private int turn = 0;
    private string lastMove = "Inizia il combattimento. Tocca a te!";
    private readonly float enemyMaxHealth;

    public BattleManager(Player player, Enemy enemy) {
        this.player = player;
        this.enemy = enemy;
        enemyMaxHealth = enemy.Health;
    }

    public bool RunBattle() {
        bool skipPlayerTurn = false;
        bool skipEnemyTurn = false;

        while (player.Health > 0 && enemy.Health > 0) {
            if (turn % 2 == 0) {
                // Turno giocatore
                if (skipPlayerTurn) {
                    skipPlayerTurn = false;
                    lastMove = "Sei stanco, salti il turno!";
                    turn++;
                    continue;
                }


                DrawBattle("IL TUO TURNO", ConsoleColor.Yellow);
                Utility.WriteColor("  [1] Attacco    [2] Attacco possente    [3] Consumabili", ConsoleColor.Yellow);
                Console.WriteLine("  Con l'attacco possente salti il prossimo turno.");

                bool validChoice = false;
                float previousHealth = enemy.Health;

                while (!validChoice) {
                    ConsoleKey choice = Console.ReadKey(true).Key;

                    switch (choice) {
                        case ConsoleKey.D1:
                        case ConsoleKey.NumPad1:
                            player.Attack(enemy);
                            lastMove = $"Attacco: hai inflitto {previousHealth - enemy.Health} danni.";
                            validChoice = true;
                            break;

                        case ConsoleKey.D2:
                        case ConsoleKey.NumPad2:
                            player.PowerAttack(enemy);
                            lastMove = $"Attacco possente: hai inflitto {previousHealth - enemy.Health} danni.";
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
                DrawBattle("TURNO NEMICO", ConsoleColor.Red);
                Utility.WriteColor($"  {enemy.Name} si prepara ad attaccare...", ConsoleColor.Red);
                Thread.Sleep(1200);

                if (skipEnemyTurn) {
                    skipEnemyTurn = false;
                    lastMove = $"Lo scudo magico ha bloccato l'attacco di {enemy.Name}!";
                }
                else {
                    float previousHealth = player.Health;
                    enemy.Attack(player);
                    float damage = previousHealth - player.Health;
                    lastMove = damage == 0
                        ? $"Hai schivato l'attacco di {enemy.Name}!"
                        : $"{enemy.Name} ti ha inflitto {damage} danni.";
                }

                if (player.Health > 0) {
                    DrawBattle("TURNO NEMICO", ConsoleColor.Red);
                    Thread.Sleep(1000);
                }
            }

            turn++;
        }

        if (enemy.Health <= 0) {
            DrawBattle("BATTAGLIA VINTA", ConsoleColor.Green);
            Utility.WriteColor($"  ── ★  {enemy.Name} sconfitto  ★ ──", ConsoleColor.Yellow);
            Thread.Sleep(1800);
            return true;
        }

        Utility.DrawEnding(false, player, lastMove);
        Console.ReadKey(true);
        return false;
    }

    // generato dalla IA
    private void DrawBattle(string title, ConsoleColor color) {
        Console.Clear();
        Utility.DrawPortrait($"{title}   {enemy} {enemy.Name}", enemy.EscapeCode, color);
        DrawHealth("Giocatore", player.Health, 100, player.Health <= 25 ? ConsoleColor.Yellow : ConsoleColor.Green);
        DrawHealth(enemy.Name, enemy.Health, enemyMaxHealth, ConsoleColor.Red);
        Console.WriteLine($"  Arma: {player.EquippedWeapon?.Name ?? "Nessuna"}    Consumabili: {player.Items.Count}");
        Utility.WriteColor("\n  ── ULTIMA MOSSA " + new string('─', 40), ConsoleColor.Cyan);
        Console.WriteLine($"  {lastMove}\n");
    }

    // generato dalla IA
    private static void DrawHealth(string name, float health, float max, ConsoleColor color) {
        int filled = max > 0 ? (int)(health / max * 20) : 0;
        string bar = new string('█', filled) + new string('░', 20 - filled);
        Utility.WriteColor($"  {name,-12}{bar}  {health,3}/{max} HP", color);
    }

    // anche questo ho generato a livello estetico 
    private bool ConsumableMenu(ref bool skipEnemyTurn) {
        DrawBattle("IL TUO TURNO", ConsoleColor.Yellow);
        Utility.WriteColor("  ── CONSUMABILI " + new string('─', 41), ConsoleColor.Yellow);
        var items = player.Items;

        if (items.Count == 0)
            Console.WriteLine("  Non hai consumabili.");

        for (int i = 0; i < items.Count; i++) {
            Consumable item = items[i];
            string name = item switch {
                Potion => "Pozione        +20 HP",
                MagicBarrier => "Scudo magico   Blocca il prossimo attacco",
                MagicBomb => "Bomba magica   50 danni",
                _ => item.GetType().Name
            };
            Console.WriteLine($"  [{i + 1}] {item}  {name}");
        }

        Utility.WriteColor("\n  [ESC] Annulla", ConsoleColor.Cyan);
        while (true) {
            ConsoleKeyInfo choice = Console.ReadKey(true);
            if (choice.Key == ConsoleKey.Escape) return false;

            int index = choice.KeyChar - '1';
            if (index < 0 || index >= items.Count) continue;

            Consumable selected = items[index];
            float playerBefore = player.Health;
            float enemyBefore = enemy.Health;
            if (player.UseItem(selected, enemy)) {
                skipEnemyTurn = selected is MagicBarrier;
                lastMove = selected switch {
                    Potion => $"Pozione: hai recuperato {player.Health - playerBefore} HP.",
                    MagicBarrier => "Hai attivato lo scudo magico.",
                    MagicBomb => $"Bomba magica: hai inflitto {enemyBefore - enemy.Health} danni.",
                    _ => $"Hai usato {selected}."
                };
                return true;
            }
            Utility.WriteColor(selected is Potion && player.Health >= 100
                ? "  Hai già la vita al massimo."
                : "  Non puoi usare questo oggetto adesso.", ConsoleColor.Red);
        }
    }
}
