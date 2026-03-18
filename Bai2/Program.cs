using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai2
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
            int tong = numbers.Sum();
            Console.WriteLine("Tong cua {0} so nguyen da nhap la: {1}", n, tong);
        }
    }
}
