using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex6
    {
        public static void Executar()
        {
            Console.Write("Qtd notas: ");
            int qtd = int.Parse(Console.ReadLine());

            double soma = 0;

            for (int i = 1; i <= qtd; i++)
            {
                Console.Write($"Nota {i}: ");
                soma += double.Parse(Console.ReadLine());
            }

            Console.WriteLine($"Média: {soma / qtd}");
        }
    }
}