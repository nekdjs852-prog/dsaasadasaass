using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

enum Season
{
    Winter,
    Spring,
    Summer,
    Autumn
}

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nChoose a task:");
            Console.WriteLine("1. Name and age + 5 years");
            Console.WriteLine("2. Sum, difference, product");
            Console.WriteLine("3. Check even number");
            Console.WriteLine("4. Maximum of three numbers");
            Console.WriteLine("5. Check range [10;50]");
            Console.WriteLine("6. Numbers from 1 to N");
            Console.WriteLine("7. Sum of numbers from 1 to N");
            Console.WriteLine("8. Even numbers from 1 to 100");
            Console.WriteLine("9. Fill array of 10 numbers and print");
            Console.WriteLine("10. Minimum of array");
            Console.WriteLine("11. Sum of array");
            Console.WriteLine("12. Method: sum of two numbers");
            Console.WriteLine("13. Method: prime number check");
            Console.WriteLine("14. Method: square of number");
            Console.WriteLine("15. Method: swap via ref");
            Console.WriteLine("16. Day of week via switch");
            Console.WriteLine("17. Enum of seasons");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            int choice = int.Parse(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 5: Task5(); break;
                case 6: Task6(); break;
                case 7: Task7(); break;
                case 8: Task8(); break;
                case 9: Task9(); break;
                case 10: Task10(); break;
                case 11: Task11(); break;
                case 12: Task12(); break;
                case 13: Task13(); break;
                case 14: Task14(); break;
                case 15: Task15(); break;
                case 16: Task16(); break;
                case 17: Task17(); break;
                case 0: return;
            }
        }
    }

    static void Task1()
    {
        Console.Write("Enter your name: ");
        string name = Console.ReadLine();

        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        Console.WriteLine($"Hello, {name}. In 5 years you will be {age + 5}.");
    }

    static void Task2()
    {
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"Sum: {a + b}");
        Console.WriteLine($"Difference: {a - b}");
        Console.WriteLine($"Product: {a * b}");
    }

    static void Task3()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine(n % 2 == 0 ? "Even" : "Odd");
    }

    static void Task4()
    {
        Console.Write("Enter number 1: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter number 2: ");
        int b = int.Parse(Console.ReadLine());

        Console.Write("Enter number 3: ");
        int c = int.Parse(Console.ReadLine());

        int max = a;
        if (b > max) max = b;
        if (c > max) max = c;

        Console.WriteLine($"Maximum: {max}");
    }

    static void Task5()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine(n >= 10 && n <= 50 ? "Yes, inside range" : "No, outside range");
    }

    static void Task6()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"Numbers from 1 to {n}:");
        for (int i = 1; i <= n; i++)
        {
            Console.WriteLine(i);
        }
    }

    static void Task7()
    {
        Console.Write("Enter N: ");
        int n = int.Parse(Console.ReadLine());

        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }

        Console.WriteLine($"Sum from 1 to {n} = {sum}");
    }

    static void Task8()
    {
        Console.WriteLine("Even numbers from 1 to 100:");
        for (int i = 2; i <= 100; i += 2)
        {
            Console.WriteLine(i);
        }
    }

    static void Task9()
    {
        Console.WriteLine("Enter 10 numbers:");
        int[] arr = new int[10];

        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Element {i + 1}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        Console.WriteLine("Array elements:");
        foreach (int x in arr)
        {
            Console.WriteLine(x);
        }
    }

    static void Task10()
    {
        int[] arr = ReadArray();

        int min = arr[0];
        foreach (int x in arr)
        {
            if (x < min) min = x;
        }

        Console.WriteLine($"Minimum element: {min}");
    }

    static void Task11()
    {
        int[] arr = ReadArray();

        int sum = 0;
        foreach (int x in arr)
        {
            sum += x;
        }

        Console.WriteLine($"Array sum: {sum}");
    }

    static void Task12()
    {
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine($"Sum = {Sum(a, b)}");
    }

    static void Task13()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine(IsPrime(n) ? "Prime" : "Not prime");
    }

    static void Task14()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());

        Console.WriteLine($"Square = {Square(n)}");
    }

    static void Task15()
    {
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());

        Swap(ref a, ref b);

        Console.WriteLine("After swap:");
        Console.WriteLine($"a = {a}");
        Console.WriteLine($"b = {b}");
    }

    static void Task16()
    {
        Console.Write("Enter day number (1–7): ");
        int day = int.Parse(Console.ReadLine());

        switch (day)
        {
            case 1: Console.WriteLine("Monday"); break;
            case 2: Console.WriteLine("Tuesday"); break;
            case 3: Console.WriteLine("Wednesday"); break;
            case 4: Console.WriteLine("Thursday"); break;
            case 5: Console.WriteLine("Friday"); break;
            case 6: Console.WriteLine("Saturday"); break;
            case 7: Console.WriteLine("Sunday"); break;
            default: Console.WriteLine("No such day"); break;
        }
    }

    static void Task17()
    {
        Season s = Season.Summer;

        Console.WriteLine("Season message:");
        switch (s)
        {
            case Season.Winter: Console.WriteLine("Cold"); break;
            case Season.Spring: Console.WriteLine("Getting warmer"); break;
            case Season.Summer: Console.WriteLine("Hot"); break;
            case Season.Autumn: Console.WriteLine("Getting colder"); break;
        }
    }

    static int[] ReadArray()
    {
        int[] arr = new int[10];

        Console.WriteLine("Enter 10 numbers:");
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Element {i + 1}: ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        return arr;
    }

    static int Sum(int a, int b) => a + b;

    static bool IsPrime(int n)
    {
        if (n < 2) return false;

        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0) return false;
        }

        return true;
    }

    static int Square(int n) => n * n;

    static void Swap(ref int a, ref int b)
    {
        int t = a;
        a = b;
        b = t;
    }
<<<<<<< HEAD
=======
    static void Swap(ref int a, ref int b)
    {
        int t = a;
        a = b;
        b = t;
    }
    static void Swap(ref int a, ref int b)
    {
        int t = a;
        a = b;
        b = t;
    }
    static void Swap(ref int a, ref int b)
    {
        int t = a;
        a = b;
        b = t;
    }
>>>>>>> chmo
}