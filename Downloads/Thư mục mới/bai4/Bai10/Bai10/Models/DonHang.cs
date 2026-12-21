#nullable enable
using System;
using System.Collections.Generic;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class ChiTietDonHang
    {
        public string MaDH { get; set; } = "";
        public string MaSP { get; set; } = "";
        public string? TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGiaBan { get; set; }
        public decimal ThanhTien { get; set; }
    }

    public sealed class DonHang
    {
        public string MaDH { get; set; } = "";
        public string? MaVanDon { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string KenhBan { get; set; } = "TikTok Shop";
        public string MaNV { get; set; } = "";
        public string MaKH { get; set; } = "";
        public string? TenKH { get; set; }
        public decimal TongTienHang { get; set; }
        public decimal GiamGia { get; set; }
        public decimal PhiSan { get; set; }
        public decimal TongThanhToan { get; set; }
        public string HinhThucTT { get; set; } = "COD";
        public string TrangThai { get; set; } = "Chờ xác nhận";
        public List<ChiTietDonHang> ChiTiet { get; set; } = new();
    }
}