using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ConsoleApp3
{
    internal class Ex19
    {
        public static void Executar()
        {
            string[] frutas = { "maçã", "banana", "uva" };

            Console.Write("Digite uma fruta: ");
            string busca = Console.ReadLine().ToLower();

            bool achou = false;

            foreach (string f in frutas)
            {
                if (f == busca)
                    achou = true;
            }

            Console.WriteLine(achou ? "Está na lista" : "Não está");
        }
    }
}
