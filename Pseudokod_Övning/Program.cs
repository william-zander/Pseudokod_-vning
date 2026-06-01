namespace Pseudokod_Övning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Välkommen till \"11 Övningar\"!");
            One_OddOrEven();
            Two_HigherLower();
            Three_FiftyIntegers();
            Four_Temperature();
            Five_HighestNumber();
            Six_BinarySearch();
            Seven_ListsOfNumbers();
            Eight_SelectionSort();
            Nine_CountVowels();
            Ten_PrimeNumbers();
            Eleven_AddFromList();
        }
        private static void One_OddOrEven()
        {
            Console.WriteLine("\n1. En undersökning om ett tal är udda eller jämt.");
            Console.Write("Skriv in ett heltal: ");
            if (int.TryParse(Console.ReadLine(), out int NumberOne))
            {
                if (NumberOne % 2 == 0) Console.WriteLine($"{NumberOne} är ett jämt tal.");
                else Console.WriteLine($"{NumberOne} är ett udda tal.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }
        private static void Two_HigherLower()
        {
            Console.WriteLine("\n2. Ett test för att se vilket av två tal som är störst.");
            Console.Write("Skriv in det första heltalet: ");

            if (int.TryParse(Console.ReadLine(), out int NumberOne))
            {
                Console.Write("Skriv in det andra heltalet: ");
                if (int.TryParse(Console.ReadLine(), out int NumberTwo))
                {
                    if (NumberOne > NumberTwo) Console.WriteLine($"{NumberOne} är större än {NumberTwo}.");
                    else if (NumberOne < NumberTwo) Console.WriteLine($"{NumberOne} är mindre än {NumberTwo}.");
                    else Console.WriteLine($"{NumberOne} och {NumberTwo} är lika.");
                }
                else Console.WriteLine("Vänligen skriv in ett heltal.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }
        private static void Three_FiftyIntegers()
        {
            int summa = 0;
            int N = 1;
            if (N <= 50)
            {
                summa += N;
                N++;
            }
        }
        private static void Four_Temperature()
        {
            Console.WriteLine("\n4. En undersökning som visar medeltempraturen på olika tempraturer du ger.");
            Console.Write("Ange första tempraturen: ");
            double tempratur1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ange andra tempraturen: ");
            double tempratur2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ange tredje tempraturen: ");
            double tempratur3 = Convert.ToDouble(Console.ReadLine());

            double Temp_medelvärde = (tempratur1 + tempratur2 + tempratur3) / 3;
            Console.WriteLine("Medelvärdet är: " + Temp_medelvärde);
        }
        private static void Five_HighestNumber()
        {
            Console.WriteLine("\n5. En undersökning som visar de största av två talet som ges.");
            Console.Write("Ange första talet: ");
            double tal1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Ange andra talet: ");
            double tal2 = Convert.ToDouble(Console.ReadLine());
            if (tal1 > tal2)
            {
                Console.WriteLine("Det största talet är: " + tal1);
            }
            else if (tal2 > tal1)
            {
                Console.WriteLine("Det största talet är: " + tal2);
            }
            else
            {
                Console.WriteLine("Talen är lika stora.");
            }
        }
        private static void Six_BinarySearch()
        {
            Console.WriteLine("\n6. En sökalgoritm, som tar en lista på 20 nummer och letar efter ett önskat nummer i den.");
            Console.Write("Skriv in ett heltal för att söka efter i listan: ");

            if (int.TryParse(Console.ReadLine(), out int SearchedNumber))
            {
                int[] array = { 2, 3, 7, 8, 10, 13, 14, 17, 18, 20 };
                int start = 0;
                int end = array.Length - 1;

                bool matched = false;

                while (start <= end)
                {
                    int middle = start + (end - start) / 2;
                    if (array[middle] == SearchedNumber) matched = true;
                    if (array[middle] < SearchedNumber) start = middle + 1;
                    else end = middle - 1;
                }

                if (matched) Console.WriteLine($"Talet {SearchedNumber} finns i listan.");
                else Console.WriteLine("Talet finns inte i listan.");
            }
            else Console.WriteLine("Vänligen skriv in ett heltal.");
        }
        private static void Seven_ListsOfNumbers()
        {
            Console.WriteLine("\n7. Från en lista med nummer väljs här enbart de jämna ut.");
            Console.WriteLine("Ange tal separerade med mellanslag:");
            string input = Console.ReadLine();
            int[] tal = input.Split(' ')
                             .Select(int.Parse)
                             .ToArray();
            Console.WriteLine("Jämna tal:");
            foreach (int nummer in tal)
            {
                if (nummer % 2 == 0)
                {
                    Console.WriteLine(nummer);
                }
            }
        }
        private static void Eight_SelectionSort()
        {
            Console.WriteLine("\n8. En sorteringsalgoritm: Seclection Sort. Den tar en osorterad lista med nummer, och gör den sorterad.");
            Console.WriteLine("Ange tal separerade med mellanslag:"); 
            string input = Console.ReadLine();

            int[] tal = Array.ConvertAll(input.Split(' '), int.Parse);

            // Sortering
            for (int i = 0; i < tal.Length - 1; i++)
            {
                for (int j = i + 1; j < tal.Length; j++)
                {
                    if (tal[i] > tal[j])
                    {
                        int temp = tal[i];
                        tal[i] = tal[j];
                        tal[j] = temp;
                    }
                }
            }
            Console.WriteLine("Talen i storleksordning:");
            foreach (int t in tal)
            {
                Console.Write(t + " ");
            }
        }
        private static void Nine_CountVowels()
        {
            Console.WriteLine("\n9. Denna metod tar ut alla vokaler i en mening, och visar upp enbart dem.");
            Console.Write("skriv en mening.");
            string Mening = Console.ReadLine();
            Mening = Mening.ToLower();
            int Nummer_vokaler = 0;
            foreach (char C in Mening)
            {
              if ("aeiouåäö".Contains (C))
              {
                    Nummer_vokaler++;
              }
            }
            Console.WriteLine($"antal vokaler är{Nummer_vokaler}");
        }
        private static void Ten_PrimeNumbers()
        {
            Console.WriteLine("\n10. Kontroll av ett heltal är ett primtal eller inte");
            Console.WriteLine("Ge dit nummer");
            int tal = int.Parse(Console.ReadLine());
            bool primtal = true;

            if (tal < 2)
            {
                primtal = false;
            }
            else
            {
                for (int i = 2; i < tal; i++)
                {
                    if (tal % i == 0)
                    {
                        primtal = false;
                        break;
                    }
                }
            }
            if (primtal)
            {
                Console.WriteLine(tal + " är ett primtal.");
            }
            else
            {
                Console.WriteLine(tal + " är inte ett primtal.");
            }
        }
        
        private static void Eleven_AddFromList()
        {
            Console.WriteLine("\n11. Metoden söker igenom en lista med tal, och försöker hitta två som kan adderas till ett valfritt måltal");
            Console.WriteLine("Ange tal i arrayen separerade med mellanslag:");
            int[] tal = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            Console.Write("Ange måltal: ");
            int maltal = int.Parse(Console.ReadLine());
            bool hittad = false;

            for (int i = 0; i < tal.Length; i++)
            {
                for (int j = i + 1; j < tal.Length; j++)
                {
                    if (tal[i] + tal[j] == maltal)
                    {
                        Console.WriteLine($"Hittade: {tal[i]} + {tal[j]} = {maltal}");
                        hittad = true;
                    }
                }
            }
            if (!hittad)
            {
                Console.WriteLine("Det finns inga två tal som adderas till måltalet.");
            }
        }
    }
}

