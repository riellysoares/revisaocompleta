]using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex9
    {
        public static void Executar()
        {
            Console.Write("Número: ");
            int n = int.Parse(Console.ReadLine());

            int div = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0)
                    div++;
            }

            Console.WriteLine(div == 2 ? "Primo" : "Não é primo");
        }
    }
}
