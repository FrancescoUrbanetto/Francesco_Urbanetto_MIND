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
                    'a' => new NPC("🧙"),
                    'b' => new NPC("🧝"),
                    'e' => new Enemy("👹"),
                    'i' => new Consumable("💰"),
                    'D' => new Door("🚪"),
                    'F' => new Finish("🏁"),
                    '.' => null,
                    _ => throw new InvalidOperationException($"Simbolo sconosciuto in ({x}, {y})")
                };
            }
        }
    }

    public void MovePlayer(Direction direction) {
        Vector2 nextPos = new Vector2();
        
        if (nextPos.y < 0 || nextPos.y >= grid.Length ||
            nextPos.x < 0 || nextPos.x >= grid[nextPos.y].Length)
            return;
        
        switch (direction) {
            case Direction.Up:
                nextPos = player.Position.Up;
                break;

            case Direction.Down:
                nextPos = player.Position.Down;
                break;

            case Direction.Left:
                nextPos = player.Position.Left;
                break;

            case Direction.Right:
                nextPos = player.Position.Right;
                break;

            default:
                return;
        }

        player.LastDirection = direction;

        if (grid[nextPos.y][nextPos.x]?.IsWalkable() == false)
            return;

        grid[player.Position.y][player.Position.x] = null;

        player.Position = nextPos;

        grid[nextPos.y][nextPos.x] = player;
    }


    public void UpdateFrame() {
        ConsoleColor originalColor = Console.ForegroundColor;

        foreach (var row in grid) {
            foreach (var obj in row) {
                Console.ForegroundColor = obj switch {
                    Wall => ConsoleColor.Cyan,
                    Player => ConsoleColor.Green,
                    _ => originalColor
                };
                Console.Write($"{obj?.ToString() ?? "·",-2}");
            }

            Console.WriteLine();
        }

        Console.ForegroundColor = originalColor;
    }
}