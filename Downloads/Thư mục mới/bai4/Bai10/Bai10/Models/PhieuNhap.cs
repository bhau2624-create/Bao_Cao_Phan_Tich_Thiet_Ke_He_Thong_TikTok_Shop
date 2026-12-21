#nullable enable
using System;
using System.Collections.Generic;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class ChiTietPhieuNhap
    {
        public string MaPN { get; set; } = "";
        public string MaSP { get; set; } = "";
        public string? TenSP { get; set; }
        public int SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public sealed class PhieuNhap
    {
        public string MaPN { get; set; } = "";
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public string MaNV { get; set; } = "";
        public string MaNCC { get; set; } = "";
        public string? TenNCC { get; set; }
        public decimal TongTienNhap { get; set; }
        public decimal DaThanhToan { get; set; }
        public decimal ConNo { get; set; }
        public string? GhiChu { get; set; }
        public List<ChiTietPhieuNhap> ChiTiet { get; set; } = new();
    }
}