using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex20
    {
        public static void Executar()
        {
            int[] nums = new int[10];

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Número {i + 1}: ");
                nums[i] = int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Pares:");
            foreach (int n in nums)
                if (n % 2 == 0)
                    Console.WriteLine(n);

            Console.WriteLine("Ímpares:");
            foreach (int n in nums)
                if (n % 2 != 0)
                    Console.WriteLine(n);
        }
    }
}