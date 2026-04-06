using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ConsoleApp3
{
    internal class Ex10
    {
        public static void Executar()
        {
            int a = 0, b = 1;

            for (int i = 0; i < 15; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
        }
    }
}