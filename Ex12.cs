using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex12
    {
        public static void Executar()
        {
            string[] nomes = { "Ana", "João", "Maria", "Pedro", "Lucas" };

            foreach (string nome in nomes)
                Console.WriteLine($"Bem-vindo, {nome}");
        }
    }
}