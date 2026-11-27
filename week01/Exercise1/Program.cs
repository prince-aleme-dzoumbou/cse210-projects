using System;
class Testing
{
    static void Main(string[] args)
    {
        Console.Write("Enter your name: ");
        String name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = Convert.ToInt32(Console.ReadLine()); 

        Console.WriteLine();

        Console.Write("Enter first grade: ");
        double grade1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter second grade: ");
        double grade2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter third grade: ");
        double grade3 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine();

        double total = grade1 + grade2 + grade3;
        double average = total / 3;
        bool passed = average >= 60;
    
        

        Console.WriteLine("========== STUDENT REPORT ==========");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Total Grade: {total}");
        Console.WriteLine($"Average Grade: {average:F2}");
        Console.WriteLine($"{name} has passed: {passed}");

    }
}