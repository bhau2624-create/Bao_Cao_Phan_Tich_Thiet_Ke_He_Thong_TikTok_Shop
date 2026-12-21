#nullable enable
using System;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class NhanVien
    {
        public string MaNV { get; set; } = "";
        public string HoTen { get; set; } = "";
        public string? SDT { get; set; }
        public string? TaiKhoan { get; set; }
        public string? VaiTro { get; set; }
        public decimal LuongCoBan { get; set; }
        public bool TrangThai { get; set; } = true;
    }

    public sealed class CaLamViec
    {
        public string MaCa { get; set; } = "";
        public string TenCa { get; set; } = "";
        public TimeSpan? GioBatDau { get; set; }
        public TimeSpan? GioKetThuc { get; set; }
        public int PhutChoPhepMuon { get; set; } = 5;
    }
}