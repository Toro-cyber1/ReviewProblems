using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter dividend");
        string dividendInput = Console.ReadLine();

        Console.WriteLine("Enter divisor");
        string divisorInput = Console.ReadLine();

        double dividend = double.Parse(dividendInput);
        double divisor  = double.Parse(divisorInput);

        double remainder = dividend % divisor;

        if (remainder == 0)
        {
            Console.WriteLine("Multiples");
        }
        else
        {
            Console.WriteLine("Not multiples");
        }
    }
}