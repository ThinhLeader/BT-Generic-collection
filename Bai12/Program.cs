using SinhVien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01\n\n");
            List<Sv> sinhViens = new List<Sv>();
            Console.Write("Nhap vao so sinh vien: ");
            int n = int.Parse(Console.ReadLine());
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine("Nhap vao thong tin sinh vien thu {0}:", i + 1);
                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Sv sv = new Sv { Id = id, Name = name };
                sinhViens.Add(sv);
            }
            Console.Write("\nNhap ten sinh vien muon tim: ");
            string searchName = Console.ReadLine();
            var FindSinhVien = sinhViens.Where(sv => sv.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase)).ToList();
            if (FindSinhVien.Count > 0)
                FindSinhVien.ForEach(sv => Console.WriteLine("Id: {0}, Name: {1}", sv.Id, sv.Name));
            else
                Console.WriteLine("\nKhong tim thay sinh vien co ten '{0}'", searchName);
        }
    }
}
