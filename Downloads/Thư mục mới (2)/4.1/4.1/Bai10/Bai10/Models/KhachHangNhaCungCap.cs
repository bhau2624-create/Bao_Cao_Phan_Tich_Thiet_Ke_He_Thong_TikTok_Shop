#nullable enable
namespace TH4_ERD_ModuleNhapLieu.Models
{
    public sealed class KhachHang
    {
        public string MaKH { get; set; } = "";
        public string TenKH { get; set; } = "";
        public string SDT { get; set; } = "";
        public string? DiaChi { get; set; }
        public int SoDonHoan { get; set; }
        public string? GhiChu { get; set; }
    }

    public sealed class NhaCungCap
    {
        public string MaNCC { get; set; } = "";
        public string TenNCC { get; set; } = "";
        public string SDT { get; set; } = "";
        public string? DiaChi { get; set; }
        public decimal CongNo { get; set; }
    }
}