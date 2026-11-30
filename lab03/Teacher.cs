class Teacher : Person
{
    public string ChuyenMon { get; set; }

    public Teacher(string maSo, string hoTen, string khoa, string chuyenMon)
        : base(maSo, hoTen, khoa)
    {
        ChuyenMon = chuyenMon;
    }

    public override string ToString()
    {
        return $"MSGV: {MaSo} | Ho ten: {HoTen} | Khoa: {Khoa} | Chuyen mon: {ChuyenMon}";
    }
}