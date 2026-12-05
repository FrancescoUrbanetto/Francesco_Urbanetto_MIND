namespace MineSweeper;

class Program {
        static int nMines = 40;
        const int size = 16;


    static void Main(string[] args) {
        
        int[][] grid = new int[size][];
        bool[][] isPosPlayed = new bool[size][];
        bool[][] isFlagged = new bool[size][];

        bool init = true;
        Console.WriteLine("Inserisci il numero di mine, default 40 -> ");

        int maxMines = size * size - 9;

        while (true) {
            Console.WriteLine($"Numero di mine (0–{maxMines}; 40 se non specificate):");
            string? input = Console.ReadLine();

            if (input == "")
                break;

            if (int.TryParse(input, out int mines) && mines >= 0 && mines <= maxMines) {
                nMines = mines;
                break;
            }

            Console.WriteLine("Numero di mine non valido.");
        }

        InitGame(grid, isPosPlayed, isFlagged);
        PrintGrid(grid, isPosPlayed, isFlagged);

        while (true) {
            int x, y;
            // input
            while (true) {
                Console.WriteLine(
                    "\nInserisci le coordinate (x y) oppure (x y qualsiasi cosa) per mettere/togliere una bandierina: ");
                string[] input = (Console.ReadLine() ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries);

                if ((input.Length == 2 || input.Length == 3) &&
                    int.TryParse(input[0], out x) &&
                    int.TryParse(input[1], out y) &&
                    x >= 1 && x <= size &&
                    y >= 1 && y <= size &&
                    !isPosPlayed[x - 1][y - 1]) {
                    x--;
                    y--;

                    if (input.Length == 3) {
                        isFlagged[x][y] = !isFlagged[x][y];
                        PrintGrid(grid, isPosPlayed, isFlagged);
                        continue;
                    }

                    if (isFlagged[x][y]) {
                        Console.WriteLine("Rimuovi prima la bandierina!");
                        continue;
                    }

                    break;
                }

                Console.WriteLine("Input non valido");
            }

            if (init) {
                InitGame(grid, isPosPlayed, isFlagged, x, y, false);
                init = false;
            }


            // trovo una bomba
            if (grid[x][y] == -1) {
                for (int i = 0; i < size; i++) {
                    for (int j = 0; j < size; j++) {
                        if (grid[i][j] == -1) isPosPlayed[i][j] = true;
                    }
                }

                PrintGrid(grid, isPosPlayed, isFlagged);
                Console.WriteLine("HAI PERSO");
                break;
            }
            // trovo una casella con info
            else if (grid[x][y] != -1 && grid[x][y] != 0) {
                isPosPlayed[x][y] = true;
            }
            // trovo una casella vuota
            else {
                RevealDFS(grid, isPosPlayed, isFlagged, x, y);
            }

            PrintGrid(grid, isPosPlayed, isFlagged);

            // controllo vittoria
            int revealedCells = 0;
            for (int i = 0; i < size; i++) {
                for (int j = 0; j < size; j++) {
                    if (isPosPlayed[i][j]) revealedCells++;
                }
            }

            if (revealedCells == size * size - nMines) {
                Console.WriteLine("HAI VINTO!");
                break;
            }
        }
    }

    static void RevealDFS(int[][] grid, bool[][] isPosPlayed, bool[][] isFlagged, int x, int y) {
        // casi base
        if (x < 0 || x >= grid.Length || y < 0 || y >= grid[0].Length) return;
        if (isPosPlayed[x][y]) return;
        if (grid[x][y] == -1) return;

        // visita nodo r
        isPosPlayed[x][y] = true;

        PrintGrid(grid, isPosPlayed, isFlagged);
        Thread.Sleep(10);

        // trovo un numero, mi fermo
        if (grid[x][y] != 0) return;

        // passo ricorsivo
        for (int dx = -1; dx <= 1; dx++) {
            for (int dy = -1; dy <= 1; dy++) {
                if (dx == 0 && dy == 0) continue;
                RevealDFS(grid, isPosPlayed, isFlagged, x + dx, y + dy);
            }
        }
    }


    /* nel libro di testo la DFS viene trattata principalmente sugli alberi binari:

       visitaDFS(Node r) {
           if r != NIL
               visita il nodo r
               visitaDFS(r.left)
               visitaDFS(r.right)
       }

   nel mio caso devo adattare la DFS a un grafo non orientato, rappresentato da una matrice int[][]
   ogni cella rappresenta un vertice e può avere al massimo 8 vicini (5 sui bordi e 3 negli angoli)
   a differenza degli alberi binari, un grafo può contenere cicli es: A - B - C - A, quindi devo tenere traccia
   dei nodi già visitati per evitare di visitarli nuovamente e generare ricorsioni infinite, utilizzo isPosPlayed

   la DFS non visita più figli left e right, ma ricorsivamente
   tutti gli 8 vicini della cella corrente, utilizzando due cicli da -1 a 1
   la ricorsione continua soltanto nelle celle contenenti 0

   Complessità:
   negli alberi binari con n nodi, la DFS completa ha complessità theta(n),
   perché ogni nodo viene visitato una sola volta

   in prato fiorito n rappresenta invece il lato della matrice, quindi:
   |V| = n*n = n^2 vertici

   ogni vertice ha al massimo 8 vicini, quindi:
   |E| <= 8n^2/2 = 4n^2 archi (dividiamo per 2 perché il grafo non è orientato evito di sommare duplicati)

   la complessità della DFS è O(|V| + |E|), quindi:
   T(n) = O(n^2 + 4n^2) = O(5n^2) = O(n^2)

   nel caso peggiore la DFS visita theta(n^2) celle, quindi:
   T_worst(n) = theta(n^2)

   la DFS rimane quindi lineare rispetto al numero totale di vertici,
   ma risulta quadratica rispetto al lato n della matrice

   analisi senza considerare PrintGrid() e Thread.Sleep()
    */

    static void InitGame(int[][] grid, bool[][] isPosPlayed, bool[][] isFlagged, int sx = 0, int sy = 0,
        bool initArr = true) {
        if (initArr) {
            for (int i = 0; i < size; i++) {
                grid[i] = new int[size];
                isPosPlayed[i] = new bool[size];
                isFlagged[i] = new bool[size];
            }


            return;
        }

        // bombe
        Random rnd = new Random();
        int m = 0;
        while (m < nMines) {
            int x = rnd.Next(0, size);
            int y = rnd.Next(0, size);

            if (grid[x][y] != -1 && (Math.Abs(x - sx) > 1 || Math.Abs(y - sy) > 1)) {
                grid[x][y] = -1;
                m++;
            }
        }

        // info
        // scorro e conto le bombe attorno MODIFICA IN CLASSE
        /* for (int i = 0; i < size; i++) {
             for (int j = 0; j < size; j++) {
                 if (grid[i][j] == -1) continue;

                 int b = 0;

                 for (int dx = -1; dx <= 1; dx++) {
                     for (int dy = -1; dy <= 1; dy++) {
                         if (dx == 0 && dy == 0) continue;

                         int x = i + dx;
                         int y = j + dy;

                         if (x < 0 || x >= size || y < 0 || y >= size) continue;
                         if (grid[x][y] == -1) b++;
                     }
                 }

                 grid[i][j] = b;
             }
         }*/

        // sommo attorno alle bombe
        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                if (grid[i][j] >= 0) continue;
                for (int x = -1; x <= 1; x++) {
                    if (i + x < 0 || i + x >= size) continue;
                    for (int y = -1; y <= 1; y++) {
                        if (y + j < 0 || y + j >= size) continue;
                        if (x == 0 && y == 0) continue;
                        if (grid[i + x][j + y] == -1) continue;
                        grid[i + x][j + y]++;
                    }
                }
            }
        }
    }

    static void PrintGrid(int[][] grid, bool[][] isPosPlayed, bool[][] isFlagged) {
        Console.Clear();
        Console.WriteLine($"Numero bombe: {nMines}");
        Console.WriteLine($"Numero Bandierine: {isFlagged.Sum(row => row.Count(cell => cell))}");
        Console.Write("     ");
        for (int i = 0; i < grid.Length; i++) {
            Console.Write($"  {i + 1,2}");
        }

        Console.WriteLine("\n------------------------------------------------------------------");
        for (int i = 0; i < grid.Length; i++) {
            Console.Write($"{i + 1,2} | ");

            for (int j = 0; j < grid[i].Length; j++) {
                string value = "-";

                if (isFlagged[i][j]) {
                    value = "🚩";
                }
                else if (isPosPlayed[i][j]) {
                    value = grid[i][j] == -1 ? "💣" :
                        grid[i][j] == 0 ? "/" :
                        grid[i][j].ToString();
                }

                Console.Write($"  {value,2}");
            }

            Console.WriteLine();
        }
    }
}