SELECT name AS LogicalName,
       type_desc AS FileType,
       physical_name AS FilePath
FROM sys.master_files
WHERE database_id = DB_ID(N'QLBanHang_ChamCong_TH4');


SELECT MaNV, HoTen FROM dbo.NhanVien ORDER BY MaNV;


IF DB_ID(N'QLBanHang_ChamCong_TH4') IS NULL
    CREATE DATABASE QLBanHang_ChamCong_TH4;
GO

USE QLBanHang_ChamCong_TH4;
GO

SET XACT_ABORT ON;
GO

-- =============================================
-- 1. BỔ SUNG CÁC BẢNG CÒN THIẾU TRONG QLBanHang_ChamCong_TH4
-- =============================================

IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
CREATE TABLE dbo.KhachHang
(
    MaKH      VARCHAR(20) NOT NULL PRIMARY KEY,
    TenKH     NVARCHAR(100) NOT NULL,
    SDT       VARCHAR(15) NOT NULL UNIQUE,
    DiaChi    NVARCHAR(255) NULL,
    SoDonHoan INT NOT NULL DEFAULT 0,
    GhiChu    NVARCHAR(255) NULL,
    CONSTRAINT CK_KhachHang_SoDonHoan CHECK (SoDonHoan >= 0)
);
GO

IF OBJECT_ID(N'dbo.NhaCungCap', N'U') IS NULL
CREATE TABLE dbo.NhaCungCap
(
    MaNCC  VARCHAR(20) NOT NULL PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL,
    SDT    VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(255) NULL,
    CongNo DECIMAL(18,0) NOT NULL DEFAULT 0,
    CONSTRAINT CK_NCC_CongNo CHECK (CongNo >= 0)
);
GO

IF OBJECT_ID(N'dbo.DanhMuc', N'U') IS NULL
CREATE TABLE dbo.DanhMuc
(
    MaDM VARCHAR(15) NOT NULL PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL
);
GO

IF OBJECT_ID(N'dbo.SanPham', N'U') IS NULL
CREATE TABLE dbo.SanPham
(
    MaSP            VARCHAR(20) NOT NULL PRIMARY KEY,
    MaVach          VARCHAR(50) NULL UNIQUE,
    TenSP           NVARCHAR(150) NOT NULL,
    MaDM            VARCHAR(15) NOT NULL REFERENCES dbo.DanhMuc(MaDM),
    DonViTinh       NVARCHAR(20) NOT NULL,
    GiaNhap         DECIMAL(18,0) NOT NULL,
    GiaBan          DECIMAL(18,0) NOT NULL,
    SoLuongTon      INT NOT NULL,
    DinhMucToiThieu INT NOT NULL DEFAULT 10,
    TrangThai       BIT NOT NULL DEFAULT 1,
    CONSTRAINT CK_SanPham_GiaNhap CHECK (GiaNhap >= 0),
    CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan >= 0),
    CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_SanPham_DinhMuc CHECK (DinhMucToiThieu >= 0)
);
GO

IF OBJECT_ID(N'dbo.DonHang', N'U') IS NULL
CREATE TABLE dbo.DonHang
(
    MaDH          VARCHAR(20) NOT NULL PRIMARY KEY,
    MaVanDon      VARCHAR(50) NULL UNIQUE,
    NgayLap       DATETIME NOT NULL DEFAULT GETDATE(),
    KenhBan       NVARCHAR(30) NOT NULL,
    MaNV          VARCHAR(20) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    MaKH          VARCHAR(20) NOT NULL REFERENCES dbo.KhachHang(MaKH),
    TongTienHang  DECIMAL(18,0) NOT NULL DEFAULT 0,
    GiamGia       DECIMAL(18,0) NOT NULL DEFAULT 0,
    PhiSan        DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongThanhToan DECIMAL(18,0) NOT NULL DEFAULT 0,
    HinhThucTT    NVARCHAR(30) NOT NULL,
    TrangThai     NVARCHAR(30) NOT NULL,
    CONSTRAINT CK_DonHang_Tien CHECK (TongTienHang >= 0 AND GiamGia >= 0 AND PhiSan >= 0 AND TongThanhToan >= 0),
    CONSTRAINT CK_DonHang_ThanhToan CHECK (HinhThucTT IN (N'COD', N'Online')),
    CONSTRAINT CK_DonHang_TrangThai CHECK (TrangThai IN (N'Chờ xác nhận', N'Đang giao', N'Hoàn thành', N'Đã hủy', N'Hoàn hàng'))
);
GO

IF OBJECT_ID(N'dbo.ChiTietDonHang', N'U') IS NULL
CREATE TABLE dbo.ChiTietDonHang
(
    MaDH       VARCHAR(20) NOT NULL REFERENCES dbo.DonHang(MaDH),
    MaSP       VARCHAR(20) NOT NULL REFERENCES dbo.SanPham(MaSP),
    SoLuong    INT NOT NULL,
    DonGiaBan  DECIMAL(18,0) NOT NULL,
    ThanhTien  DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaDH, MaSP),
    CONSTRAINT CK_CTDH_SoLuong CHECK (SoLuong > 0),
    CONSTRAINT CK_CTDH_DonGia CHECK (DonGiaBan >= 0),
    CONSTRAINT CK_CTDH_ThanhTien CHECK (ThanhTien >= 0)
);
GO

IF OBJECT_ID(N'dbo.PhieuNhap', N'U') IS NULL
CREATE TABLE dbo.PhieuNhap
(
    MaPN        VARCHAR(20) NOT NULL PRIMARY KEY,
    NgayNhap    DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV        VARCHAR(20) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    MaNCC       VARCHAR(20) NOT NULL REFERENCES dbo.NhaCungCap(MaNCC),
    TongTienNhap DECIMAL(18,0) NOT NULL DEFAULT 0,
    DaThanhToan DECIMAL(18,0) NOT NULL DEFAULT 0,
    ConNo       DECIMAL(18,0) NOT NULL DEFAULT 0,
    GhiChu      NVARCHAR(255) NULL,
    CONSTRAINT CK_PhieuNhap_Tien CHECK (TongTienNhap >= 0 AND DaThanhToan >= 0 AND ConNo >= 0)
);
GO

IF OBJECT_ID(N'dbo.ChiTietPhieuNhap', N'U') IS NULL
CREATE TABLE dbo.ChiTietPhieuNhap
(
    MaPN        VARCHAR(20) NOT NULL REFERENCES dbo.PhieuNhap(MaPN),
    MaSP        VARCHAR(20) NOT NULL REFERENCES dbo.SanPham(MaSP),
    SoLuongNhap INT NOT NULL,
    DonGiaNhap  DECIMAL(18,0) NOT NULL,
    ThanhTien   DECIMAL(18,0) NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPN, MaSP),
    CONSTRAINT CK_CTPN_SoLuong CHECK (SoLuongNhap > 0),
    CONSTRAINT CK_CTPN_DonGia CHECK (DonGiaNhap >= 0),
    CONSTRAINT CK_CTPN_ThanhTien CHECK (ThanhTien >= 0)
);
GO

IF OBJECT_ID(N'dbo.PhieuChotCa', N'U') IS NULL
CREATE TABLE dbo.PhieuChotCa
(
    MaChotCa        VARCHAR(20) NOT NULL PRIMARY KEY,
    NgayChot        DATETIME NOT NULL DEFAULT GETDATE(),
    MaCa            VARCHAR(20) NOT NULL REFERENCES dbo.CaLamViec(MaCa),
    MaNVGiao        VARCHAR(20) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    TenNVNhan       NVARCHAR(100) NOT NULL,
    TongDonNhan     INT NOT NULL DEFAULT 0,
    TongDonGiao     INT NOT NULL DEFAULT 0,
    TongDonHuy      INT NOT NULL DEFAULT 0,
    QuyDauCa        DECIMAL(18,0) NOT NULL DEFAULT 0,
    ThuTienMat      DECIMAL(18,0) NOT NULL DEFAULT 0,
    ChiTaiQuay      DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienMatLyThuyet DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienMatThucTe   DECIMAL(18,0) NOT NULL DEFAULT 0,
    ChenhLech       DECIMAL(18,0) NOT NULL DEFAULT 0,
    GhiChuChenhLech NVARCHAR(255) NULL,
    CONSTRAINT CK_PhieuChotCa_SoDon CHECK (TongDonNhan >= 0 AND TongDonGiao >= 0 AND TongDonHuy >= 0),
    CONSTRAINT CK_PhieuChotCa_Tien CHECK (QuyDauCa >= 0 AND ThuTienMat >= 0 AND ChiTaiQuay >= 0 AND TienMatThucTe >= 0)
);
GO

-- =============================================
-- 2. NẠP DỮ LIỆU MẪU (IDEMPOTENT - CHẠY LẠI KHÔNG TRÙNG)
-- =============================================

-- 2.1. Nhân viên
MERGE dbo.NhanVien AS tgt
USING (VALUES
    ('NV001', N'Nguyễn Văn An'),
    ('NV002', N'Trần Văn Bình'),
    ('NV003', N'Lê Thị Hoa')
) AS src(MaNV, HoTen)
ON tgt.MaNV = src.MaNV
WHEN NOT MATCHED THEN INSERT (MaNV, HoTen) VALUES (src.MaNV, src.HoTen);

-- 2.2. Ca làm việc
MERGE dbo.CaLamViec AS tgt
USING (VALUES
    ('CA01', N'Ca sáng',        CAST('07:00' AS TIME), CAST('15:00' AS TIME)),
    ('CA02', N'Ca chiều',       CAST('15:00' AS TIME), CAST('23:00' AS TIME)),
    ('CA03', N'Ca hành chính', CAST('08:00' AS TIME), CAST('17:00' AS TIME))
) AS src(MaCa, TenCa, GioBatDau, GioKetThuc)
ON tgt.MaCa = src.MaCa
WHEN NOT MATCHED THEN INSERT (MaCa, TenCa, GioBatDau, GioKetThuc)
VALUES (src.MaCa, src.TenCa, src.GioBatDau, src.GioKetThuc);

-- 2.3. Phân ca - chấm công (khớp PK NgayLamViec, MaCa, MaNV của DB 2)
MERGE dbo.PhanCa_ChamCong AS tgt
USING (VALUES
    (CAST('2026-12-01' AS DATE), 'CA01', 'NV001', CAST('2026-12-01 07:00:00' AS DATETIME2), CAST('2026-12-01 15:00:00' AS DATETIME2), N'Seed', N'Đúng giờ'),
    (CAST('2026-12-01' AS DATE), 'CA01', 'NV002', CAST('2026-12-01 07:10:00' AS DATETIME2), CAST('2026-12-01 15:00:00' AS DATETIME2), N'Seed', N'Đi muộn'),
    (CAST('2026-12-01' AS DATE), 'CA02', 'NV003', CAST('2026-12-01 15:00:00' AS DATETIME2), CAST('2026-12-01 23:00:00' AS DATETIME2), N'Seed', N'Đúng giờ')
) AS src(NgayLamViec, MaCa, MaNV, GioVao, GioRa, NguonNhap, TrangThai)
ON tgt.NgayLamViec = src.NgayLamViec AND tgt.MaCa = src.MaCa AND tgt.MaNV = src.MaNV
WHEN NOT MATCHED THEN
    INSERT (NgayLamViec, MaCa, MaNV, GioVao, GioRa, NguonNhap, TrangThai)
    VALUES (src.NgayLamViec, src.MaCa, src.MaNV, src.GioVao, src.GioRa, src.NguonNhap, src.TrangThai);

-- 2.4. Khách hàng
MERGE dbo.KhachHang AS tgt
USING (VALUES
    ('KH001', N'Phạm Văn Nam',  '0911111111', N'Hà Nội',    0, N'Khách hàng mới'),
    ('KH002', N'Nguyễn Thị Lan','0922222222', N'Ninh Bình', 1, N'Khách quen'),
    ('KH003', N'Trần Minh Đức', '0933333333', N'Hải Phòng', 0, N'Khách hàng tiềm năng')
) AS src(MaKH, TenKH, SDT, DiaChi, SoDonHoan, GhiChu)
ON tgt.MaKH = src.MaKH
WHEN NOT MATCHED THEN
    INSERT (MaKH, TenKH, SDT, DiaChi, SoDonHoan, GhiChu)
    VALUES (src.MaKH, src.TenKH, src.SDT, src.DiaChi, src.SoDonHoan, src.GhiChu);

-- 2.5. Nhà cung cấp
MERGE dbo.NhaCungCap AS tgt
USING (VALUES
    ('NCC001', N'Công ty điện tử ABC',     '0941111111', N'Hà Nội',   CAST(500000 AS DECIMAL(18,0))),
    ('NCC002', N'Công ty thương mại XYZ',   '0942222222', N'Hải Phòng',CAST(0 AS DECIMAL(18,0))),
    ('NCC003', N'Nhà phân phối Minh Phát',  '0943333333', N'Bắc Ninh', CAST(1000000 AS DECIMAL(18,0)))
) AS src(MaNCC, TenNCC, SDT, DiaChi, CongNo)
ON tgt.MaNCC = src.MaNCC
WHEN NOT MATCHED THEN
    INSERT (MaNCC, TenNCC, SDT, DiaChi, CongNo)
    VALUES (src.MaNCC, src.TenNCC, src.SDT, src.DiaChi, src.CongNo);

-- 2.6. Danh mục
MERGE dbo.DanhMuc AS tgt
USING (VALUES
    ('DM001', N'Điện thoại',  N'Các loại điện thoại'),
    ('DM002', N'Phụ kiện',    N'Tai nghe, sạc, cáp'),
    ('DM003', N'Đồ gia dụng', N'Sản phẩm gia dụng')
) AS src(MaDM, TenDM, MoTa)
ON tgt.MaDM = src.MaDM
WHEN NOT MATCHED THEN INSERT (MaDM, TenDM, MoTa) VALUES (src.MaDM, src.TenDM, src.MoTa);

-- 2.7. Sản phẩm
MERGE dbo.SanPham AS tgt
USING (VALUES
    ('SP001', '893000001', N'Tai nghe Bluetooth',  'DM002', N'Cái',  CAST(150000 AS DECIMAL(18,0)),  CAST(250000 AS DECIMAL(18,0)),  50, 10, CAST(1 AS BIT)),
    ('SP002', '893000002', N'Cáp sạc Type-C',      'DM002', N'Sợi',  CAST(30000 AS DECIMAL(18,0)),   CAST(60000 AS DECIMAL(18,0)),   100, 20, CAST(1 AS BIT)),
    ('SP003', '893000003', N'Điện thoại Samsung',  'DM001', N'Cái',  CAST(4000000 AS DECIMAL(18,0)), CAST(5000000 AS DECIMAL(18,0)), 20, 5, CAST(1 AS BIT)),
    ('SP004', '893000004', N'Ấm siêu tốc',         'DM003', N'Cái',  CAST(180000 AS DECIMAL(18,0)),  CAST(280000 AS DECIMAL(18,0)),  30, 5, CAST(1 AS BIT))
) AS src(MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, DinhMucToiThieu, TrangThai)
ON tgt.MaSP = src.MaSP
WHEN NOT MATCHED THEN
    INSERT (MaSP, MaVach, TenSP, MaDM, DonViTinh, GiaNhap, GiaBan, SoLuongTon, DinhMucToiThieu, TrangThai)
    VALUES (src.MaSP, src.MaVach, src.TenSP, src.MaDM, src.DonViTinh, src.GiaNhap, src.GiaBan, src.SoLuongTon, src.DinhMucToiThieu, src.TrangThai);

-- 2.8. Đơn hàng
MERGE dbo.DonHang AS tgt
USING (VALUES
    ('DH001', 'VD001', CAST('2026-12-01' AS DATETIME), N'TikTok Shop', 'NV002', 'KH001', CAST(310000 AS DECIMAL(18,0)), CAST(10000 AS DECIMAL(18,0)), CAST(15000 AS DECIMAL(18,0)), CAST(300000 AS DECIMAL(18,0)), N'COD',    N'Hoàn thành'),
    ('DH002', 'VD002', CAST('2026-12-02' AS DATETIME), N'TikTok Shop', 'NV003', 'KH002', CAST(500000 AS DECIMAL(18,0)), CAST(20000 AS DECIMAL(18,0)), CAST(10000 AS DECIMAL(18,0)), CAST(480000 AS DECIMAL(18,0)), N'Online', N'Đang giao'),
    ('DH003', 'VD003', CAST('2026-12-03' AS DATETIME), N'TikTok Shop', 'NV002', 'KH003', CAST(280000 AS DECIMAL(18,0)), CAST(0 AS DECIMAL(18,0)),     CAST(15000 AS DECIMAL(18,0)), CAST(280000 AS DECIMAL(18,0)), N'COD',    N'Chờ xác nhận')
) AS src(MaDH, MaVanDon, NgayLap, KenhBan, MaNV, MaKH, TongTienHang, GiamGia, PhiSan, TongThanhToan, HinhThucTT, TrangThai)
ON tgt.MaDH = src.MaDH
WHEN NOT MATCHED THEN
    INSERT (MaDH, MaVanDon, NgayLap, KenhBan, MaNV, MaKH, TongTienHang, GiamGia, PhiSan, TongThanhToan, HinhThucTT, TrangThai)
    VALUES (src.MaDH, src.MaVanDon, src.NgayLap, src.KenhBan, src.MaNV, src.MaKH, src.TongTienHang, src.GiamGia, src.PhiSan, src.TongThanhToan, src.HinhThucTT, src.TrangThai);

-- 2.9. Chi tiết đơn hàng
MERGE dbo.ChiTietDonHang AS tgt
USING (VALUES
    ('DH001', 'SP001', 1, CAST(250000 AS DECIMAL(18,0)), CAST(250000 AS DECIMAL(18,0))),
    ('DH001', 'SP002', 1, CAST(60000 AS DECIMAL(18,0)),  CAST(60000 AS DECIMAL(18,0))),
    ('DH002', 'SP001', 2, CAST(250000 AS DECIMAL(18,0)), CAST(500000 AS DECIMAL(18,0))),
    ('DH003', 'SP004', 1, CAST(280000 AS DECIMAL(18,0)), CAST(280000 AS DECIMAL(18,0)))
) AS src(MaDH, MaSP, SoLuong, DonGiaBan, ThanhTien)
ON tgt.MaDH = src.MaDH AND tgt.MaSP = src.MaSP
WHEN NOT MATCHED THEN
    INSERT (MaDH, MaSP, SoLuong, DonGiaBan, ThanhTien)
    VALUES (src.MaDH, src.MaSP, src.SoLuong, src.DonGiaBan, src.ThanhTien);

-- 2.10. Phiếu nhập
MERGE dbo.PhieuNhap AS tgt
USING (VALUES
    ('PN001', CAST('2026-12-01' AS DATETIME), 'NV001', 'NCC001', CAST(1500000 AS DECIMAL(18,0)), CAST(1000000 AS DECIMAL(18,0)), CAST(500000 AS DECIMAL(18,0)),  N'Nhập hàng đợt 1'),
    ('PN002', CAST('2026-12-02' AS DATETIME), 'NV002', 'NCC002', CAST(1500000 AS DECIMAL(18,0)), CAST(1500000 AS DECIMAL(18,0)), CAST(0 AS DECIMAL(18,0)),       N'Đã thanh toán đủ'),
    ('PN003', CAST('2026-12-03' AS DATETIME), 'NV003', 'NCC003', CAST(2000000 AS DECIMAL(18,0)), CAST(1000000 AS DECIMAL(18,0)), CAST(1000000 AS DECIMAL(18,0)), N'Còn nợ nhà cung cấp')
) AS src(MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap, DaThanhToan, ConNo, GhiChu)
ON tgt.MaPN = src.MaPN
WHEN NOT MATCHED THEN
    INSERT (MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap, DaThanhToan, ConNo, GhiChu)
    VALUES (src.MaPN, src.NgayNhap, src.MaNV, src.MaNCC, src.TongTienNhap, src.DaThanhToan, src.ConNo, src.GhiChu);

-- 2.11. Chi tiết phiếu nhập
MERGE dbo.ChiTietPhieuNhap AS tgt
USING (VALUES
    ('PN001', 'SP001', 10, CAST(150000 AS DECIMAL(18,0)), CAST(1500000 AS DECIMAL(18,0))),
    ('PN002', 'SP002', 50, CAST(30000 AS DECIMAL(18,0)),  CAST(1500000 AS DECIMAL(18,0))),
    ('PN003', 'SP003', 5,  CAST(400000 AS DECIMAL(18,0)), CAST(2000000 AS DECIMAL(18,0)))
) AS src(MaPN, MaSP, SoLuongNhap, DonGiaNhap, ThanhTien)
ON tgt.MaPN = src.MaPN AND tgt.MaSP = src.MaSP
WHEN NOT MATCHED THEN
    INSERT (MaPN, MaSP, SoLuongNhap, DonGiaNhap, ThanhTien)
    VALUES (src.MaPN, src.MaSP, src.SoLuongNhap, src.DonGiaNhap, src.ThanhTien);

-- 2.12. Phiếu chốt ca
MERGE dbo.PhieuChotCa AS tgt
USING (VALUES
    ('CC001', CAST('2026-12-01 15:00:00' AS DATETIME), 'CA01', 'NV001', N'Trần Văn Bình', 15, 14, 1, CAST(500000 AS DECIMAL(18,0)), CAST(2000000 AS DECIMAL(18,0)), CAST(500000 AS DECIMAL(18,0)), CAST(2000000 AS DECIMAL(18,0)), CAST(2000000 AS DECIMAL(18,0)), CAST(0 AS DECIMAL(18,0)),      N'Khớp tiền'),
    ('CC002', CAST('2026-12-02 23:00:00' AS DATETIME), 'CA02', 'NV002', N'Lê Thị Hoa',    20, 18, 2, CAST(500000 AS DECIMAL(18,0)), CAST(3000000 AS DECIMAL(18,0)), CAST(600000 AS DECIMAL(18,0)), CAST(2900000 AS DECIMAL(18,0)), CAST(3000000 AS DECIMAL(18,0)), CAST(100000 AS DECIMAL(18,0)), N'Thừa 100 nghìn'),
    ('CC003', CAST('2026-12-03 17:00:00' AS DATETIME), 'CA03', 'NV003', N'Nguyễn Văn An', 10, 10, 0, CAST(300000 AS DECIMAL(18,0)), CAST(1500000 AS DECIMAL(18,0)), CAST(300000 AS DECIMAL(18,0)), CAST(1500000 AS DECIMAL(18,0)), CAST(1500000 AS DECIMAL(18,0)), CAST(0 AS DECIMAL(18,0)),      N'Khớp tiền')
) AS src(MaChotCa, NgayChot, MaCa, MaNVGiao, TenNVNhan, TongDonNhan, TongDonGiao, TongDonHuy, QuyDauCa, ThuTienMat, ChiTaiQuay, TienMatLyThuyet, TienMatThucTe, ChenhLech, GhiChuChenhLech)
ON tgt.MaChotCa = src.MaChotCa
WHEN NOT MATCHED THEN
    INSERT (MaChotCa, NgayChot, MaCa, MaNVGiao, TenNVNhan, TongDonNhan, TongDonGiao, TongDonHuy, QuyDauCa, ThuTienMat, ChiTaiQuay, TienMatLyThuyet, TienMatThucTe, ChenhLech, GhiChuChenhLech)
    VALUES (src.MaChotCa, src.NgayChot, src.MaCa, src.MaNVGiao, src.TenNVNhan, src.TongDonNhan, src.TongDonGiao, src.TongDonHuy, src.QuyDauCa, src.ThuTienMat, src.ChiTaiQuay, src.TienMatLyThuyet, src.TienMatThucTe, src.ChenhLech, src.GhiChuChenhLech);
GO

-- Kiểm tra nhanh số dòng sau khi nạp
SELECT TABLE_NAME,
       (SELECT COUNT(*) FROM sys.dm_db_partition_stats ps
        WHERE ps.object_id = t.object_id AND ps.index_id IN (0,1)) AS SoDong
FROM sys.tables t
WHERE t.schema_id = SCHEMA_ID('dbo')
ORDER BY TABLE_NAME;
GO


USE QLBanHang_ChamCong_TH4;
GO

-- 1. Kiểm tra số dòng các bảng (dùng t.name thay cho TABLE_NAME)
SELECT
    t.name AS TableName,
    SUM(ps.row_count) AS SoDong
FROM sys.tables AS t
INNER JOIN sys.dm_db_partition_stats AS ps
    ON ps.object_id = t.object_id
   AND ps.index_id IN (0, 1)
WHERE t.schema_id = SCHEMA_ID('dbo')
GROUP BY t.name
ORDER BY t.name;
GO

-- 2. Nếu muốn chạy lại MERGE NhanVien an toàn sau khi đã có bảng
EXEC(N'
MERGE dbo.NhanVien AS tgt
USING (VALUES
    (''NV001'', N''Nguyễn Văn An''),
    (''NV002'', N''Trần Văn Bình''),
    (''NV003'', N''Lê Thị Hoa'')
) AS src(MaNV, HoTen)
ON tgt.MaNV = src.MaNV
WHEN NOT MATCHED THEN INSERT (MaNV, HoTen) VALUES (src.MaNV, src.HoTen);
');
GO
