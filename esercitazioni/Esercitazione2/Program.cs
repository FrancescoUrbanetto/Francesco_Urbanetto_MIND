using System.Diagnostics;

namespace Esercitazione2;

class Program {
    public static void Main(string[] args) {
        Console.Clear();
        Console.WriteLine("inserisci l'esercizio: ");
        int es = Int32.Parse(Console.ReadLine());

        Console.WriteLine("\n\n\n");

        switch (es) {
            case 1: Es1(); break;
            case 2: Es2(); break;
            case 3: Es3(); break;
            case 4: Es4(); break;
            case 5: Es5(); break;
            case 6: Es6(); break;
            case 7: Es7(); break;
            case 8: Es8(); break;
            case 9: Es9(); break;

            default: Console.WriteLine("inserito esercizio inesistente"); break;
        }
    }

    static void Es1() {
        Console.WriteLine("Inserisci un numero intero: ");
        int n = Int32.Parse(Console.ReadLine());

        for (int i = 1; i <= 10; i++) {
            Console.Write($"{n * i} ");
        }
    }

    static void Es2() {
        long Fact(long n) {
            if (n == 0) return 1;
            return n * Fact(n - 1);
        }

        Console.WriteLine("Inserisci un numero intero non negativo: ");
        long n = long.Parse(Console.ReadLine());

        if (n < 0 || n > 20) {
            Console.WriteLine("Il numero deve essere compreso tra 0 e 20.");
            return;
        }

        Console.WriteLine($"{n}!: {Fact(n)}");
    }


    static void Es3() {
        Random rnd = new Random();
        int x = rnd.Next(1, 101);

        const int ntry = 10;

        for (int i = 1; i <= ntry; i++) {
            Console.WriteLine(
                "Inserisci un numero intero e prova a indovinare cosa ho pensato tra [1,100], good luck: ");
            int n = Int32.Parse(Console.ReadLine());
            Console.WriteLine("\n\n");
            if (n == x) {
                Console.WriteLine($"HAI VINTO al {i}-esimo tentativo");
                if (i == 1) {
                    Console.WriteLine("SPIEGAMI COME HAI FATTO!");
                }

                break;
            }

            Console.Clear();
            Console.WriteLine(n < x
                ? $"Tentativo ({i}); Il numero da indovinare è piu alto\n"
                : $"Tentativo ({i}); Il numero da indovinare è piu basso\n");
            if (i == ntry) {
                Console.WriteLine("Hai terminato i tentativi, HAI PERSO");

                string ans;
                do {
                    Console.WriteLine("\n\nVuoi rigiocare? [Y/N]");
                    ans = Console.ReadLine().ToLower();
                } while (ans != "y" && ans != "n");

                if (ans == "y") {
                    i = 0;
                    x = rnd.Next(1, 101);
                }
            }
        }
    }

    static void Es4() {
        String[] week = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };
        for (int i = 0; i < week.Length; i++) {
            Console.WriteLine($"Day {i + 1}: {week[i]}");
        }
    }

    static void Es5() {
        Random rnd = new Random();
        int[] a = new int[50];
        for (int i = 0; i < a.Length; i++) {
            a[i] = rnd.Next(1, 101);
        }

        int min = a[0];
        int max = a[0];
        for (int i = 0; i < a.Length; i++) {
            if (a[i] > max) max = a[i];
            if (a[i] < min) min = a[i];
        }

        Console.WriteLine($"Soluizione -> min: {min}; max: {max}");
    }

    static void Es6() {
        // Per determinare se una frase è palindroma non conto ' '
        Console.WriteLine("Inserisci una frase: ");
        String s = Console.ReadLine().ToLower().Replace(" ", "");
        String pal = new String("");
        Console.WriteLine("-----");

        for (int i = s.Length - 1; i >= 0; i--) {
            pal += s[i];
        }

        Console.WriteLine(s.Equals(pal) ? $"{s} è Palindroma" : $"{s} non è Palindroma");
    }

    static void Es7() {
        int Manhattan(int r, int c, int r0, int c0) {
            return Math.Abs(r - r0) + Math.Abs(c - c0);
        }

        int[,] m = new int[5, 10];
        Random rnd = new Random();
        var t = (rnd.Next(0, m.GetLength(0)), rnd.Next(0, m.GetLength(1)));

        m[t.Item1, t.Item2] = 0;

        for (int i = 0; i < m.GetLength(0); i++) {
            for (int j = 0; j < m.GetLength(1); j++) {
                m[i, j] = Manhattan(i, j, t.Item1, t.Item2);
            }
        }

        for (int i = 0; i < m.GetLength(0); i++) {
            for (int j = 0; j < m.GetLength(1); j++) {
                Console.Write($"{m[i, j]} ");
            }

            Console.WriteLine();
        }
    }

    static void Es8() {
        int[] a = new int[7];
        const int k = 100;
        // perfetto perche log100 è 2; + 1 => 3 cifre. il cast in int fa il floor in automatico, ma abbiamo gia un intero come risultato
        int d = (int)Math.Log10(k) + 1;
        const int seed = 404;
        Random rnd = new Random(seed);

        Console.Write("[");

        //prima 
        for (int i = 0; i < a.Length; i++) {
            a[i] = rnd.Next(1, k + 1);
            Console.Write(i == a.Length - 1 ? $"{a[i]}]" : $"{a[i]}, ");
        }

        int p = 0;
        int r = a.Length - 1;

        Console.WriteLine("""


                          Seleziona un algoritmo [1-6]:
                          1. Insertion Sort
                          2. Merge Sort
                          3. Quick Sort
                          4. Heap Sort
                          5. Counting Sort
                          6. Radix Sort
                          """);
        int input = Int32.Parse(Console.ReadLine());

        Stopwatch sw = Stopwatch.StartNew();

        switch (input) {
            case 1: InsertionSort(a); break;

            case 2:
                MergeSort(a, p, r);
                break;

            case 3:
                QuickSort(a, p, r);
                break;

            case 4:
                HeapSort(a);
                break;
            case 5:
                CountingSort(a, k); break;
            case 6:
                RadixSort(a, d);
                break;

            default: Console.WriteLine("Algoritmo inesistente"); break;
        }

        sw.Stop();

        // dopo
        Console.Write("\n[");
        for (int i = 0; i < a.Length; i++) {
            Console.Write(i == a.Length - 1 ? $"{a[i]}]" : $"{a[i]}, ");
        }

        Console.WriteLine($"\nTempo di esecuzione: {sw.Elapsed.TotalMilliseconds:F6} ms");
    }

    static void InsertionSort(int[] a) {
        //caso migliore: theta(n) array ordinato crescente
        //caso peggiore: theta(n^2) array ordinato decrescente
        // semplice algoritmo di sorting basato sul confronto, avendo k elementi gia ordinati vogliamo estendere questo insieme di elementi gia ordinati al (k+1)-esimo elemento
        // INV: parte sx del array ordinata, infatti partiamo con j=1 [a0, ..., an] -> [a0] è gia un array ordinato
        // confronto (k+1 primo elemento dx) con il sotto array sx e vado a inserire in prima posizione o al primo valore dove k è minore, shiftando tutti di 1 pos a destra
        for (int j = 1; j < a.Length; j++) {
            int k = a[j];
            int i = j - 1;

            while (i >= 0 && k < a[i]) {
                a[i + 1] = a[i];
                i--;
            }

            a[i + 1] = k;
        }
    }

    static void MergeSort(int[] a, int p, int r) {
        //T(n) = theta(n log(n)), possibile aggiunta, se array.Lenght minore di un certo numero piccolo , utilizzare InsertionSort
        // non ha benifici se l'array è gia ordinato o meno
        // A[p...r], divide A[p...q] e A[q+1...r]
        // Consiste in una doppia chiamata ricorsiva, dove va a dividere a meta l'array a, fino ad avere degli array ordinati, ovvero con un elemento singolo

        if (p < r) {
            int med = (p + r) / 2;
            MergeSort(a, p, med);
            MergeSort(a, med + 1, r);
            Merge(a, p, med, r);
        }
    }

    static void Merge(int[] a, int p, int q, int r) {
        // La vera funzione di riordinamento, va a creare 2 array di appoggio uno dx e uno sx, 
        int n1 = q - p + 1;
        int n2 = r - q;

        int[] L = new int[n1 + 1];
        int[] R = new int[n2 + 1];

        int i = 0;
        int j = 0;

        for (i = 0; i < n1; i++) {
            L[i] = a[p + i]; // inserisce nel array sx gli elementi di A[] al partire dalla posizione p fino al punto medio q
        }

        for (j = 0; j < n2; j++) {
            R[j] = a[q + 1 + j]; // inserisce nel array dx gli elementi di A{} al partire dal punto medio q + 1
        }

        L[n1] = int.MaxValue; // qui va bene solamente perche l'array assume valori da 1 a 100, potrei anche inserire (100) + 1. E questo è il modo piu semplice
        R[n2] = int.MaxValue;

        i = 0;
        j = 0;

        for (int k = p; k <= r; k++) {
            // ciclo che effettua il merge dei due array L[] e R[] in maniera ordinata. Effettivo fulcro del MergeSort()
            // ricorsivamente: vengono presi n{lavoro per livello} - log(n){numero di livelli} riordinati e mergiati
            if (L[i] <= R[j]) {
                a[k] = L[i];
                i++;
            }
            else {
                a[k] = R[j];
                j++;
            }
        }
    }

    static void QuickSort(int[] a, int p, int r) {
        // caso peggiore: theta(n^2) se una partizione contiene n - 1 elementi e l'altra nessuno 
        // caso migliore: theta(nlog(n)) se una partizione contiene n/2 elementi e l altro n/2 - 1
        // caso medio   : O(nlog(n))
        // caso medio porzioni alterne : theta(nlog(n))

        if (p < r) {
            int q = Partition(a, p, r);
            // non si include il punto medio ovvero il pivot precedentemente inserito nell'array
            QuickSort(a, p,
                q - 1); // ora si va a reiterare la stessa operazione nella parte sx, andando a scomporre ancora in dx e sx in base a un nuovo pivot del sotto array
            QuickSort(a, q + 1, r); // stessa cosa ma a destra
        }
        // escludendo ogni volta il pivot e ritornandolo nella posizione ordinata esatta del array di partenza otteniamo in maniera riccorrente l'array ordinato
    }

    static int Partition(int[] a, int p, int r) {
        // scegliamo un pivot, inseriamo il pivot e ritorniamo l'indice di esso in maniera tale che a sinistra del pivot ci siano elementi minori o uguali e a destra maggiori
        // gli elementi non vengono riordinati, vengono solo spostati a sinistra o destra del pivot
        int x = a[r]; // uso come pivot l'ultimo elemento del array
        int i = p - 1;

        for (int j = p; j < r; j++) {
            if (a[j] <= x) {
                i++;
                // swap tramite tuple, decostruction, assegni valori (dx) in destinazione (sx)
                (a[i], a[j]) = (a[j], a[i]);
            }
        }

        (a[i + 1], a[r]) = (a[r], a[i + 1]);
        return i + 1;
    }

    static void HeapSort(int[] a) {
        // T(n) = O(nlog(n))
        Heap
            h = new Heap(a); // viene preso innput un array disordinato e viene costruito un max_heap su questo, in maniera tale che il valore assoluto sia in prima posizione 

        for (int i = h.Length - 1; i >= 1; i--) {
            // viene iterato l'heap partendo dall ultima posizione
            h.Swap(0, i); // viene sostituito il valore assoluto, ovvero la radice con l'ultimo elemento del heap. Rompendo le regole dell'heap perche non abbiamo piu in radice il valore assoluto
            h.DecreaseHeapSize(); // diminuendo lo size ignoriamo l ultimo valore ovvero il precedente valore assoluto
            h.MaxHeapify(0); //  dato che l'ipotesi del max_heap è rotta, lo reiteriamo per riorganizzare l'albero e successivamente andare a swappare e ignorare il successivo valore assoluto
        }

        Array.Copy(h.ToArray(), a, a.Length);
    }

    static void CountingSort(int[] a, int k) {
        // theta(n + k) se k = O(n) => theta(n)
        // ma al variare di k la complessita potrebbe non essere piu lineare, bensi quadratica o peggio

        int n = a.Length; // lunghezza, mentre k il valore piu grande che puo assumere un valore nell'array
        int[] B = new int[n]; // Array finale ordinato
        int[] C = new int[k + 1]; // vettire ausiliario 

        for (int j = 0; j < n; j++) {
            C[a[j]]++; // aumenta le occorrenze dei numeri di a[] in pos C[a[]]
        }

        for (int i = 1; i <= k; i++) {
            C[i] = C[i] +
                   C[i - 1]; // somme prefisse, a fine ciclo, C[x] indica quanti elementi A[] sono minori o uguali a x 
        }

        for (int j = n - 1; j >= 0; j--) {
            B[C[a[j]] - 1] =
                a[j]; // ora sappiamo che C[A[j]] = z sono elementi minori o uguali => per inserire a[j] ordinato sappiamo che possiamo posizionarlo alla z+1 posizione in B[] che è l'array finale ordinato 
            C[a[j]]--; // decremento per i duplicati
        }

        Array.Copy(B, a, n);
    }

    static void RadixSort(int[] a, int d) {
        // T(n) = theta(d(n + k))
        // se k = O(n) => T(n, d) = theta(dn)
        // se d è costante => T(n) = theta(n)

        for (int i = 0; i < d; i++) {
            // utilizzo di un algoritmo stabile per effettuare il sort sulla base della i-esima cifra
            // CountingSort perfetto, perche k€[0,9] cifre dato che siamo in base 10
            CountingSort_RADIX(a, i, 9); // d iterazioni
        }
    }

    static void CountingSort_RADIX(int[] a, int d, int k) {
        int cifra(int x, int n, int i) {
            return
                (x / (int)Math.Pow(n, i)) %
                n; //estrae una cifra in di un numero x, n è la base 10, i posizione della cifra da estrarre
        }

        // praticamente si fa il counting sort non su gli elementi dell array ma nelle corrispettive cifre degli elementi. Es A  = [123, 8, 456] ogno volta riordini il numero in base a unita, decine, centinaia etc..
        //                  i=0 (unità)     i=1 (decine)    i=2 (centinaia)    Risultato
        //      123         123 (3)         008 (0)         008 (0)            8
        //      008         456 (6)         123 (2)         123 (1)            123
        //      456         008 (8)         456 (5)         456 (4)            456
        int n = a.Length;
        int[] B = new int[n];
        int[] C = new int[k + 1];

        for (int j = 0; j < n; j++) {
            C[cifra(a[j], 10, d)]++;
        }

        for (int i = 1; i <= k; i++) {
            C[i] = C[i] + C[i - 1];
        }

        for (int j = n - 1; j >= 0; j--) {
            B[C[cifra(a[j], 10, d)] - 1] = a[j];
            C[cifra(a[j], 10, d)]--;
        }

        Array.Copy(B, a, n);
    }

    static void Es9() {
        const int rows = 3;
        const int cols = 3;
        string[][] grid = new string[rows][];
        InitBoard(grid, rows, cols);

        string[] players = ["X", "O"];

        int p = 0;
        int currentRow = -1;
        int currentCol = -1;
        bool endGame = false;
        int moves = 0;

        while (!endGame) {
            int input = -1;
            bool validInput = false;

            // inserimento input
            while (!validInput) {
                PrintBoard(grid, players[p]);

                Console.WriteLine("""

                                  Scegli una cella in cui inserire il tuo simbolo (X oppure O).
                                  Digita la posizione [1-9]:
                                  """);

                if (!int.TryParse(Console.ReadKey().KeyChar.ToString(), out input)) continue;
                if (input < 1 || input > 9) continue;

                currentRow = (input - 1) / 3;
                currentCol = (input - 1) % 3;

                if (grid[currentRow][currentCol] != " ") continue;

                validInput = true;
            }

            grid[currentRow][currentCol] = players[p];
            moves++;

            // controllo vittoria
            string player = players[p];

            // hard-coded... sono solo 8 combinazioni non serve scorrere una matrice quadrata 3x3, evito controlli inutili
            endGame =
                (grid[currentRow][0] == player && grid[currentRow][1] == player &&
                 grid[currentRow][2] == player) || // orizzontale
                (grid[0][currentCol] == player && grid[1][currentCol] == player &&
                 grid[2][currentCol] == player) || // verticale
                (grid[0][0] == player && grid[1][1] == player && grid[2][2] == player) || // diagonale
                (grid[0][2] == player && grid[1][1] == player && grid[2][0] == player);

            if (!endGame && moves == 9) {
                PrintBoard(grid, player);
                Console.WriteLine("Avete Pareggiato!");

                string ans;
                do {
                    Console.WriteLine("\n\nVuoi rigiocare? [Y/N]");
                    ans = Console.ReadLine().ToLower();
                } while (ans != "y" && ans != "n");

                if (ans == "y") {
                    InitBoard(grid, rows, cols);
                    endGame = false;
                    moves = 0;
                    p = 1;
                }
                else {
                    endGame = true;
                }
            }
            else if (endGame) {
                PrintBoard(grid, player);
                Console.WriteLine($"Il player: {player} HA VINTO!");
                string ans;
                do {
                    Console.WriteLine("\n\nVuoi rigiocare? [Y/N]");
                    ans = Console.ReadLine().ToLower();
                } while (ans != "y" && ans != "n");

                if (ans == "y") {
                    InitBoard(grid, rows, cols);
                    endGame = false;
                    moves = 0;
                    p = 1;
                }
            }

            // cambio giocatore
            if (!endGame) p = p == 0 ? 1 : 0;
        }
    }

    static void InitBoard(string[][] grid, int rows, int cols) {
        for (int i = 0; i < rows; i++) {
            grid[i] = new string[cols];
        }

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                grid[i][j] = " ";
            }
        }
    }

    static void PrintBoard(string[][] grid, string currentPlayer) {
        Console.Clear();
        Console.WriteLine($"TURNO DEL GIOCATORE: {currentPlayer}\n");

        for (int i = 0; i < grid.Length; i++) {
            Console.Write("  ");

            for (int j = 0; j < grid[i].Length; j++) {
                Console.Write($" {grid[i][j] ?? " "} ");

                if (j < grid[i].Length - 1) Console.Write("|");
            }

            Console.WriteLine();

            if (i < grid.Length - 1) {
                Console.WriteLine("  ---+---+---");
            }
        }

        Console.WriteLine();
    }
}

class Heap {
    private int[] heap;
    private int heapSize;

    public int Length => heap.Length;
    public int HeapSize => heapSize;

    public Heap(int[] a) {
        heap = (int[])a.Clone();
        heapSize = heap.Length;
        BuildMaxHeap();
    }

    private int Parent(int i) {
        return (i - 1) / 2;
    }

    private int Left(int i) {
        return 2 * i + 1;
    }

    private int Right(int i) {
        return 2 * i + 2;
    }

    public void MaxHeapify(int i) {
        // ricorsivamente va ad analizzare 3 nodi insieme, nodo in posizione i, e i suoi figli
        // si va a fare un confronto e vedere se i figli sono sono piu grandi del padre in quel caso viene sostituito il figlio con il padre e richiamato MaxHeapfy, in questo modo si riorganizzano nell albero i nodi
        int l = Left(i);
        int r = Right(i);
        int massimo = i;

        if (l < heapSize && heap[l] > heap[massimo]) {
            massimo = l;
        }

        if (r < heapSize && heap[r] > heap[massimo]) {
            massimo = r;
        }

        if (massimo != i) {
            (heap[i], heap[massimo]) = (heap[massimo], heap[i]);
            MaxHeapify(massimo);
        }
    }

    public void BuildMaxHeap() {
        heapSize = heap.Length;

        for (int i = heap.Length / 2 - 1; i >= 0; i--) {
            MaxHeapify(i);
        }
    }

    public void Swap(int i, int j) {
        (heap[i], heap[j]) = (heap[j], heap[i]);
    }

    public void DecreaseHeapSize() {
        if (heapSize > 0) {
            heapSize--;
        }
    }

    public int[] ToArray() {
        return (int[])heap.Clone();
    }
}