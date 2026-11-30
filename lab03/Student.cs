class Student : Person
{
    public double DiemTB { get; set; }
    public string? SoDienThoai { get; set; }

    public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        : base(maSo, hoTen, khoa)
    {
        DiemTB = diemTB;
        SoDienThoai = soDienThoai;
    }

    public override string ToString()
    {
        return $"MSSV: {MaSo} | Ho ten: {HoTen} | Khoa: {Khoa} | Diem TB: {DiemTB:0.00} | SDT: {SoDienThoai ?? "(khong co)"}";
    }
}