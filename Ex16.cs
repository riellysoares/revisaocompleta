using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace ConsoleApp3
{
    internal class Ex16
    {
        public static void Executar()
        {
            int[] nums = { -2, 5, -1, 10, 3 };

            foreach (int n in nums)
            {
                if (n >= 0)
                    Console.WriteLine(n);
            }
        }
    }
}
