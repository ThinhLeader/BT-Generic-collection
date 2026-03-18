using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai7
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
            var sortNumbers = numbers.OrderBy(x => x).ToList();
            Console.Write("Sxep tang dan: ");
            sortNumbers.ForEach(num => Console.Write(num + " "));
        }
    }
}
