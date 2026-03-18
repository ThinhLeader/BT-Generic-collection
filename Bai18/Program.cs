using SinhVien;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Bai18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Le Van Thinh 2415053122340 LTC#01");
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
                Console.Write("Nhap diem: ");
                double diem = double.Parse(Console.ReadLine());
                Sv sv = new Sv { Id = id, Name = name, Diem = diem };
                sinhViens.Add(sv);

            }
            double maxDiem = sinhViens.Max(sv => sv.Diem);
            foreach (var sv in sinhViens)
            {
                if (sv.Diem == maxDiem)
                {
                    Console.WriteLine("Sinh vien co diem cao nhat: Id={0}, Name={1}, Diem={2}", sv.Id, sv.Name, sv.Diem);
                }
            }
        }
    }
}
