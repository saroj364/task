// See https://aka.ms/new-console-template for more information

class Program
{
    static void Main(string[] args)
    {
        
        int[] favoriteNumbers = { 25, 7, 42, 18, 99 };

        Console.WriteLine("=== Original Array ===");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine($"Element {i}: {favoriteNumbers[i]}");
        }

     
        Array.Sort(favoriteNumbers);

        Console.WriteLine("\n=== Sorted Array (Ascending) ===");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine($"Element {i}: {favoriteNumbers[i]}");
        }

    
        Array.Reverse(favoriteNumbers);

        Console.WriteLine("\n=== Reversed Array (Descending) ===");
        for (int i = 0; i < favoriteNumbers.Length; i++)
        {
            Console.WriteLine($"Element {i}: {favoriteNumbers[i]}");
        }

      
        int searchNumber = 42;
        int index = Array.IndexOf(favoriteNumbers, searchNumber);

        Console.WriteLine("\n=== Searching for a Number ===");
        if (index != -1)
            Console.WriteLine($"Number {searchNumber} found at index {index}");
        else
            Console.WriteLine($"Number {searchNumber} not found in the array.");
    }
}

