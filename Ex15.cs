using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex15
    {
        public static void Executar()
        {
            Console.Write("Frase: ");
            string frase = Console.ReadLine();

            int cont = 0;

            foreach (char c in frase)
            {
                if (c == 'a' || c == 'A')
                    cont++;
            }

            Console.WriteLine($"Quantidade de A: {cont}");
        }
    }
}
