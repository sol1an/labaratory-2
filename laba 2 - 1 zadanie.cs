using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laborka_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n;
            Console.Write("Введите количество элементов N: ");
            n = int.Parse(Console.ReadLine());
            List<int> numbers = new List<int>();
            Random rnd = new Random();
            for (int i= 0; i < n; i++)
            {
                numbers.Add(rnd.Next(10, 100));
            }
            Console.WriteLine("Изначальная коллекция: ");
            for (int i= 0; i < n; i++)
            {
                Console.Write(numbers[i]);
                if (i < n - 1)
                    Console.Write(", ");
            }
            Console.WriteLine();
            for (int i = n - 1; i >= 0; i--)
            {
                if (IsPrime(numbers[i]))
                {
                    numbers.RemoveAt(i);
                }
            }
            Console.WriteLine("Коллекция после удаления простых чисел: ");
            for (int i = 0; i < numbers.Count; i++)
            {
                Console.Write(numbers[i]);
                if (i < numbers.Count - 1)
                    Console.Write(", ");
            }
            Console.ReadKey();
        }
        static bool IsPrime(int number)
        {
            if (number < 2) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;
            int limit = (int)Math.Sqrt(number);
            for (int i = 3; i <= limit; i += 2)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
    }
}
