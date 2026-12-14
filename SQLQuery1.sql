```sql
USE QuanLyBanHangTikTokShop;
GO

-- =============================================
-- 4.1. BẢNG NHANVIEN
-- =============================================

CREATE TABLE NhanVien
(
    MaNV VARCHAR(15) NOT NULL PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) NOT NULL UNIQUE,
    TaiKhoan VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL,
    LuongCoBan DECIMAL(18,0) DEFAULT 0,
    TrangThai BIT DEFAULT 1,

    CONSTRAINT CK_NhanVien_VaiTro
    CHECK (VaiTro IN (N'Admin', N'NhanVien')),

    CONSTRAINT CK_NhanVien_Luong
    CHECK (LuongCoBan >= 0)
);
GO

-- =============================================
-- 4.2. BẢNG CALAMVIEC
-- =============================================

CREATE TABLE CaLamViec
(
    MaCa VARCHAR(10) NOT NULL PRIMARY KEY,
    TenCa NVARCHAR(50) NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    PhutChoPhepMuon INT DEFAULT 5,

    CONSTRAINT CK_CaLamViec_PhutMuon
    CHECK (PhutChoPhepMuon >= 0)
);
GO

-- =============================================
-- 4.3. BẢNG PHANCA_CHAMCONG
-- =============================================

CREATE TABLE PhanCa_ChamCong
(
    MaPhanCa VARCHAR(20) NOT NULL PRIMARY KEY,
    NgayLamViec DATE NOT NULL,
    MaCa VARCHAR(10) NOT NULL,
    MaNV VARCHAR(15) NOT NULL,
    GioCheckIn DATETIME NULL,
    GioCheckOut DATETIME NULL,
    SoPhutMuon INT DEFAULT 0,
    TrangThaiChuyenCan NVARCHAR(30) NOT NULL,
    GhiChu NVARCHAR(255) NULL,

    CONSTRAINT FK_PhanCa_Ca
    FOREIGN KEY (MaCa) REFERENCES CaLamViec(MaCa),

    CONSTRAINT FK_PhanCa_NhanVien
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    CONSTRAINT CK_PhanCa_SoPhutMuon
    CHECK (SoPhutMuon >= 0),

    CONSTRAINT CK_PhanCa_TrangThai
    CHECK (TrangThaiChuyenCan IN
    (N'Chưa vào ca', N'Đúng giờ', N'Đi muộn',
     N'Vắng mặt', N'Thay ca khẩn cấp'))
);
GO

-- =============================================
-- 4.4. BẢNG KHACHHANG
-- =============================================

CREATE TABLE KhachHang
(
    MaKH VARCHAR(20) NOT NULL PRIMARY KEY,
    TenKH NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) NOT NULL UNIQUE,
    DiaChi NVARCHAR(255) NULL,
    SoDonHoan INT DEFAULT 0,
    GhiChu NVARCHAR(255) NULL,

    CONSTRAINT CK_KhachHang_SoDonHoan
    CHECK (SoDonHoan >= 0)
);
GO

-- =============================================
-- 4.5. BẢNG NHACUNGCAP
-- =============================================

CREATE TABLE NhaCungCap
(
    MaNCC VARCHAR(15) NOT NULL PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL,
    SDT VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(255) NULL,
    CongNo DECIMAL(18,0) DEFAULT 0,

    CONSTRAINT CK_NCC_CongNo
    CHECK (CongNo >= 0)
);
GO

-- =============================================
-- 4.6. BẢNG DANHMUC
-- =============================================

CREATE TABLE DanhMuc
(
    MaDM VARCHAR(15) NOT NULL PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL
);
GO

-- =============================================
-- 4.7. BẢNG SANPHAM
-- =============================================

CREATE TABLE SanPham
(
    MaSP VARCHAR(20) NOT NULL PRIMARY KEY,
    MaVach VARCHAR(50) UNIQUE,
    TenSP NVARCHAR(150) NOT NULL,
    MaDM VARCHAR(15) NOT NULL,
    DonViTinh NVARCHAR(20) NOT NULL,
    GiaNhap DECIMAL(18,0) NOT NULL,
    GiaBan DECIMAL(18,0) NOT NULL,
    SoLuongTon INT NOT NULL,
    DinhMucToiThieu INT DEFAULT 10,
    TrangThai BIT DEFAULT 1,

    CONSTRAINT FK_SanPham_DanhMuc
    FOREIGN KEY (MaDM) REFERENCES DanhMuc(MaDM),

    CONSTRAINT CK_SanPham_GiaNhap
    CHECK (GiaNhap >= 0),

    CONSTRAINT CK_SanPham_GiaBan
    CHECK (GiaBan >= 0),

    CONSTRAINT CK_SanPham_SoLuongTon
    CHECK (SoLuongTon >= 0),

    CONSTRAINT CK_SanPham_DinhMuc
    CHECK (DinhMucToiThieu >= 0)
);
GO

-- =============================================
-- 4.8. BẢNG DONHANG
-- =============================================

CREATE TABLE DonHang
(
    MaDH VARCHAR(20) NOT NULL PRIMARY KEY,
    MaVanDon VARCHAR(50) UNIQUE,
    NgayLap DATETIME DEFAULT GETDATE(),
    KenhBan NVARCHAR(30) NOT NULL,
    MaNV VARCHAR(15) NOT NULL,
    MaKH VARCHAR(20) NOT NULL,
    TongTienHang DECIMAL(18,0) DEFAULT 0,
    GiamGia DECIMAL(18,0) DEFAULT 0,
    PhiSan DECIMAL(18,0) DEFAULT 0,
    TongThanhToan DECIMAL(18,0) DEFAULT 0,
    HinhThucTT NVARCHAR(30) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL,

    CONSTRAINT FK_DonHang_NhanVien
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    CONSTRAINT FK_DonHang_KhachHang
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),

    CONSTRAINT CK_DonHang_Tien
    CHECK (TongTienHang >= 0 AND GiamGia >= 0
    AND PhiSan >= 0 AND TongThanhToan >= 0),

    CONSTRAINT CK_DonHang_ThanhToan
    CHECK (HinhThucTT IN (N'COD', N'Online')),

    CONSTRAINT CK_DonHang_TrangThai
    CHECK (TrangThai IN
    (N'Chờ xác nhận', N'Đang giao', N'Hoàn thành',
     N'Đã hủy', N'Hoàn hàng'))
);
GO

-- =============================================
-- 4.9. BẢNG CHITIETDONHANG
-- =============================================

CREATE TABLE ChiTietDonHang
(
    MaDH VARCHAR(20) NOT NULL,
    MaSP VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,

    CONSTRAINT PK_ChiTietDonHang
    PRIMARY KEY (MaDH, MaSP),

    CONSTRAINT FK_CTDH_DonHang
    FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH),

    CONSTRAINT FK_CTDH_SanPham
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),

    CONSTRAINT CK_CTDH_SoLuong
    CHECK (SoLuong > 0),

    CONSTRAINT CK_CTDH_DonGia
    CHECK (DonGiaBan >= 0),

    CONSTRAINT CK_CTDH_ThanhTien
    CHECK (ThanhTien >= 0)
);
GO

-- =============================================
-- 4.10. BẢNG PHIEUNHAP
-- =============================================

CREATE TABLE PhieuNhap
(
    MaPN VARCHAR(20) NOT NULL PRIMARY KEY,
    NgayNhap DATETIME DEFAULT GETDATE(),
    MaNV VARCHAR(15) NOT NULL,
    MaNCC VARCHAR(15) NOT NULL,
    TongTienNhap DECIMAL(18,0) DEFAULT 0,
    DaThanhToan DECIMAL(18,0) DEFAULT 0,
    ConNo DECIMAL(18,0) DEFAULT 0,
    GhiChu NVARCHAR(255) NULL,

    CONSTRAINT FK_PhieuNhap_NhanVien
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),

    CONSTRAINT FK_PhieuNhap_NCC
    FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),

    CONSTRAINT CK_PhieuNhap_Tien
    CHECK (TongTienNhap >= 0 AND DaThanhToan >= 0
    AND ConNo >= 0)
);
GO

-- =============================================
-- 4.11. BẢNG CHITIETPHIEUNHAP
-- =============================================

CREATE TABLE ChiTietPhieuNhap
(
    MaPN VARCHAR(20) NOT NULL,
    MaSP VARCHAR(20) NOT NULL,
    SoLuongNhap INT NOT NULL,
    DonGiaNhap DECIMAL(18,0) NOT NULL,
    ThanhTien DECIMAL(18,0) NOT NULL,

    CONSTRAINT PK_ChiTietPhieuNhap
    PRIMARY KEY (MaPN, MaSP),

    CONSTRAINT FK_CTPN_PhieuNhap
    FOREIGN KEY (MaPN) REFERENCES PhieuNhap(MaPN),

    CONSTRAINT FK_CTPN_SanPham
    FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),

    CONSTRAINT CK_CTPN_SoLuong
    CHECK (SoLuongNhap > 0),

    CONSTRAINT CK_CTPN_DonGia
    CHECK (DonGiaNhap >= 0),

    CONSTRAINT CK_CTPN_ThanhTien
    CHECK (ThanhTien >= 0)
);
GO

-- =============================================
-- 4.12. BẢNG PHIEUCHOTCA
-- =============================================

CREATE TABLE PhieuChotCa
(
    MaChotCa VARCHAR(20) NOT NULL PRIMARY KEY,
    NgayChot DATETIME DEFAULT GETDATE(),
    MaCa VARCHAR(10) NOT NULL,
    MaNVGiao VARCHAR(15) NOT NULL,
    TenNVNhan NVARCHAR(100) NOT NULL,
    TongDonNhan INT DEFAULT 0,
    TongDonGiao INT DEFAULT 0,
    TongDonHuy INT DEFAULT 0,
    QuyDauCa DECIMAL(18,0) DEFAULT 0,
    ThuTienMat DECIMAL(18,0) DEFAULT 0,
    ChiTaiQuay DECIMAL(18,0) DEFAULT 0,
    TienMatLyThuyet DECIMAL(18,0) DEFAULT 0,
    TienMatThucTe DECIMAL(18,0) DEFAULT 0,
    ChenhLech DECIMAL(18,0) DEFAULT 0,
    GhiChuChenhLech NVARCHAR(255) NULL,

    CONSTRAINT FK_PhieuChotCa_Ca
    FOREIGN KEY (MaCa) REFERENCES CaLamViec(MaCa),

    CONSTRAINT FK_PhieuChotCa_NhanVien
    FOREIGN KEY (MaNVGiao) REFERENCES NhanVien(MaNV),

    CONSTRAINT CK_PhieuChotCa_SoDon
    CHECK (TongDonNhan >= 0 AND TongDonGiao >= 0
    AND TongDonHuy >= 0),

    CONSTRAINT CK_PhieuChotCa_Tien
    CHECK (QuyDauCa >= 0 AND ThuTienMat >= 0
    AND ChiTaiQuay >= 0 AND TienMatThucTe >= 0)
);
GO

-- =============================================
-- KIỂM TRA 12 BẢNG ĐÃ TẠO
-- =============================================

SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO
```

USE QuanLyBanHangTikTokShop;
GO

-- 1. NHÂN VIÊN
INSERT INTO NhanVien
(MaNV, HoTen, SDT, TaiKhoan, MatKhau, VaiTro, LuongCoBan, TrangThai)
VALUES
('NV001', N'Nguyễn Văn An', '0981111111', 'admin', '123456', N'Admin', 10000000, 1),
('NV002', N'Trần Văn Bình', '0982222222', 'binh', '123456', N'NhanVien', 8000000, 1),
('NV003', N'Lê Thị Hoa', '0983333333', 'hoa', '123456', N'NhanVien', 7500000, 1);

-- 2. CA LÀM VIỆC
INSERT INTO CaLamViec
(MaCa, TenCa, GioBatDau, GioKetThuc, PhutChoPhepMuon)
VALUES
('CA01', N'Ca sáng', '07:00', '15:00', 5),
('CA02', N'Ca chiều', '15:00', '23:00', 5),
('CA03', N'Ca hành chính', '08:00', '17:00', 10);


-INSERT INTO PhanCa_ChamCong
(MaPhanCa, NgayLamViec, MaCa, MaNV,
 GioCheckIn, GioCheckOut, SoPhutMuon, TrangThaiChuyenCan, GhiChu)
VALUES
('PC001', '2026-12-01', 'CA01', 'NV001',
 '2026-12-01 07:00:00', '2026-12-01 15:00:00', 0, N'Đúng giờ', N'Đi làm đầy đủ'),

('PC002', '2026-12-01', 'CA01', 'NV002',
 '2026-12-01 07:10:00', '2026-12-01 15:00:00', 10, N'Đi muộn', N'Đến muộn 10 phút'),

('PC003', '2026-12-01', 'CA02', 'NV003',
 '2026-12-01 15:00:00', '2026-12-01 23:00:00', 0, N'Đúng giờ', N'Đi làm đầy đủ');
GO
-- 4. KHÁCH HÀNG
INSERT INTO KhachHang
(MaKH, TenKH, SDT, DiaChi, SoDonHoan, GhiChu)
VALUES
('KH001', N'Phạm Văn Nam', '0911111111', N'Hà Nội', 0, N'Khách hàng mới'),
('KH002', N'Nguyễn Thị Lan', '0922222222', N'Ninh Bình', 1, N'Khách quen'),
('KH003', N'Trần Minh Đức', '0933333333', N'Hải Phòng', 0, N'Khách hàng tiềm năng');

-- 5. NHÀ CUNG CẤP
INSERT INTO NhaCungCap
(MaNCC, TenNCC, SDT, DiaChi, CongNo)
VALUES
('NCC001', N'Công ty điện tử ABC', '0941111111', N'Hà Nội', 500000),
('NCC002', N'Công ty thương mại XYZ', '0942222222', N'Hải Phòng', 0),
('NCC003', N'Nhà phân phối Minh Phát', '0943333333', N'Bắc Ninh', 1000000);

-- 6. DANH MỤC
INSERT INTO DanhMuc
(MaDM, TenDM, MoTa)
VALUES
('DM001', N'Điện thoại', N'Các loại điện thoại'),
('DM002', N'Phụ kiện', N'Tai nghe, sạc, cáp'),
('DM003', N'Đồ gia dụng', N'Sản phẩm gia dụng');

-- 7. SẢN PHẨM
INSERT INTO SanPham
(MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, DinhMucToiThieu, TrangThai)
VALUES
('SP001', '893000001', N'Tai nghe Bluetooth', 'DM002', N'Cái', 150000, 250000, 50, 10, 1),
('SP002', '893000002', N'Cáp sạc Type-C', 'DM002', N'Sợi', 30000, 60000, 100, 20, 1),
('SP003', '893000003', N'Điện thoại Samsung', 'DM001', N'Cái', 4000000, 5000000, 20, 5, 1),
('SP004', '893000004', N'Ấm siêu tốc', 'DM003', N'Cái', 180000, 280000, 30, 5, 1);

-- 8. ĐƠN HÀNG
INSERT INTO DonHang
(MaDH, MaVanDon, NgayLap, KenhBan, MaNV, MaKH, TongTienHang, GiamGia, PhiSan, TongThanhToan, HinhThucTT, TrangThai)
VALUES
('DH001', 'VD001', '2026-12-01', N'TikTok Shop', 'NV002', 'KH001', 310000, 10000, 15000, 300000, N'COD', N'Hoàn thành'),
('DH002', 'VD002', '2026-12-02', N'TikTok Shop', 'NV003', 'KH002', 500000, 20000, 10000, 480000, N'Online', N'Đang giao'),
('DH003', 'VD003', '2026-12-03', N'TikTok Shop', 'NV002', 'KH003', 280000, 0, 15000, 280000, N'COD', N'Chờ xác nhận');

-- 9. CHI TIẾT ĐƠN HÀNG
INSERT INTO ChiTietDonHang
(MaDH, MaSP, SoLuong, DonGiaBan, ThanhTien)
VALUES
('DH001', 'SP001', 1, 250000, 250000),
('DH001', 'SP002', 1, 60000, 60000),
('DH002', 'SP001', 2, 250000, 500000),
('DH003', 'SP004', 1, 280000, 280000);

-- 10. PHIẾU NHẬP
INSERT INTO PhieuNhap
(MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap, DaThanhToan, ConNo, GhiChu)
VALUES
('PN001', '2026-12-01', 'NV001', 'NCC001', 1500000, 1000000, 500000, N'Nhập hàng đợt 1'),
('PN002', '2026-12-02', 'NV002', 'NCC002', 2000000, 2000000, 0, N'Đã thanh toán đủ'),
('PN003', '2026-12-03', 'NV003', 'NCC003', 3000000, 2000000, 1000000, N'Còn nợ nhà cung cấp');

-- 11. CHI TIẾT PHIẾU NHẬP
INSERT INTO ChiTietPhieuNhap
(MaPN, MaSP, SoLuongNhap, DonGiaNhap, ThanhTien)
VALUES
('PN001', 'SP001', 10, 150000, 1500000),
('PN002', 'SP002', 50, 30000, 1500000),
('PN003', 'SP003', 5, 400000, 2000000);

INSERT INTO PhieuChotCa
(
    MaChotCa,
    NgayChot,
    MaCa,
    MaNVGiao,
    TenNVNhan,
    TongDonNhan,
    TongDonGiao,
    TongDonHuy,
    QuyDauCa,
    ThuTienMat,
    ChiTaiQuay,
    TienMatLyThuyet,
    TienMatThucTe,
    ChenhLech,
    GhiChuChenhLech
)
VALUES
(
    'CC001', '2026-12-01 15:00:00', 'CA01', 'NV001',
    N'Trần Văn Bình',
    15, 14, 1, 500000, 2000000, 500000,
    2000000, 2000000, 0, N'Khớp tiền'
),
(
    'CC002', '2026-12-02 23:00:00', 'CA02', 'NV002',
    N'Lê Thị Hoa',
    20, 18, 2, 500000, 3000000, 600000,
    2900000, 3000000, 100000, N'Thừa 100 nghìn'
),
(
    'CC003', '2026-12-03 17:00:00', 'CA03', 'NV003',
    N'Nguyễn Văn An',
    10, 10, 0, 300000, 1500000, 300000,
    1500000, 1500000, 0, N'Khớp tiền'
);
GO
SELECT COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'PhieuChotCa';
-- 1. Nhân viên
SELECT * FROM NhanVien;

-- 2. Ca làm việc
SELECT * FROM CaLamViec;

-- 3. Phân ca - chấm công
SELECT * FROM PhanCa_ChamCong;

-- 4. Khách hàng
SELECT * FROM KhachHang;

-- 5. Nhà cung cấp
SELECT * FROM NhaCungCap;

-- 6. Danh mục
SELECT * FROM DanhMuc;

-- 7. Sản phẩm
SELECT * FROM SanPham;

-- 8. Đơn hàng
SELECT * FROM DonHang;

-- 9. Chi tiết đơn hàng
SELECT * FROM ChiTietDonHang;

-- 10. Phiếu nhập
SELECT * FROM PhieuNhap;

-- 11. Chi tiết phiếu nhập
SELECT * FROM ChiTietPhieuNhap;

-- 12. Phiếu chốt ca
SELECT * FROM PhieuChotCa;

