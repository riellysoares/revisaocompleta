using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex4
    {
        public static void Executar()
        {
            Console.Write("Início: ");
            int inicio = int.Parse(Console.ReadLine());

            Console.Write("Fim: ");
            int fim = int.Parse(Console.ReadLine());

            int soma = 0;

            for (int i = inicio; i <= fim; i++)
                soma += i;

            Console.WriteLine($"Soma: {soma}");
        }
    }
}
