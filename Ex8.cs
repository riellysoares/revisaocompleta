using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex8
    {
        public static void Executar()
        {
            Console.Write("Tamanho: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                for (int j = 0; j < i; j++)
                    Console.Write("*");

                Console.WriteLine();
            }
        }
    }
}
