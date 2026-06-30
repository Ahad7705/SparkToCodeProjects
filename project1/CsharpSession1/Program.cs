using System;

namespace CsharpSession1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ====================================
            // Input & Output
            // ====================================

            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Hello " + name);


            ////////////////////////////////////////////////////////

            // ====================================
            //  Arithmetic Operators
            // ====================================

            Console.Write("Enter first number: ");
            int firstNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            int secondNumber = int.Parse(Console.ReadLine());

            Console.WriteLine("Addition = " + (firstNumber + secondNumber));
            Console.WriteLine("Subtraction = " + (firstNumber - secondNumber));
            Console.WriteLine("Multiplication = " + (firstNumber * secondNumber));
            Console.WriteLine("Division = " + (firstNumber / secondNumber));

            ////////////////////////////////////////////////////////

            // ====================================
            // If-Else
            // ====================================

            Console.Write("Enter your degree: ");
            int degree = int.Parse(Console.ReadLine());

            if (degree >= 50)
            {
                Console.WriteLine("You Passed");
            }
            else
            {
                Console.WriteLine("You Failed");
            }
        }
    }
}