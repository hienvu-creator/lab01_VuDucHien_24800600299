using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.Unicode;

// Danh sach chung chua ca sinh vien va giang vien
List<Person> danhSach = new List<Person>();
bool tiepTuc = true;

while (tiepTuc)
{
    Console.Clear();
    Console.WriteLine("===== QUAN LY SINH VIEN VA GIANG VIEN =====");
    Console.WriteLine("1. Them sinh vien");
    Console.WriteLine("2. Them giao vien");
    Console.WriteLine("3. Xuat danh sach sinh vien");
    Console.WriteLine("4. Xuat danh sach giao vien");
    Console.WriteLine("5. So luong tung danh sach (tong so sinh vien, tong so giao vien)");
    Console.WriteLine("6. Xuat danh sach sinh vien thuoc khoa \"CNTT\"");
    Console.WriteLine("7. Xuat danh sach giao vien co chuyen mon chua \"Lap trinh\"");
    Console.WriteLine("8. Xuat sinh vien co diem trung binh cao nhat va thuoc khoa \"CNTT\"");
    Console.WriteLine("9. Thong ke so luong theo tung xep loai hoc luc");
    Console.WriteLine("0. Thoat");
    Console.Write("Chon chuc nang: ");
    string? luaChon = Console.ReadLine();

    switch (luaChon)
    {
        case "1": ThemSinhVien(); break;
        case "2": ThemGiaoVien(); break;
        case "3": XuatDanhSachSV(danhSach.OfType<Student>()); break;
        case "4": XuatDanhSachGV(danhSach.OfType<Teacher>()); break;
        case "5": DemSoLuong(); break;
        case "6": XuatSinhVienCNTT(); break;
        case "7": XuatGiaoVienLapTrinh(); break;
        case "8": XuatSinhVienDiemCaoNhat(); break;
        case "9": ThongKeXepLoai(); break;
        case "0": tiepTuc = false; break;
        default: Console.WriteLine("Lua chon khong hop le!"); break;
    }

    if (tiepTuc)
    {
        Console.WriteLine("\nNhan phim bat ky de tiep tuc...");
        Console.ReadKey();
    }
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    string maSo = NhapChuoi("Ma so: ");
    var danhSachSV = danhSach.OfType<Student>();
    if (danhSachSV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine("=> Ma so sinh vien da ton tai!");
        return;
    }

    string hoTen = NhapChuoi("Ho ten: ");
    string khoa = NhapChuoi("Khoa: ");
    double diemTB = NhapDiem("Diem trung binh (0-10): ");

    Console.Write("So dien thoai (co the bo trong): ");
    string sdt = Console.ReadLine() ?? "";
    string? soDienThoai = string.IsNullOrWhiteSpace(sdt) ? null : sdt.Trim();

    danhSach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them thanh cong!");
}

void ThemGiaoVien()
{
    Console.WriteLine("\n--- THEM GIAO VIEN ---");

    string maSo = NhapChuoi("Ma so: ");
    var danhSachGV = danhSach.OfType<Teacher>();
    if (danhSachGV.Any(x => x.MaSo.Equals(maSo, StringComparison.OrdinalIgnoreCase)))
    {
        Console.WriteLine("=> Ma so giao vien da ton tai!");
        return;
    }

    string hoTen = NhapChuoi("Ho ten: ");
    string khoa = NhapChuoi("Khoa: ");
    string chuyenMon = NhapChuoi("Chuyen mon: ");

    danhSach.Add(new Teacher(maSo, hoTen, khoa, chuyenMon));
    Console.WriteLine("=> Them thanh cong!");
}

void XuatDanhSachSV(IEnumerable<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void XuatDanhSachGV(IEnumerable<Teacher> ds)
{
    Console.WriteLine("\n--- DANH SACH GIAO VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var gv in ds)
        Console.WriteLine(gv);
}

void DemSoLuong()
{
    Console.WriteLine("\nTong so sinh vien: " + danhSach.OfType<Student>().Count());
    Console.WriteLine("Tong so giao vien: " + danhSach.OfType<Teacher>().Count());
}

void XuatSinhVienCNTT()
{
    var ketQua = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase));

    XuatDanhSachSV(ketQua);
}

void XuatGiaoVienLapTrinh()
{
    var ketQua = danhSach.OfType<Teacher>()
        .Where(x => x.ChuyenMon.Contains("Lap trinh", StringComparison.OrdinalIgnoreCase)
                 || x.ChuyenMon.Contains("Lập trình", StringComparison.OrdinalIgnoreCase));

    XuatDanhSachGV(ketQua);
}

void XuatSinhVienDiemCaoNhat()
{
    var sv = danhSach.OfType<Student>()
        .Where(x => x.Khoa.Equals("CNTT", StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(x => x.DiemTB)
        .FirstOrDefault();

    if (sv == null)
        Console.WriteLine("\nKhong co sinh vien nao thuoc khoa CNTT.");
    else
        Console.WriteLine("\nSinh vien CNTT co diem cao nhat:\n" + sv);
}

string XepLoai(double diemTB)
{
    if (diemTB >= 9) return "Xuat sac";
    if (diemTB >= 8) return "Gioi";
    if (diemTB >= 6.5) return "Kha";
    if (diemTB >= 5) return "Trung binh";
    return "Yeu";
}

void ThongKeXepLoai()
{
    Console.WriteLine("\n--- THONG KE XEP LOAI HOC LUC ---");

    var danhSachSV = danhSach.OfType<Student>();
    if (!danhSachSV.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    var thongKe = danhSachSV.GroupBy(x => XepLoai(x.DiemTB));

    foreach (var nhom in thongKe)
        Console.WriteLine(nhom.Key + ": " + nhom.Count() + " sinh vien");
}

// Bat nhap lai neu de trong
string NhapChuoi(string thongBao)
{
    while (true)
    {
        Console.Write(thongBao);
        string s = (Console.ReadLine() ?? "").Trim();
        if (s != "")
            return s;
        Console.WriteLine("=> Khong duoc de trong!");
    }
}

// Diem phai tu 0 den 10, cho phep nhap 8.5 hoac 8,5
double NhapDiem(string thongBao)
{
    while (true)
    {
        Console.Write(thongBao);
        string s = (Console.ReadLine() ?? "").Replace(',', '.');
        if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double diem)
            && diem >= 0 && diem <= 10)
            return diem;
        Console.WriteLine("=> Diem khong hop le, nhap lai (tu 0 den 10).");
    }
}
