#nullable enable
using System;

namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class PhieuChotCa
    {
        public string MaChotCa { get; set; } = "";
        public DateTime NgayChot { get; set; } = DateTime.Now;
        public string MaCa { get; set; } = "";
        public string MaNVGiao { get; set; } = "";
        public string TenNVNhan { get; set; } = "";
        public int TongDonNhan { get; set; }
        public int TongDonGiao { get; set; }
        public int TongDonHuy { get; set; }
        public decimal QuyDauCa { get; set; }
        public decimal ThuTienMat { get; set; }
        public decimal ChiTaiQuay { get; set; }
        public decimal TienMatLyThuyet { get; set; }
        public decimal TienMatThucTe { get; set; }
        public decimal ChenhLech { get; set; }
        public string? GhiChuChenhLech { get; set; }
    }
}