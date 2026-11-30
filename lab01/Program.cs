using System;

namespace BaiTap1
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rd = new Random();
            int so = rd.Next(100, 1000);
            string kq = so.ToString();

            int dem = 0;
            bool thang = false;

            Console.WriteLine("=== Chuong trinh doan so ===");

            while (dem < 7 && thang == false)
            {
                Console.Write("Lan doan thu " + (dem + 1) + ": ");
                int n;
                bool laSo = int.TryParse(Console.ReadLine(), out n);

                if (laSo == false || n < 100 || n > 999)
                {
                    Console.WriteLine("Phai nhap so co 3 chu so!");
                    continue;
                }

                dem++;
                string doan = n.ToString();
                string phanHoi = "";

                for (int i = 0; i < 3; i++)
                {
                    if (doan[i] == kq[i])
                    {
                        phanHoi = phanHoi + "+";
                    }
                    else if (kq.Contains(doan[i].ToString()))
                    {
                        phanHoi = phanHoi + "?";
                    }
                }

                Console.WriteLine("Phan hoi tu may tinh: " + phanHoi);

                if (doan == kq)
                {
                    thang = true;
                }
            }

            Console.WriteLine("Nguoi choi da doan " + dem + " Lan. Tro choi ket thuc!");

            if (thang)
            {
                Console.WriteLine("Nguoi choi thang cuoc!");
            }
            else
            {
                Console.WriteLine("Nguoi choi thua cuoc. So can doan la: " + kq);
            }

            Console.ReadKey();
        }
    }
}