using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex3
    {
        public static void Executar()
        {
            Console.Write("Número: ");
            int n = int.Parse(Console.ReadLine());

            for (int i = n; i >= 0; i--)
                Console.WriteLine(i);
        }
    }
}