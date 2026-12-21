using System;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class DangKyGioLam
    {
        public int MaDangKy { get; set; }
        public string MaNV { get; set; } = "";
        public DateTime NgayDangKy { get; set; }
        public string MaCa { get; set; } = "";
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public decimal HeSoTangCa { get; set; } = 1.0m;
        public string LyDo { get; set; } = "";
        public string TrangThai { get; set; } = "Chờ duyệt";
    }
}