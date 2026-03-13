using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Execute multiplication and print results
            int num1 = 6;
            int num2 = 7;
            int result = Multiply(num1, num2);
            Console.WriteLine($"{num1} * {num2} = {result}");

            // 2. Ask for name, store it, and execute welcome
            Console.Write("Enter your name: ");
            string userName = Console.ReadLine();
            WelcomeUser(userName);

            // 3. Execute farewell
            Farewell();
        }

        // Method to multiply two integers
        static int Multiply(int a, int b)
        {
            return a * b;
        }

        // Method to welcome the user
        static void WelcomeUser(string name)
        {
            Console.WriteLine($"Hello, {name}! It is nice to meet you!");
        }

        // Method to say farewell
        static void Farewell()
        {
            Console.WriteLine("Have a fantastic day!");
        }
    }



}
