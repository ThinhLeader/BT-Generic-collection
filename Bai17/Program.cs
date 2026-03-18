using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01");
            List<int> numbers = new List<int>();
            Console.Write("Nhap so phantu n: ");
            int n = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap {0} so nguyen:", n);
            for (int i = 0; i < n; i++)
            {
                int num = int.Parse(Console.ReadLine());
                numbers.Add(num);
            }
            Dictionary<int, int> lap = new Dictionary<int, int>();
            foreach (int num in numbers)
            {
                if (lap.ContainsKey(num))
                    lap[num]++;
                else
                    lap[num] = 1;
            }
            int maxCount = lap.Values.Max();
            int value = lap.FirstOrDefault(x => x.Value == maxCount).Key;
            Console.WriteLine("So {0} xuat hien nhieu nhat voi {1} lan", value.ToString(), maxCount);
        }
    }
}
