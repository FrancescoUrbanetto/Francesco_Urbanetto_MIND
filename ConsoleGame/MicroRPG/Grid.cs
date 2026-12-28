using System.Runtime.CompilerServices;

namespace MicroRPFG;

public class Grid {
    private readonly GameObject?[][] grid;
    private Player player;

    public Grid() {
        string[] map = [
            "#########################",
            "#.i.#.....a..#.......e..#",
            "#...#........#..........#",
            "#.......#....#....#######",
            "#.......#.........D.....#",
            "#...S...#..b...i..#..F..#",
            "#########################"
        ];

        grid = new GameObject?[map.Length][];
        for (int y = 0; y < map.Length; y++) {
            grid[y] = new GameObject?[map[y].Length];
            for (int x = 0; x < map[y].Length; x++) {
                grid[y][x] = map[y][x] switch {
                    '#' => new Wall(),
                    'S' => player = new Player(new Vector2(x, y), Direction.Up),
                    'a' => new AncientWarrior(),
                    'b' => new Wizard(),
                    'e' => Random.Shared.Next(2) == 0
                        ? new Ghost("👻", """
                                          .-.
                                          (o o)
                                          | O \
                                          \ \
                                          `~~~'
                                          """)
                        : new Beast("🐺", """
                                          ,~~--~~-.
                                          + | |\
                                          || |~ |`,/-\
                                          *\_) \_) `-
                                          """),
                    'i' => new LootCrate(),
                    'D' => new Door("🚪"),
                    'F' => new Finish("🏁"),
                    '.' => null,
                    _ => throw new InvalidOperationException($"Simbolo sconosciuto in ({x}, {y})")
                };
            }
        }
    }

    private Vector2 GetAdjacentPosition(Direction direction) {
        Vector2? pos = direction switch {
            Direction.Up => player.Position.Up,
            Direction.Down => player.Position.Down,
            Direction.Left => player.Position.Left,
            Direction.Right => player.Position.Right,
            _ => null
        };

        if (pos == null || pos.y < 0 || pos.y >= grid.Length ||
            pos.x < 0 || pos.x >= grid[pos.y].Length)
            return null;

        return pos;
    }

    public void Interact() {
        Vector2? pos = GetAdjacentPosition(player.LastDirection);
        if (pos == null) return;
        GameObject? target = grid[pos.y][pos.x];

        if (target == null || !target.CanInteract())
            return;

        // switch su classi, aggiungendo un istanza oggetto funziona lo stesso e in caso posso anche usare metodi di quel oggetto dentro il case, l'oggetto prende la reference corrente di target dato che il case è un GameObject target
        switch (target) {
            case LootCrate crate:
                Consumable item = crate.GetRandomConsumable();
                player.AddItem(item);
                grid[pos.y][pos.x] = null;
                Utility.MsgBox($"Hai trovato {item} nel baule!");
                break;

            case NPC npc:
                npc.Run(player);
                break;

            case Enemy enemy:
                BattleManager btm = new BattleManager(player, enemy);
                bool wonBattle = btm.RunBattle();
                if (wonBattle)
                    grid[pos.y][pos.x] = null;
                else {
                    Thread.Sleep(1500);
                    Environment.Exit(0);
                }


                break;

            case Door door:
                if (HasEnemiesRemaining()) {
                    Utility.MsgBox(
                        "La porta si aprirà solo quando tutti i nemici presenti\nnell’area verranno sconfitti");
                }
                else {
                    door.IsOpen = true;
                    grid[pos.y][pos.x] = null;
                    Utility.MsgBox("La porta si è aperta!");
                }

                break;
        }
    }

    public void MovePlayer(Direction direction) {
        Vector2? nextPos = GetAdjacentPosition(direction);
        if (nextPos == null) return;

        player.LastDirection = direction;

        if (grid[nextPos.y][nextPos.x]?.IsWalkable() == false)
            return;

        if (grid[nextPos.y][nextPos.x] is Finish) {
            Console.Clear();
            Console.WriteLine("Hai vinto dio merda");
            Thread.Sleep(1500);
            Environment.Exit(0);
        }

        grid[player.Position.y][player.Position.x] = null;

        player.Position = nextPos;

        grid[nextPos.y][nextPos.x] = player;
    }

    public bool HasEnemiesRemaining() {
        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] is Enemy) return true;
            }
        }

        return false;
    }

    // generata su codex e anche MsgBox(); come sempre non ho voglia di fare la grafica :) 
    public void UpdateFrame() {
        ConsoleColor originalColor = Console.ForegroundColor;

        int filled = (int)(player.Health / 5);
        string healthBar = new string('█', filled) + new string('░', 20 - filled);
        var items = player.Items;
        string[] panel = [
            "── GIOCATORE ─────────",
            $"Vita  {player.Health:0.#}/100",
            healthBar,
            $"Forza {player.Strenght:0.#}   Schivata {player.Evasion:0.#%}",
            $"Arma  {player.EquippedWeapon?.Sprite ?? "Nessuna"}",
            "── INVENTARIO ────────",
            items.Count == 0 ? "Vuoto" : string.Join("  ", items)
        ];

        for (int y = 0; y < grid.Length; y++) {
            foreach (var obj in grid[y]) {
                Console.ForegroundColor = obj switch {
                    Wall => ConsoleColor.Cyan,
                    Player => ConsoleColor.Green,
                    _ => originalColor
                };
                Console.Write($"{obj?.ToString() ?? "·",-2}");
            }

            Console.ForegroundColor = y switch {
                0 or 5 => ConsoleColor.Yellow,
                2 when player.Health <= 25 => ConsoleColor.Red,
                2 when player.Health <= 50 => ConsoleColor.Yellow,
                2 => ConsoleColor.Green,
                6 when items.Count == 0 => ConsoleColor.DarkGray,
                _ => originalColor
            };
            Console.WriteLine(y < panel.Length ? $"   {panel[y]}" : "");
        }

        Console.ForegroundColor = originalColor;
        Utility.DrawMessages();
    }
}