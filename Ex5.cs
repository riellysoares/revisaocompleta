using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex5
    {
        public static void Executar()
        {
            Console.Write("Número: ");
            int n = int.Parse(Console.ReadLine());

            int fat = 1;

            for (int i = 1; i <= n; i++)
                fat *= i;

            Console.WriteLine($"Fatorial: {fat}");
        }
    }
}
