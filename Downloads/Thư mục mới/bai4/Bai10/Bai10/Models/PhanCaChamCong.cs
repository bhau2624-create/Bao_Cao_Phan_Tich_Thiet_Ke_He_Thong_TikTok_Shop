using System;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class PhanCaChamCong
    {
        public DateTime NgayLamViec { get; set; }
        public string MaCa { get; set; } = "";
        public string MaNV { get; set; } = "";
        public string? HoTen { get; set; }
        public DateTime? GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public string NguonNhap { get; set; } = "Form/Excel";
        public string TrangThai { get; set; } = "Chờ lưu";
        public string Loi { get; set; } = "";
        public bool IsValid => string.IsNullOrEmpty(Loi);
    }
}