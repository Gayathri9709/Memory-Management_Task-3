using System.Runtime.InteropServices;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {
        //ToDo implementera 
        SeedProducts();

        bool running = true;

       do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
                    break;

                case MenuConstants.Exit:
                    running = false;
                    break;

                default:
                    Console.WriteLine("Felaktigt val.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
            Console.ReadKey();
            Console.Clear();
        }
        while(running);
    }

    static void PrintMenu()
    {
        Console.WriteLine(MenuConstants.Title);
        Console.WriteLine();

        foreach (MenuItem item in MenuConstants.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();
    }

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        products["KAF"] =
            new Product ("KAF", "Kaffe", 15, 20);
        products["TE"] =
            new Product ("TE", "Te", 12, 25);
        products["BUL"] =
            new Product ("BUL", "Buller", 18, 30);
        products["MCK"] =
            new Product ("MCK", "Macka", 35, 15);
        products["MJ"] =
            new Product("MJ", "Mjölk", 25, 20);
        products["BR"] =
            new Product("BR", "Bröd", 30, 25);
        products["OS"] =
            new Product("OS", "Ost", 28, 30);
        products["JU"] =
            new Product("JU", "Juice", 26, 15);
        products["SM"] =
            new Product("SM", "Smör", 30, 15);
        products["RI"] =
            new Product("RI", "Rise", 50, 25);

    }

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");
        decimal total = 0;
        foreach (KeyValuePair<string, Product> entry in products)
        {
            Product product = entry.Value;
            Console.WriteLine(product);
            total += product.Price * product.Stock;
        }


        // Fråga:
        // Varför passar Dictionary bra för ett produktregister?
        Console.WriteLine($"Totalt lagervärde: {total:C}");
        // Svara:Dictionary ger snabb uppslagning av produkter via en unik produktkod (nyckel).

    }

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");
        string code = ReadLine.Trim().ToUpperInvariant();
        if (products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine($"Produkten hittades inte.");
            // Svara:TryGetValue undiver keyNotFound Exception om nycklen saknas.
        }
    }


    static void AddProduct()
    {
        Console.WriteLine("Productkod: ");
        String code = ReadLine.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code) || products.ContainsKey(code))
            {
                Console.WriteLine("Ogiltig eller redan använd productkod.");
                return;
            }
            Console.Write("Namn: ");
            string name = ReadLine.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Namn krävs.");
                return;
            }
            // ReadDecimal and  ReadInt are provided by the starter projects InputHelpers class.
            decimal price = InputHelpers.ReadDecimal("Pris: ");
            int stock = InputHelpers.ReadInt("Lagersaldo: ");
            if (price < 0 || stock < 0)
            {
                Console.WriteLine("Negative värden är inte tillåtna.");
                return;
            }
            Product product = new Product(code, name, price, stock);
            products.Add(code, product);
            logMessages.Add($"produkt tillagd: {code} ({name})");

            // Fråga:
            // Vad är nyckeln och vad är värdet i products?
            Console.WriteLine("Producten har lagts till.");
            // Svara:Nyckeln är produktkoden (string) och värdet är Product-objektet.
     }

        static void ChangeStock()
         {
        Console.WriteLine("Productkod: ");
        string code = Console.ReadLine()?.Trim().ToUpperInvariant() ?? string.Empty;
        if (!products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine("Produkten hittades inte.");
            return;
        }
        int newStock = InputHelpers.ReadInt("Nytt lagersaldo: ");
        if (newStock < 0)
        {
            Console.WriteLine("Ogiltigt lagersaldo.");
            return;
        }
        int olsdStock = product.Stock;
        product.Stock = newStock; // product should also validate its stock setter.
        logMessages.Add($"Lagersaldo ändrat för {code}: {olsdStock} -> {newStock}");
        Console.WriteLine("Lagersaldo uppdaterat.");

        }

    static decimal GetPriceBad(string code)
    {
        if (code == "KAF")
        {
            return 15;
        }
        else if (code == "TE")
        {
            return 12;
        }
        else if (code == "BUL")
        {
            return 18;
        }
        else if (code == "MCK")
        {
            return 35;
        }
        else
        {
            return -1;
        }
    }

    static decimal GetPriceBetter(string code)
    {
            var prices = new Dictionary<string, decimal>
        {
            ["KAF"] = 15,
            ["TE"] = 12,
            ["BUL"] = 18,
            ["MCK"] = 35
        };
            // en ny product kräver bara en ny post, inte ytterligare if/else-satser.
            return prices.TryGetValue(code, out decimal price) ? price : -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
    {
        Console.WriteLine("kundens namn: ");
        string name = ReadLine.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Namn krävs.");
            return;
        }
        Customer customer = new Customer(name);
        customerQueue.Enqueue(customer);

        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine($"{name} är på plats {customerQueue.Count} i kön.");
        logMessages.Add($"kund tillgad i kö: {name}");
        // FIFO: First In, First OUt.
    }

    static void ServeNextCustomer()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("kön är tom.");
            return;
        }
        Customer customer = customerQueue.Dequeue();

        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine($"Betjänade: {customer.Name}");
        logMessages.Add($"kund betjänad: {customer.Name}");
        // Queue betjänar äldsta kunden först, till skillnad från stack.
    }

    static void PrintCustomerQueue()
    {
        Console.WriteLine("=== Kundkö ===");
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("kön är tom).");
            return;
        }
        int position = 1;
        foreach (Customer customer in customerQueue)
            {
            //check the Customer class for the actual arrival time property nmae.
            // A reflection fallback avoids assuming a property that may not exist.

            var type = customer.GetType();
            var property = type.GetProperty("ArrivalTime") ?? type.GetProperty("JoinedAt") ?? type.GetProperty("Timestamp") ?? type.GetProperty("EnqueuedAt");
            object? timestamp = property?.GetValue(customer);

            Console.WriteLine($"{position++}. {customer.Name}" + (timestamp is DateTime date ? $" ({date:yyyy-MM-dd HH:mm})" : ""));
        }
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
    {
        if (customerQueue.Count == 0)
        {
            Console.WriteLine("Ingen kund i kön.");
            return;
        } 
        Customer customer = customerQueue.Peek();
        string code = ReadLine.Trim().ToUpperInvariant();
        if(!products.TryGetValue(code, out Product? product))
        {
            Console.WriteLine("Produkten hittades inte.");
            return;
        }
        if (product.Stock <= 0)
        {
            Console.WriteLine("Produkten är slut i lager.");
            return;
        }
        //Sale's constructor was not included in the uploaded files.
        //Replace this line if your sale constructor has a different signature.

        Sale sale = new Sale(product.Code, product.Name, product.Price, customer.Name);
        product.Stock--;
        saleHistory.Push(sale);
        logMessages.Add($"Sålde {code} till {customer.Name}");
        Console.WriteLine($"Försäljning klar: {product.Name} till {customer.Name}");

        // kunden lämnas kvar i kön så att flera köp göras;
        // använd 'Betjäna nästa kund' för att avsluta kundens tur.
        // Stack gör det möjligt att ångra senaste försaljningen först.
    }

    static void UndoLastSale()
    {
        if (saleHistory.Count == 0)
        {
            Console.WriteLine("Ingen försäljning att ångra.");
            return;
        }
        Sale last = saleHistory.Peek();
        if (!products.TryGetValue(last.ProductCode, out Product? product)) 
        {
        Console.WriteLine("Producten finns inte längre; kan inte ångra.");
            return;
        }
        saleHistory.Pop();
        product.Stock++;
        logMessages.Add($"Ångrade försäljning: {last.ProductCode}");

        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine($"Ångrade senaste försäljningen: {last.ProductCode}");
        // LIFO: Last In, First Out.
    }

    static void ReverseTextLab()
    {
        Console.WriteLine("=== Stack-labb: vänd text ===");
        Console.WriteLine("Skriv text: ");
        string text = ReadLine;
        Stack<char> chars = new Stack<char>();
        foreach (char c in text) chars.Push(c);
        Console.WriteLine("Balänges: ");
        while (chars.Count > 0) Console.Write(chars.Pop());
        Console.WriteLine(); 
    }

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }
            foreach (string message in logMessages)
            Console.WriteLine(message);
            // List växer dynamist och bevarar loggmeddelandenas ordning.
        }

    static void ListLab()
    {
        Console.WriteLine("=== List-labb ===");

        List<string> shoppingList = new List<string>();

        PrintListInfo(shoppingList, "Start");

        shoppingList.Add("Mjölk");
        PrintListInfo(shoppingList, "Efter Mjölk");

        shoppingList.Add("Bröd");
        PrintListInfo(shoppingList, "Efter Bröd");

        shoppingList.Add("Smör");
        PrintListInfo(shoppingList, "Efter Smör");

        shoppingList.Add("Ost");
        PrintListInfo(shoppingList, "Efter Ost");

        shoppingList.Add("Yoghurt");
        PrintListInfo(shoppingList, "Efter Yoghurt");

        shoppingList.Remove("Smör");
        PrintListInfo(shoppingList, "Efter Remove");

        string[] extra = { "Äpplen", "Bananer", "Ris", "kaffe" };
        for (int i = 0; i < extra.Length; i++)
        shoppingList.Add(extra[i]);
        foreach (string item in shoppingList)


            // Fråga 1:
            // Vad betyder Count?
            // Fråga 2:
        // Vad betyder Capacity?
        // Fråga 3:
        // Varför ökar inte Capacity med exakt 1 varje gång?
        // Fråga 4:
        // Minskar Capacity automatiskt när element tas bort?
        Console.WriteLine(item);
        
        // Svara: Count = antal element; Capacity = tillgängliga platser i intern array.
        // Capacity väker i större steg för att minska omallokeringar.
        // Remove minskar Count, men normalt inte Capacity.
    }

    static void PrintListInfo(List<string> list, string message)
    {
        Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
    }

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
    {
        Console.WriteLine("=== Array-labb ===");

        string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];
        for (int i = 0; i < weekdays.Length; i++)
        {
            Console.WriteLine(weekdays[i]);
        }
        foreach (string day in weekdays)
        {
            Console.WriteLine(day);
        }

        // Fråga 1:
        // När passar en array bättre än en List?
        Console.WriteLine("Svar 1: Array passar när antalet element är fast.");

        // Fråga 2:
        // Vad händer om du försöker skriva weekdays[5]?
        Console.WriteLine("Svar 2: weekdays[5] ger ett IndexOutOfRangeException (giltiga index: 0-4)");

        // Fråga 3:
        // Varför måste arrayens storlek anges från början?
        Console.WriteLine("Svar 3: En arrays längd kan inte ändras efter att den har skapats.");
    }

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //ToDo: Skriv koden för CountWords
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // TODO:
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.

        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
    {
        Console.WriteLine("=== Kontrollera parenteser ===");

        // Testfall att prova:
        // ([{}])                         true
        // ({)}                           false
        // List<int> lista = new();       true
        // (]                             false
        // ((()))                         true
        // (()                            false
        // (                              false
        // )                              false
        Console.WriteLine("Skriv en kodrad eller parentessträng:");
        string input = ReadLine;

        //ToDo skriv koden för CheckParantheses
        bool isCorrect = CheckParentheses(input);

        if (isCorrect)
        {
            Console.WriteLine("Strängen är välformad.");
        }
        else
        {
            Console.WriteLine("Strängen är INTE välformad.");
        }

        
    }

    static bool CheckParentheses(string text)
    {
        // TODO:
        // Använd en Stack<char> och en Dictionary<char, char>.
        //
        // Tips Dictionary:
        // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
        // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
        //
        // Tips Stack:
        // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
        // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
        //
        // Fråga:
        // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
        Console.WriteLine("Svar: TODO - skriv ditt svar här");

        return false;
    }

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: TODO - skriv ditt svar här");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: TODO - skriv ditt svar här");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: TODO - skriv ditt svar här");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // TODO:
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        // Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        // Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        // Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        // Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        // Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        // Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        // Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: TODO - skriv ditt svar här");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: TODO - skriv ditt svar här");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: TODO - skriv ditt svar här");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: TODO - skriv ditt svar här");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6

        return 0;
    }

    static int IterativeEven(int n)
    {
        // TODO:
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6

        return 0;
    }

    static int FactorialRecursive(int n)
    {
        // TODO:
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).

        return 0;
    }

    static int SumRecursive(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15

        return 0;
    }

    static int SumIterative(int n)
    {
        // TODO:
        // Summera alla tal från 1 till n med en loop.

        return 0;
    }

    static int FibonacciRecursive(int n)
    {
        // TODO:
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).

        return 0;
    }

    static int FibonacciIterative(int n)
    {
        // TODO:
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.

        return 0;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        // TODO:
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?

        return 0;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // TODO:
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

        Console.WriteLine("TODO: Implementera SaveLogToFile.");
    }

    #endregion
    }
    

