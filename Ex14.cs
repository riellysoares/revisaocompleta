using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace ConsoleApp3
{
    internal class Ex14
    {
        public static void Executar()
        {
            double[] nums = { 2.5, 7.1, 3.9, 10.2 };

            double maior = nums[0];

            foreach (double n in nums)
                if (n > maior)
                    maior = n;

            Console.WriteLine($"Maior: {maior}");
        }
    }
}