using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sfarotdigitaliot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a number to display: ");
            string number = Console.ReadLine();

            Console.Write("Enter size (odd number 3-9): ");
            int size = int.Parse(Console.ReadLine());

            if (size % 2 == 0 || size < 3 || size > 9)
            {
                Console.WriteLine("Invalid size.");
                return;
            }

            PrintNumberDigital(number, size);
        }

        static void PrintNumberDigital(string number, int size)
        {
            for (int row = 0; row < size; row++)
            {
                foreach (char digit in number)
                {
                    PrintDigitRow(digit, row, size);
                    Console.Write("  ");
                }
                Console.WriteLine();
            }
        }

        static void PrintDigitRow(char digit, int row, int size)
        {
            int mid = size / 2;
            bool[] segments = GetSegments(digit);

            for (int col = 0; col < size; col++)
            {
                bool isFull = false;

                if (row == 0 && segments[0])
                {
                    isFull = true;
                }
                if (row == mid && segments[1])
                {
                    isFull = true;
                }
                if (row == size - 1 && segments[2])
                {
                    isFull = true;
                }
                if (col == 0 && row < mid && segments[3])
                {
                    isFull = true;
                }
                if (col == 0 && row > mid && segments[4])
                {
                    isFull = true;
                }
                if (col == size - 1 && row < mid && segments[5])
                {
                    isFull = true;
                }
                if (col == size - 1 && row > mid && segments[6])
                {
                    isFull = true;
                }

                if (isFull)
                {
                    Console.Write("█");
                }
                else
                {
                    Console.Write(" ");
                }
            }
        }

        static bool[] GetSegments(char d)
        {
            if (d == '0')
            {
                return new bool[] { true, false, true, true, true, true, true };
            }
            if (d == '1')
            {
                return new bool[] { false, false, false, false, false, true, true };
            }
            if (d == '2')
            {
                return new bool[] { true, true, true, false, true, true, false };
            }
            if (d == '3')
            {
                return new bool[] { true, true, true, false, false, true, true };
            }
            if (d == '4')
            {
                return new bool[] { false, true, false, true, false, true, true };
            }
            if (d == '5')
            {
                return new bool[] { true, true, true, true, false, false, true };
            }
            if (d == '6')
            {
                return new bool[] { true, true, true, true, true, false, true };
            }
            if (d == '7')
            {
                return new bool[] { true, false, false, false, false, true, true };
            }
            if (d == '8')
            {
                return new bool[] { true, true, true, true, true, true, true };
            }
            if (d == '9')
            {
                return new bool[] { true, true, true, true, false, true, true };
            }
            return new bool[7];
        }
    }
}
