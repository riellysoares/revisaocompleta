using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex7
    {
        public static void Executar()
        {
            Console.Write("Base: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Expoente: ");
            int e = int.Parse(Console.ReadLine());

            int r = 1;

            for (int i = 0; i < e; i++)
                r *= b;

            Console.WriteLine($"Resultado: {r}");
        }
    }
}