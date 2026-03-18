using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai5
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

            Console.Write("\nNhap ten muon xoa: ");
            String nameRm = Console.ReadLine();
            var removeNames = names.Where(x => x.StartsWith(nameRm)).ToList();
            foreach (var removeName in removeNames)
                names.Remove(removeName);

            Console.WriteLine("\n\nDanh sach ten sau khi xoa:");
            names.ForEach(x => Console.WriteLine(x));
        }
    }
}
