using System;

class Program
{
    static void Main(string[] args)
    {
       bool isTrue = true;

       while (isTrue)
        {
           Console.WriteLine();
           Console.Write("Enter a number: ");
           int number = Convert.ToInt32(Console.ReadLine());

           Console.WriteLine("========= Multiplication Table =========");

           for (int i = 1; i <= 10; i++)
           {
            Console.WriteLine($"{number} * {i} = {number * i}");
           }

           Console.WriteLine("========================================"); 
        }
    }
}