using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01");
            Console.WriteLine("Nhap vao so phantu n: ");
            int n = int.Parse(Console.ReadLine());
            List<int> numbers = new List<int>();
            Console.WriteLine("Nhap vao {0} so nguyen: ", n);
            for (int i = 0; i < n; i++)
            {
                int num = int.Parse(Console.ReadLine());
                numbers.Add(num);
            }
            int countChan = numbers.Count(x => x % 2 == 0);
            Console.WriteLine("Co {0} so chan trong day {1} so nguyen", countChan, n);
        }
    }
}
