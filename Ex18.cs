using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex18
    {
        public static void Executar()
        {
            double[] precos = { 10, 20, 30 };

            foreach (double p in precos)
            {
                double novo = p * 1.10;
                Console.WriteLine(novo);
            }
        }
    }
}