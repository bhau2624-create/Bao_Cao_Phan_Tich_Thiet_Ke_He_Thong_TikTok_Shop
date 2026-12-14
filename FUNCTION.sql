/*
============================================================
FUNCTION.SQL
DO AN: QUAN LY BAN HANG TIKTOK SHOP
He quan tri CSDL: Microsoft SQL Server
So luong: 8 ham (Scalar-valued va Table-valued Function)

FILE NAY DUOC VIET THEO DUNG CAC BANG/COT TRONG FILE
CREATE TABLE VA DU LIEU MAU BAN DA GUI.

Cac quy uoc:
- Doanh thu va tien khach mua: chi tinh don hang TrangThai
  = N'Hoàn thành'.
- Tong tien don hang: lay cot DonHang.TongThanhToan.
- So luong san pham da ban: chi tinh don hang da hoan thanh.
- Tong tien phieu nhap: lay cot PhieuNhap.TongTienNhap.
- So gio lam: tinh tu GioCheckIn den GioCheckOut trong
  PhanCa_ChamCong; ca qua dem van duoc tinh dung neu hai cot
  DATETIME co ngay gio day du.
============================================================
*/

USE QuanLyBanHangTikTokShop;
GO

/* 1. Ham tinh tong tien thanh toan cua mot don hang.
   Tham so: MaDH
   Tra ve: TongThanhToan cua don hang; 0 neu khong tim thay. */
CREATE OR ALTER FUNCTION dbo.fn_TongTienDonHang
(
    @MaDH VARCHAR(20)
)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18,0);

    SELECT @TongTien = TongThanhToan
    FROM dbo.DonHang
    WHERE MaDH = @MaDH;

    RETURN ISNULL(@TongTien, 0);
END;
GO

/* 2. Ham tinh tong doanh thu trong khoang ngay.
   Chi cong don hang co TrangThai = N'Hoàn thành'.
   Tham so: TuNgay, DenNgay. */
CREATE OR ALTER FUNCTION dbo.fn_TongDoanhThu
(
    @TuNgay DATE,
    @DenNgay DATE
)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @DoanhThu DECIMAL(18,0);

    SELECT @DoanhThu = SUM(TongThanhToan)
    FROM dbo.DonHang
    WHERE TrangThai = N'Hoàn thành'
      AND NgayLap >= @TuNgay
      AND NgayLap < DATEADD(DAY, 1, @DenNgay);

    RETURN ISNULL(@DoanhThu, 0);
END;
GO

/* 3. Ham tinh so luong san pham da ban.
   Chi tinh chi tiet thuoc don hang da hoan thanh.
   Tham so: MaSP. */
CREATE OR ALTER FUNCTION dbo.fn_SoLuongSanPhamDaBan
(
    @MaSP VARCHAR(20)
)
RETURNS INT
AS
BEGIN
    DECLARE @SoLuong INT;

    SELECT @SoLuong = SUM(CT.SoLuong)
    FROM dbo.ChiTietDonHang AS CT
    INNER JOIN dbo.DonHang AS DH ON DH.MaDH = CT.MaDH
    WHERE CT.MaSP = @MaSP
      AND DH.TrangThai = N'Hoàn thành';

    RETURN ISNULL(@SoLuong, 0);
END;
GO

/* 4. Ham tinh tong tien cua mot phieu nhap.
   Tham so: MaPN
   Tra ve: PhieuNhap.TongTienNhap; 0 neu khong tim thay. */
CREATE OR ALTER FUNCTION dbo.fn_TongTienPhieuNhap
(
    @MaPN VARCHAR(20)
)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18,0);

    SELECT @TongTien = TongTienNhap
    FROM dbo.PhieuNhap
    WHERE MaPN = @MaPN;

    RETURN ISNULL(@TongTien, 0);
END;
GO

/* 5. Ham dem so don hang cua mot khach hang.
   Dem tat ca trang thai don hang.
   Tham so: MaKH. */
CREATE OR ALTER FUNCTION dbo.fn_SoDonHangCuaKhach
(
    @MaKH VARCHAR(20)
)
RETURNS INT
AS
BEGIN
    DECLARE @SoDon INT;

    SELECT @SoDon = COUNT(*)
    FROM dbo.DonHang
    WHERE MaKH = @MaKH;

    RETURN ISNULL(@SoDon, 0);
END;
GO

/* 6. Ham tinh tong tien khach hang da mua.
   Chi tinh don hang da hoan thanh.
   Tham so: MaKH. */
CREATE OR ALTER FUNCTION dbo.fn_TongTienKhachDaMua
(
    @MaKH VARCHAR(20)
)
RETURNS DECIMAL(18,0)
AS
BEGIN
    DECLARE @TongTien DECIMAL(18,0);

    SELECT @TongTien = SUM(TongThanhToan)
    FROM dbo.DonHang
    WHERE MaKH = @MaKH
      AND TrangThai = N'Hoàn thành';

    RETURN ISNULL(@TongTien, 0);
END;
GO

/* 7. Ham thong ke so luong san pham theo danh muc.
   Tra ve: MaDM, TenDM, TongSoSanPham.
   LEFT JOIN de hien ca danh muc chua co san pham. */
CREATE OR ALTER FUNCTION dbo.fn_ThongKeSanPhamTheoDanhMuc()
RETURNS TABLE
AS
RETURN
(
    SELECT
        DM.MaDM,
        DM.TenDM,
        COUNT(SP.MaSP) AS TongSoSanPham
    FROM dbo.DanhMuc AS DM
    LEFT JOIN dbo.SanPham AS SP
        ON SP.MaDM = DM.MaDM
    GROUP BY DM.MaDM, DM.TenDM
);
GO

/* 8. Ham tinh tong so gio lam cua mot nhan vien
   trong khoang ngay.
   Tham so: MaNV, TuNgay, DenNgay.
   Chi tinh cac dong co ca GioCheckIn va GioCheckOut. */
CREATE OR ALTER FUNCTION dbo.fn_TongSoGioLamNhanVien
(
    @MaNV VARCHAR(15),
    @TuNgay DATE,
    @DenNgay DATE
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @TongPhut BIGINT;

    SELECT @TongPhut =
        SUM(CONVERT(BIGINT, DATEDIFF(MINUTE, GioCheckIn, GioCheckOut)))
    FROM dbo.PhanCa_ChamCong
    WHERE MaNV = @MaNV
      AND NgayLamViec >= @TuNgay
      AND NgayLamViec < DATEADD(DAY, 1, @DenNgay)
      AND GioCheckIn IS NOT NULL
      AND GioCheckOut IS NOT NULL
      AND GioCheckOut >= GioCheckIn;

    RETURN CONVERT(DECIMAL(10,2), ISNULL(@TongPhut, 0) / 60.0);
END;
GO

/*============================================================
CAC LENH KIEM TRA 8 HAM
Du lieu mau trong file ban gui co cac ma:
DH001, DH002, DH003; SP001..SP004; PN001..PN003;
KH001..KH003; NV001..NV003.
============================================================*/

-- 1. Tong tien don hang DH001
SELECT dbo.fn_TongTienDonHang('DH001') AS TongTienDonHang;
-- Ket qua theo du lieu mau: 300000

-- 2. Tong doanh thu tu 01/12/2026 den 31/12/2026
SELECT dbo.fn_TongDoanhThu('2026-12-01', '2026-12-31') AS TongDoanhThu;
-- Ket qua theo du lieu mau: 300000

-- 3. So luong SP001 da ban trong cac don hoan thanh
SELECT dbo.fn_SoLuongSanPhamDaBan('SP001') AS SoLuongSanPhamDaBan;
-- Ket qua theo du lieu mau: 1

-- 4. Tong tien phieu nhap PN001
SELECT dbo.fn_TongTienPhieuNhap('PN001') AS TongTienPhieuNhap;
-- Ket qua theo du lieu mau: 1500000

-- 5. So don hang cua KH001
SELECT dbo.fn_SoDonHangCuaKhach('KH001') AS SoDonHangCuaKhach;
-- Ket qua theo du lieu mau: 1

-- 6. Tong tien KH001 da mua (don hoan thanh)
SELECT dbo.fn_TongTienKhachDaMua('KH001') AS TongTienKhachDaMua;
-- Ket qua theo du lieu mau: 300000

-- 7. Thong ke so luong san pham theo danh muc
SELECT * FROM dbo.fn_ThongKeSanPhamTheoDanhMuc();

-- 8. Tong so gio lam cua NV001 trong thang 12/2026
SELECT dbo.fn_TongSoGioLamNhanVien
       ('NV001', '2026-12-01', '2026-12-31') AS TongSoGioLam;
-- Ket qua theo du lieu mau: 8.00
GO
