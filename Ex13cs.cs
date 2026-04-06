using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex13
    {
        public static void Executar()
        {
            int[] nums = { 1, 2, 3, 4, 5 };
            int soma = 0;

            foreach (int n in nums)
                soma += n;

            Console.WriteLine($"Soma: {soma}");
        }
    }
}
