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
            Console.Write("Введите количество элементов N: ");
            int N = int.Parse(Console.ReadLine());

            Random random = new Random();
            List<int> numbers = new List<int>();

            for (int i = 0; i < N; i++)
            {
                numbers.Add(random.Next(1, 51));
            }

            Console.WriteLine("Изначальная коллекция:");
            Console.WriteLine(string.Join(", ", numbers));

            InsertZeroBeforeFirstFibonacci(numbers);

            Console.WriteLine("\nКоллекция после вставки 0 перед первым числом Фибонначи:");
            Console.WriteLine(string.Join(", ", numbers));
            Console.ReadKey();
        }

        static void InsertZeroBeforeFirstFibonacci(List<int> numbers)
        {
            int index = -1;

            for (int i = 0; i < numbers.Count; i++)
            {
                if (IsFibonacci(numbers[i]))
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                numbers.Insert(index, 0);
            }
            else
            {
                Console.WriteLine("\nНе было найдено чисел Фибонначи.");
            }
        }

        static bool IsFibonacci(int number)
        {
            if (number < 0) return false;

            int sqrt1 = (int)Math.Sqrt(5 * number * number + 4);
            int sqrt2 = (int)Math.Sqrt(5 * number * number - 4);

            return (sqrt1 * sqrt1 == 5 * number * number + 4) ||
                   (sqrt2 * sqrt2 == 5 * number * number - 4);
        }
    }
}
