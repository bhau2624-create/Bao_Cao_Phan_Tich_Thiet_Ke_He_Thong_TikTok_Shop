#nullable enable
using System;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class DanhMuc
    {
        public string MaDM { get; set; } = "";
        public string TenDM { get; set; } = "";
        public string? MoTa { get; set; }
    }

    public sealed class SanPham
    {
        public string MaSP { get; set; } = "";
        public string? MaVach { get; set; }
        public string TenSP { get; set; } = "";
        public string MaDM { get; set; } = "";
        public string? TenDM { get; set; }
        public string DonViTinh { get; set; } = "Cái";
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
        public int DinhMucToiThieu { get; set; } = 10;
        public bool TrangThai { get; set; } = true;
        public bool IsLowStock => SoLuongTon <= DinhMucToiThieu;
    }
}