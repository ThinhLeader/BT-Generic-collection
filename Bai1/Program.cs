using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 241505312234 LTC#01");
            Console.Write("Nhap so phantu n: ");
            int n = int.Parse(Console.ReadLine());
            List<int> numbers = new List<int>();
            Console.WriteLine("Nhap {0} so nguyen:", n);
            for (int i = 0; i < n; i++)
            {
                int num = int.Parse(Console.ReadLine());
                numbers.Add(num);
            }
            Console.Write("Cac so nguyen da nhap:");
            foreach (int num in numbers)
            {
                Console.Write(num + " ");
            }
        }
    }
}
