using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01");
            List<string> names = new List<string>()
            {
                "Thinh",
                "Phuong",
                "Tien",
                "Hoang ",
                "Nhat"
            };
            Console.WriteLine("Danh sach ten:\n");
            names.ForEach(x => Console.WriteLine(x));
            Console.Write("\nNhap ten muon tim: ");
            String nameFind = Console.ReadLine();
            var namefind = names.Where(x => x.StartsWith(nameFind)).ToList();
            if (namefind.Count > 0)
                Console.WriteLine("\n\nTen {0} da duoc tim thay trong danh sach", nameFind);
            else
                Console.WriteLine("\n\nTen {0} khong duoc tim thay trong danh sach", nameFind);
        }
    }
}
