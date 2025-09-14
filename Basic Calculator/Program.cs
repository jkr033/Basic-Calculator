using System;

namespace BasicCalculator
{

    public class Calculations
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Multiply(int a, int b)
        {
            return a * b;
        }

        public int Divide(int a, int b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("You cannot divide by zero..");
            }
            return a / b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 0;
            int num2 = 0;
            int res = 0;

            Calculations calc = new Calculations();

            Console.WriteLine("Type the first number and press Enter:");
            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Type the second number and press Enter:");
            num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Choose a mathematical operation from the list:");
            Console.WriteLine("+ - Add");
            Console.WriteLine("- - Subtract");
            Console.WriteLine("* - Multiply");
            Console.WriteLine("/ - Divide");
            Console.Write("Your option: ");

            switch (Console.ReadLine())
            {
                case "+":
                    res = num1 + num2;
                    Console.WriteLine($"Your result is: {num1} + {num2} = " + res);
                    break;

                case "-":
                    res = num1 - num2;
                    Console.WriteLine($"Your result is: {num1} - {num2} = " + res);
                    break;

                case "*":
                    res = num1 * num2;
                    Console.WriteLine($"Your result is: {num1} * {num2} = " + res);
                    break;

                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Division by zero is not allowed.");
                        break;
                    }
                    res = num1 / num2;
                    Console.WriteLine($"Your result is: {num1} / {num2} = " + res);
                    break;

                default:
                    Console.WriteLine("Invalid option! Please choose a valid operation.");
                    break;
            }

            Console.ReadKey();
        }
    }
}
