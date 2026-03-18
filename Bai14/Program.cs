using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SinhVien;
namespace Bai14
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
            Console.Write("\nNhap Id sinh vien muon xoa: ");
            int rmId = int.Parse(Console.ReadLine());
            var deleteSinhVien = sinhViens.Where(sv => sv.Id == rmId).ToList();
            if (deleteSinhVien.Count > 0)
            {
                deleteSinhVien.ForEach(sv => sinhViens.Remove(sv));
                sinhViens.ForEach(sv => Console.WriteLine("Id: {0}, Name: {1}", sv.Id, sv.Name));
            }
            else
                Console.WriteLine("\nKhong tim thay sinh vien co ten '{0}' de xoa", rmId);
        }
    }
}
