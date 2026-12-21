SELECT name AS LogicalName,
       type_desc AS FileType,
       physical_name AS FilePath
FROM sys.master_files
WHERE database_id = DB_ID(N'QLBanHang_ChamCong_TH4');


SELECT MaNV, HoTen FROM dbo.NhanVien ORDER BY MaNV;