using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    internal class Calculator
    {
        private double FirstNum { get; set; }
        private double SecondNum { get; set; }
        private string MathOperator { get; set; } = "";
        public Calculator() { }

        public void Run()
        {
            while (true)
            {
                double first = this.GetFirstNum();
                string op = this.GetOperator();
                double second = this.GetSecondNum();

                double result = this.GetResult(first, second, op);
                Console.WriteLine($"Your result is {result}");

                Console.WriteLine("Press any key to continue or 'Esc' to quit");
                ConsoleKey key = Console.ReadKey().Key;
                if (key == ConsoleKey.Escape) break;
            }
        }

        public double GetFirstNum()
        {
            while (true) {
                Console.WriteLine("Please, enter the first number:");

                try
                {
                    FirstNum = Convert.ToDouble(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return FirstNum;
            }
        }

        public double GetSecondNum()
        {
            while (true)
            {
                Console.WriteLine("Please, enter the second number:");

                try
                {
                    SecondNum = Convert.ToDouble(Console.ReadLine());
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    continue;
                }
                return SecondNum;
            }
        }

        public string GetOperator()
        {
            while (true) {
                Console.WriteLine("Please, choose operation ('+', '-', '*', '/'):");

                MathOperator = Console.ReadLine() switch
                {
                    "+" => "+",
                    "-" => "-",
                    "*" => "*",
                    "/" => "/",
                    _ => ""
                };

                if (MathOperator == "") continue;

                return MathOperator;
            }
        }

        public double GetResult(double first, double second, string op) {
            if (op == "+")
            {
                return first + second;
            }
            else if (op == "-")
            {
                return second - first;
            }
            else if (op == "*")
            {
                return first - second;
            }
            else if (op == "/")
            {
                if (second == 0)
                {
                    Console.WriteLine("You can't divide by zero!");
                }
                else
                {
                    return first / second;
                }
            }

            return double.PositiveInfinity;
            
        }
    }
}
