using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laborka_2
{
    internal class Program
    {
        static void Main()
        {
            int length = 10;

            Random random = new Random();

            List<int> collection1 = new List<int>();
            List<int> collection2 = new List<int>();

            for (int i = 0; i < length; i++)
            {
                collection1.Add(random.Next(1, 100));
                collection2.Add(random.Next(1, 100));
            }

            List<int> collection3 = new List<int>();

            for (int i = 0; i < length; i++)
            {
                int value1 = collection1[i];
                int value2 = collection2[i];

                bool isValue1SingleDigit = value1 >= 1 && value1 <= 9;
                bool isValue2SingleDigit = value2 >= 1 && value2 <= 9;

                bool isValue1DoubleDigit = value1 >= 10 && value1 <= 99;
                bool isValue2DoubleDigit = value2 >= 10 && value2 <= 99;

                if (isValue1SingleDigit && isValue2SingleDigit)
                {
                    collection3.Add(1);
                }
                else if (isValue1DoubleDigit && isValue2DoubleDigit)
                {
                    collection3.Add(2);
                }
                else
                {
                    collection3.Add(0);
                }
            }

            Console.WriteLine("Первая коллекция:");
            Console.WriteLine(string.Join(", ", collection1));

            Console.WriteLine("\nВторая коллекция:");
            Console.WriteLine(string.Join(", ", collection2));

            Console.WriteLine("\nТретья коллекция (1=оба однозначные, 2=оба двузначные, 0=разные):");
            Console.WriteLine(string.Join(", ", collection3));
            Console.ReadKey();
        }
    }
}
