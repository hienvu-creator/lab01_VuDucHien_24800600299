namespace lab02;

public class Student
{
    public string MaSo { get; set; }
    public string HoTen { get; set; }
    public string Khoa { get; set; }
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }

    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
    {
        MaSo = maSo;
        HoTen = hoTen;
        Khoa = khoa;
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }

    public override string ToString()
    {
        return $"MSSV: {MaSo} | Ho ten: {HoTen} | Khoa: {Khoa} | Diem TB: {DiemTB:0.00} | SDT: {SoDienThoai ?? "(khong co)"}";
    }
}
