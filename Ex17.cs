using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex17
    {
        public static void Executar()
        {
            Console.Write("Texto: ");
            string txt = Console.ReadLine();

            for (int i = txt.Length - 1; i >= 0; i--)
                Console.Write(txt[i]);
        }
    }
}