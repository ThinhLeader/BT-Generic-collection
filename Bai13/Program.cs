using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SinhVien;
namespace Bai13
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
            int countSinhVien = sinhViens.Count;
            Console.WriteLine("So luong sinh vien: {0}", countSinhVien);
        }
    }
}
