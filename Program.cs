using System;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number1 :");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Enter Operator: ");
            String op=Console.ReadLine();
            Console.WriteLine("Enter number2 :");
            double num2 = Convert.ToDouble(Console.ReadLine());

            switch (op)
            {
                case "+":
                    Console.WriteLine(num1 + num2);
                    break;

                case "-":
                    Console.WriteLine(num1 - num2);
                    break;

                case "*":
                    Console.WriteLine(num1 * num2);
                    break;

                case "/":
                    if (num2 != 0)
                        Console.WriteLine(num1 / num2);
                    else
                        Console.WriteLine("cant divie by zero");
                    break;

                default:
                    Console.WriteLine("invalid");
                    break;
            }

        }   
    }
}