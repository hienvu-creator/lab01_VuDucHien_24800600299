Console.OutputEncoding = System.Text.Encoding.UTF8;


Console.WriteLine("Nhập 03 số nguyên:");
int a = 0; int b=0; int c = 0;


Console.Write("Nhập a= ");
a = int.Parse(Console.ReadLine());

Console.Write("Nhập b= ");
b = int.Parse(Console.ReadLine());

Console.Write("Nhập c= ");
c = int.Parse(Console.ReadLine());

//tính 

int tong = a + b + c;
Console.WriteLine("tong 3 so = "+ tong);

int tbc = tong / 3;
Console.WriteLine($"trung binh cong 3 so = "+ tbc);

int max = a;
if (b > max)
    max = b;
if (c > max)
    max = c;
Console.WriteLine("so lon nhat trong 3 so = "+ max);

