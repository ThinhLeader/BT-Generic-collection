using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01\n\n");
            Console.Write("Nhap vao chuoi: ");
            String input = Console.ReadLine();
            Dictionary<char, int> dictionary = new Dictionary<char, int>();
            foreach (char c in input)
            {
                dictionary[c] = dictionary.ContainsKey(c) ? dictionary[c] + 1 : 1;
            }
            dictionary.ToList().ForEach(kv => Console.WriteLine(" '{0}': {1} ", kv.Key, kv.Value));
        }
    }
}
