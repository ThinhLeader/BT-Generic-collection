using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai15
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01\n\n");
            Console.Write("Nhap vao so luong tu: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.Write("Tieng anh: ");
                string en = Console.ReadLine();
                Console.Write("Tieng viet: ", en);
                string vi = Console.ReadLine();
                dictionary[en] = vi;
            }
            Console.Write("\nNhap vao tu tieng anh muon dich: ");
            string searchEn = Console.ReadLine();
            if (dictionary.TryGetValue(searchEn, out string translation))
                Console.WriteLine(" {0}: {1}", searchEn, translation);
            else
                Console.WriteLine("Khong tim thay tu tieng anh '{0}' trong tu dien", searchEn);
        }
    }
}
