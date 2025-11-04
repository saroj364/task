// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main(string[] args)
    {
     
        byte byteVar = 10;
        short shortVar = 200;
        int intVar = 1000;
        long longVar = 50000L;
        float floatVar = 5.75F;
        double doubleVar = 19.99;
        decimal decimalVar = 1000.50M;
        char charVar = 'A';
        bool boolVar = true;

       
        int number = 42;
        string numberAsString = number.ToString(); 

        string piString = "3.14";
        double piDouble = Convert.ToDouble(piString); 

     
        Console.WriteLine("=== Data Types and Type Conversion ===\n");
        Console.WriteLine($"byte   : {byteVar}");
        Console.WriteLine($"short  : {shortVar}");
        Console.WriteLine($"int    : {intVar}");
        Console.WriteLine($"long   : {longVar}");
        Console.WriteLine($"float  : {floatVar}");
        Console.WriteLine($"double : {doubleVar}");
        Console.WriteLine($"decimal: {decimalVar}");
        Console.WriteLine($"char   : {charVar}");
        Console.WriteLine($"bool   : {boolVar}");

        Console.WriteLine("\n--- Type Conversion ---");
        Console.WriteLine($"Integer to String: \"{numberAsString}\" (Type: {numberAsString.GetType()})");
        Console.WriteLine($"String to Double : {piDouble} (Type: {piDouble.GetType()})");
    }
}

